using System;
using System.Collections.Generic;
using UnityEngine;

namespace Grimorio
{
    // Barra de estudio (GDD 7.1). Se llena mientras se cumplen las cuatro condiciones:
    // el autómata ejecuta el hechizo, está a menos de 12 m, está en pantalla (y sin nada delante)
    // y ningún autómata te ve en ese momento (decisión 20). Si te ven, la barra baja a la mitad.
    // El progreso se acumula: dejar de mirar no lo borra.
    public class StudyTracker : MonoBehaviour
    {
        // Por qué la barra no se llena ahora mismo (panel F1)
        public enum Status
        {
            NoSubject,      // no hay ningún autómata que enseñe algo nuevo
            NotPerforming,  // no está ejecutando el hechizo
            TooFar,
            OffScreen,      // fuera de la pantalla o con algo delante
            Seen,           // algún autómata te ve
            Studying,
        }

        private const int MAX_HITS = 8;

        [SerializeField] private PlayerConfig _config;
        [SerializeField] private PerceptionManager _perception;
        [Tooltip("Capas que tapan la vista al autómata")]
        [SerializeField] private LayerMask _occluders = 1;   // capa Default

        private readonly Dictionary<SpellData, float> _progress = new Dictionary<SpellData, float>();
        private readonly HashSet<SpellData> _learned = new HashSet<SpellData>();
        private readonly RaycastHit[] _hits = new RaycastHit[MAX_HITS];
        private Camera _camera;
        private bool _wasSeen;

        // Se dispara una vez al completar la barra (el grimorio lo recogerá en la iteración 4)
        public event Action<SpellData> OnSpellStudied;

        public StudySubject CurrentSubject { get; private set; }
        public Status CurrentStatus { get; private set; } = Status.NoSubject;

        // Segundos acumulados del hechizo que enseña el autómata más cercano
        public float CurrentSeconds => CurrentSubject != null ? GetSeconds(CurrentSubject.Spell) : 0f;
        public float CurrentProgress => CurrentSeconds / _config.StudyTime;

        public bool HasLearned(SpellData spell) => _learned.Contains(spell);

        // Hechizo ya aprendido en una partida anterior: ningún autómata lo vuelve a enseñar
        public void MarkLearned(SpellData spell)
        {
            if (spell != null)
            {
                _learned.Add(spell);
                _progress.Remove(spell);
            }
        }

        public float GetSeconds(SpellData spell)
        {
            return spell != null && _progress.TryGetValue(spell, out float seconds) ? seconds : 0f;
        }

        private void Awake()
        {
            if (_config == null || _perception == null)
            {
                Debug.LogError($"{nameof(StudyTracker)}: falta asignar PlayerConfig o PerceptionManager.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            if (_camera == null)
            {
                _camera = Camera.main;
            }

            bool seen = IsSeenByAnyone();
            if (seen && !_wasSeen)
            {
                PenalizeDetection();
            }
            _wasSeen = seen;

            CurrentSubject = PickSubject(out Status status);
            if (seen && CurrentSubject != null)
            {
                status = Status.Seen;
            }
            CurrentStatus = status;

            if (status == Status.Studying)
            {
                Advance(CurrentSubject.Spell);
            }
        }

        // El autómata más cercano que enseña algo nuevo; si alguno se puede estudiar ahora, ese
        private StudySubject PickSubject(out Status status)
        {
            StudySubject nearest = null;
            Status nearestStatus = Status.NoSubject;
            float nearestDistance = float.MaxValue;

            foreach (StudySubject subject in StudySubject.All)
            {
                if (subject.Spell == null || _learned.Contains(subject.Spell))
                {
                    continue;
                }

                Status subjectStatus = Evaluate(subject, out float distance);
                if (subjectStatus == Status.Studying)
                {
                    status = Status.Studying;
                    return subject;
                }
                if (distance < nearestDistance)
                {
                    nearest = subject;
                    nearestStatus = subjectStatus;
                    nearestDistance = distance;
                }
            }

            status = nearestStatus;
            return nearest;
        }

        private Status Evaluate(StudySubject subject, out float distance)
        {
            Vector3 focus = subject.FocusPoint;
            distance = Vector3.Distance(transform.position, subject.transform.position);

            if (!subject.IsPerforming)
            {
                return Status.NotPerforming;
            }
            if (distance > _config.StudyRange)
            {
                return Status.TooFar;
            }
            if (!IsOnScreen(subject, focus))
            {
                return Status.OffScreen;
            }
            return Status.Studying;
        }

        // Dentro del encuadre de la cámara y sin muros entre la cámara y el autómata
        private bool IsOnScreen(StudySubject subject, Vector3 focus)
        {
            if (_camera == null)
            {
                return false;
            }

            Vector3 viewport = _camera.WorldToViewportPoint(focus);
            if (viewport.z <= 0f || viewport.x < 0f || viewport.x > 1f || viewport.y < 0f || viewport.y > 1f)
            {
                return false;
            }

            Vector3 from = _camera.transform.position;
            Vector3 toFocus = focus - from;
            float length = toFocus.magnitude;
            int count = Physics.RaycastNonAlloc(from, toFocus / length, _hits, length, _occluders, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Transform hit = _hits[i].transform;
                // El propio jugador y el autómata no cuentan como obstáculo
                if (hit.IsChildOf(transform) || hit.IsChildOf(subject.transform))
                {
                    continue;
                }
                return false;
            }
            return true;
        }

        private bool IsSeenByAnyone()
        {
            foreach (VisionSensor sensor in _perception.Sensors)
            {
                if (sensor != null && sensor.isActiveAndEnabled && sensor.CanSeePlayer)
                {
                    return true;
                }
            }
            return false;
        }

        // Te acaban de ver: todas las barras empezadas bajan a la mitad (no a cero)
        private void PenalizeDetection()
        {
            List<SpellData> spells = new List<SpellData>(_progress.Keys);
            foreach (SpellData spell in spells)
            {
                _progress[spell] *= _config.StudyKeptOnDetection;
            }
        }

        private void Advance(SpellData spell)
        {
            float seconds = GetSeconds(spell) + Time.deltaTime;
            if (seconds < _config.StudyTime)
            {
                _progress[spell] = seconds;
                return;
            }

            _progress.Remove(spell);
            _learned.Add(spell);
            Debug.Log($"Grimorio: hechizo estudiado: {spell.DisplayName}.");
            OnSpellStudied?.Invoke(spell);
        }
    }
}
