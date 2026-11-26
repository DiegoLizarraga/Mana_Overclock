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

        public float PatrolSpeed => _patrolSpeed;
        public float ChaseSpeed => _chaseSpeed;
        public float AngularSpeed => _angularSpeed;
        public float Acceleration => _acceleration;
        public float ArrivalDistance => _arrivalDistance;
        public float MinPause => _minPause;
        public float MaxPause => Mathf.Max(_minPause, _maxPause);
    }
}
