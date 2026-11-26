using UnityEngine;

namespace Grimorio
{
    // Números de diseño de un tipo de autómata (GDD 8). Un asset por arquetipo.
    // M2, iteración 1: solo movimiento y patrulla. Visión, oído y detección se añaden después.
    [CreateAssetMenu(fileName = "EnemyStats", menuName = "Grimorio/Enemy Stats")]
    public class EnemyStats : ScriptableObject
    {
        [Header("Movimiento (m/s)")]
        [SerializeField, Min(0f)] private float _patrolSpeed = 1.6f;
        [SerializeField, Min(0f)] private float _chaseSpeed = 4.5f;
        [Tooltip("Grados por segundo")]
        [SerializeField, Min(0f)] private float _angularSpeed = 360f;
        [Tooltip("m/s²")]
        [SerializeField, Min(0f)] private float _acceleration = 8f;
        [Tooltip("Distancia (m) a la que se da por alcanzado un punto de la ruta")]
        [SerializeField, Min(0.05f)] private float _arrivalDistance = 0.3f;

        [Header("Patrulla")]
        [Tooltip("Pausa mínima (s) en cada punto de la ruta")]
        [SerializeField, Min(0f)] private float _minPause = 2f;
        [Tooltip("Pausa máxima (s) en cada punto de la ruta")]
        [SerializeField, Min(0f)] private float _maxPause = 5f;

        [Header("Visión (GDD 6.1)")]
        [Tooltip("Apertura total del cono de visión, en grados")]
        [SerializeField, Range(1f, 360f)] private float _visionAngle = 110f;
        [Tooltip("Alcance (m) si el jugador está iluminado")]
        [SerializeField, Min(0f)] private float _litRange = 16f;
        [Tooltip("Alcance (m) si el jugador está en penumbra")]
        [SerializeField, Min(0f)] private float _dimRange = 9f;
        [Tooltip("Alcance (m) si el jugador está a oscuras. La oscuridad no es invulnerabilidad")]
        [SerializeField, Min(0f)] private float _darkRange = 3f;
        [Tooltip("Multiplicador del alcance por arquetipo (aguda 1.25, mala 0.7)")]
        [SerializeField, Min(0f)] private float _visionMultiplier = 1f;
        [Tooltip("Altura (m) de los ojos sobre los pies")]
        [SerializeField, Min(0f)] private float _eyeHeight = 1.68f;

        public float VisionAngle => _visionAngle;
        public float VisionMultiplier => _visionMultiplier;
        public float EyeHeight => _eyeHeight;

        // Alcance de visión según la banda de luz en la que está el jugador
        public float RangeFor(LightBand band)
        {
            float range = band switch
            {
                LightBand.Lit => _litRange,
                LightBand.Dim => _dimRange,
                _ => _darkRange,
            };
            return range * _visionMultiplier;
        }

        public float PatrolSpeed => _patrolSpeed;
        public float ChaseSpeed => _chaseSpeed;
        public float AngularSpeed => _angularSpeed;
        public float Acceleration => _acceleration;
        public float ArrivalDistance => _arrivalDistance;
        public float MinPause => _minPause;
        public float MaxPause => Mathf.Max(_minPause, _maxPause);
    }
}
