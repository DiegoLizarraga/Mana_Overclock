using UnityEngine;

namespace Grimorio
{
    // Números de diseño de la cámara orbital. Valores iniciales del GDD 6.6.
    // ThirdPersonCamera los aplica cada frame, así que se pueden ajustar en Play.
    [CreateAssetMenu(fileName = "CameraConfig", menuName = "Grimorio/Camera Config")]
    public class CameraConfig : ScriptableObject
    {
        [Header("Órbita")]
        [Tooltip("Distancia (m) de la cámara al punto de mira")]
        [SerializeField, Min(0.5f)] private float _distance = 4f;
        [Tooltip("Ángulo vertical mínimo (°). Negativo = cámara por debajo del punto de mira")]
        [SerializeField, Range(-89f, 89f)] private float _minPitch = -30f;
        [SerializeField, Range(-89f, 89f)] private float _maxPitch = 70f;
        [Tooltip("Ángulo vertical (°) al empezar")]
        [SerializeField, Range(-89f, 89f)] private float _initialPitch = 20f;

        [Header("Seguimiento")]
        [Tooltip("Activado: la cámara se coloca sola detrás del jugador y el ratón no la gira en horizontal")]
        [SerializeField] private bool _followBehind = true;
        [Tooltip("Tiempo aproximado (s) que tarda la cámara en volver detrás del jugador cuando gira")]
        [SerializeField, Min(0.01f)] private float _followSmoothTime = 0.2f;

        [Header("Ratón")]
        [Tooltip("Grados que gira la cámara por cada píxel de movimiento horizontal del ratón")]
        [SerializeField, Min(0f)] private float _horizontalSensitivity = 0.1f;
        [Tooltip("Grados que gira la cámara por cada píxel de movimiento vertical del ratón")]
        [SerializeField, Min(0f)] private float _verticalSensitivity = 0.1f;
        [SerializeField] private bool _invertY = false;

        [Header("Punto de mira")]
        [Tooltip("Altura (m) sobre los pies del jugador a la que mira la cámara")]
        [SerializeField, Min(0f)] private float _targetHeight = 1.5f;

        [Header("Colisión")]
        [Tooltip("Distancia (m) que la cámara mantiene con suelo y paredes")]
        [SerializeField, Min(0.01f)] private float _collisionRadius = 0.2f;
        [Tooltip("Capas que la cámara no puede atravesar")]
        [SerializeField] private LayerMask _collisionLayers = 1; // capa Default
        [Tooltip("Cuánto (m) mira hacia arriba la detección de suelo. Pequeño para que en interiores no confunda el techo con el suelo")]
        [SerializeField, Min(0.1f)] private float _groundProbeHeight = 1.5f;
        [Tooltip("Distancia mínima (m) a la que la cámara se acerca al jugador cuando una pared se interpone")]
        [SerializeField, Min(0.1f)] private float _minDistanceWhenOccluded = 0.5f;

        public bool FollowBehind => _followBehind;
        public float FollowSmoothTime => _followSmoothTime;
        public float Distance => _distance;
        public float MinPitch => _minPitch;
        public float MaxPitch => _maxPitch;
        public float InitialPitch => _initialPitch;
        public float HorizontalSensitivity => _horizontalSensitivity;
        public float VerticalSensitivity => _verticalSensitivity;
        public bool InvertY => _invertY;
        public float TargetHeight => _targetHeight;
        public float CollisionRadius => _collisionRadius;
        public LayerMask CollisionLayers => _collisionLayers;
        public float GroundProbeHeight => _groundProbeHeight;
        public float MinDistanceWhenOccluded => _minDistanceWhenOccluded;
    }
}
