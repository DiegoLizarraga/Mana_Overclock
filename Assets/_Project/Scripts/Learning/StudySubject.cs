using System.Collections.Generic;
using UnityEngine;

namespace Grimorio
{
    // Marca a un autómata que se puede estudiar (GDD 7.1): qué hechizo enseña y si lo está ejecutando.
    // No mide nada: eso lo hace StudyTracker en el jugador.
    public class StudySubject : MonoBehaviour
    {
        private static readonly List<StudySubject> _active = new List<StudySubject>();

        public static IReadOnlyList<StudySubject> All => _active;

        [SerializeField] private SpellData _spell;
        [Tooltip("Lo que ejecuta el hechizo (Androide de seguridad: la porra de Arco)")]
        [SerializeField] private EnemyArcStrike _performer;
        [Tooltip("Altura (m) del punto que tiene que verse en pantalla (el pecho del autómata)")]
        [SerializeField, Min(0f)] private float _focusHeight = 1.2f;

        public SpellData Spell => _spell;
        public bool IsPerforming => _performer != null && _performer.IsEnergized;
        public Vector3 FocusPoint => transform.position + Vector3.up * _focusHeight;

        private void Awake()
        {
            if (_spell == null || _performer == null)
            {
                Debug.LogError($"{nameof(StudySubject)}: falta asignar el hechizo o quién lo ejecuta.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            _active.Add(this);
        }

        private void OnDisable()
        {
            _active.Remove(this);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _active.Clear();
        }
    }
}
