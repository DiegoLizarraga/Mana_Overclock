using System;
using UnityEngine;

namespace Grimorio
{
    // Oídos de un autómata (GDD 6.1 y 6.3). Escucha NoiseSystem y decide si un ruido le llega:
    // radio × su oído × atenuación por cada muro en medio, y nunca desde otra planta.
    // Solo informa con OnHeard; qué hacer lo decide EnemyBrain.
    public class HearingSensor : MonoBehaviour
    {
        private const int MAX_WALL_HITS = 16;
        // Un collider tocado a menos de esto del origen del ruido es el propio emisor, no un muro
        private const float SOURCE_MARGIN = 0.6f;
        private const float NOISE_SOURCE_HEIGHT = 0.5f;

        [SerializeField] private EnemyStats _stats;
        [Tooltip("Capas que cuentan como muros para el sonido")]
        [SerializeField] private LayerMask _walls = 1;   // capa Default

        private readonly RaycastHit[] _hits = new RaycastHit[MAX_WALL_HITS];

        public event Action<NoiseEvent> OnHeard;

        public Vector3 LastHeardPosition { get; private set; }
        public float LastHeardTime { get; private set; } = -1f;
        public int HeardCount { get; private set; }

        private void Awake()
        {
            if (_stats == null)
            {
                Debug.LogError($"{nameof(HearingSensor)}: falta asignar EnemyStats.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            NoiseSystem.OnNoise += HandleNoise;
        }

        private void OnDisable()
        {
            NoiseSystem.OnNoise -= HandleNoise;
        }

        private void HandleNoise(NoiseEvent noise)
        {
            if (noise.Source == gameObject)
            {
                return;
            }

            Vector3 ear = transform.position + Vector3.up * _stats.EyeHeight;
            Vector3 source = noise.Position + Vector3.up * NOISE_SOURCE_HEIGHT;

            // El ruido no atraviesa el suelo: otra planta no se oye
            if (Mathf.Abs(noise.Position.y - transform.position.y) > _stats.MaxHearingHeightDifference)
            {
                return;
            }

            // Los radios del GDD son distancias sobre el suelo; la altura ya la filtra la regla de plantas
            Vector3 flat = noise.Position - transform.position;
            flat.y = 0f;
            float distance = flat.magnitude;
            float radius = noise.Radius * _stats.HearingMultiplier;
            if (distance > radius)
            {
                return;   // ni sin muros llegaría: no hace falta contar paredes
            }

            int walls = CountWalls(ear, source, Vector3.Distance(ear, source));
            radius *= Mathf.Pow(_stats.WallAttenuation, walls);
            if (distance > radius)
            {
                return;
            }

            LastHeardPosition = noise.Position;
            LastHeardTime = Time.time;
            HeardCount++;
            OnHeard?.Invoke(noise);
        }

        // Cada collider distinto entre el oyente y el ruido cuenta como un muro
        private int CountWalls(Vector3 ear, Vector3 source, float distance)
        {
            Vector3 direction = (source - ear) / distance;
            int count = Physics.RaycastNonAlloc(ear, direction, _hits, distance, _walls, QueryTriggerInteraction.Ignore);
            int walls = 0;
            for (int i = 0; i < count; i++)
            {
                if (_hits[i].distance < distance - SOURCE_MARGIN)
                {
                    walls++;
                }
            }
            return walls;
        }
    }
}
