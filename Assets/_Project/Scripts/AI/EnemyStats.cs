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

        [Header("Detección (GDD 6.1)")]
        [Tooltip("Llenado máximo por segundo del medidor (0–100)")]
        [SerializeField, Min(0f)] private float _maxDetectionRate = 60f;
        [Tooltip("Parte del llenado que no depende de tu visibilidad: que te vean siempre cuenta algo")]
        [SerializeField, Range(0f, 1f)] private float _baseDetectionWeight = 0.25f;
        [Tooltip("Factor de distancia en el límite del alcance (pegado a él vale 1)")]
        [SerializeField, Range(0f, 1f)] private float _farDistanceFactor = 0.5f;
        [Tooltip("Lo que baja el medidor por segundo cuando no te ve")]
        [SerializeField, Min(0f)] private float _detectionDecay = 25f;
        [SerializeField, Range(0f, 100f)] private float _suspicionThreshold = 35f;
        [SerializeField, Range(0f, 100f)] private float _alertThreshold = 100f;

        [Header("Estados (GDD 6.1)")]
        [Tooltip("Segundos mirando alrededor al llegar al punto sospechoso")]
        [SerializeField, Min(0f)] private float _suspiciousLookTime = 3f;
        [Tooltip("Grados por segundo que gira mientras mira alrededor")]
        [SerializeField, Min(0f)] private float _scanTurnSpeed = 90f;
        [Tooltip("Segundos sin verte en Alerta antes de pasar a Búsqueda")]
        [SerializeField, Min(0f)] private float _alertLoseTime = 4f;
        [SerializeField, Min(0f)] private float _searchDuration = 12f;
        [Tooltip("Radio (m) alrededor del último punto conocido donde busca")]
        [SerializeField, Min(0f)] private float _searchRadius = 6f;
        [SerializeField, Min(0f)] private float _searchSpeed = 2.4f;
        [Tooltip("Segundos parado en cada punto de búsqueda")]
        [SerializeField, Min(0f)] private float _searchPause = 1f;
        [Tooltip("En Alerta se detiene a esta distancia (m) del jugador")]
        [SerializeField, Min(0f)] private float _catchDistance = 1.2f;

        public float MaxDetectionRate => _maxDetectionRate;
        public float BaseDetectionWeight => _baseDetectionWeight;
        public float FarDistanceFactor => _farDistanceFactor;
        public float DetectionDecay => _detectionDecay;
        public float SuspicionThreshold => _suspicionThreshold;
        public float AlertThreshold => _alertThreshold;
        public float SuspiciousLookTime => _suspiciousLookTime;
        public float ScanTurnSpeed => _scanTurnSpeed;
        public float AlertLoseTime => _alertLoseTime;
        public float SearchDuration => _searchDuration;
        public float SearchRadius => _searchRadius;
        public float SearchSpeed => _searchSpeed;
        public float SearchPause => _searchPause;
        public float CatchDistance => _catchDistance;

        [Header("Oído (GDD 6.1 y 6.3)")]
        [Tooltip("Multiplicador del radio de los ruidos que le llegan (sordo 0.5, bueno 1.25)")]
        [SerializeField, Min(0f)] private float _hearingMultiplier = 1f;
        [Tooltip("Cuánto deja pasar cada muro entre el ruido y el oyente")]
        [SerializeField, Range(0f, 1f)] private float _wallAttenuation = 0.5f;
        [Tooltip("Diferencia de altura (m) a partir de la cual el ruido es de otra planta y no se oye")]
        [SerializeField, Min(0f)] private float _maxHearingHeightDifference = 2.5f;

        [Header("Hechizo que ejecuta: Arco (GDD 7.1 y 8)")]
        [Tooltip("Si su objetivo está a esta distancia (m) o menos, descarga la porra")]
        [SerializeField, Min(0f)] private float _strikeRange = 2.5f;
        [Tooltip("Segundos de aviso antes de la descarga (regla de oro: 0.6–0.9 s)")]
        [SerializeField, Min(0f)] private float _strikeTelegraph = 0.7f;
        [Tooltip("Segundos que dura el destello de la descarga")]
        [SerializeField, Min(0f)] private float _strikeDuration = 0.25f;
        [Tooltip("Segundos mínimos entre una descarga y la siguiente")]
        [SerializeField, Min(0f)] private float _strikeCooldown = 2f;
        [Tooltip("Radio (m) del ruido de la descarga")]
        [SerializeField, Min(0f)] private float _strikeNoiseRadius = 6f;
        [Tooltip("Intensidad de la luz de la porra cargada (en Alerta)")]
        [SerializeField, Min(0f)] private float _batonGlowIntensity = 1.5f;
        [Tooltip("Intensidad máxima del parpadeo durante el aviso")]
        [SerializeField, Min(0f)] private float _batonTelegraphIntensity = 6f;
        [Tooltip("Intensidad del destello de la descarga (una farola es 30)")]
        [SerializeField, Min(0f)] private float _strikeFlashIntensity = 20f;
        [Tooltip("Alcance (m) de la luz de la porra")]
        [SerializeField, Min(0f)] private float _batonLightRange = 5f;
        [SerializeField] private Color _arcColor = new Color(0.45f, 0.75f, 1f);

        public float StrikeRange => _strikeRange;
        public float StrikeTelegraph => _strikeTelegraph;
        public float StrikeDuration => _strikeDuration;
        public float StrikeCooldown => _strikeCooldown;
        public float StrikeNoiseRadius => _strikeNoiseRadius;
        public float BatonGlowIntensity => _batonGlowIntensity;
        public float BatonTelegraphIntensity => _batonTelegraphIntensity;
        public float StrikeFlashIntensity => _strikeFlashIntensity;
        public float BatonLightRange => _batonLightRange;
        public Color ArcColor => _arcColor;

        public float HearingMultiplier => _hearingMultiplier;
        public float WallAttenuation => _wallAttenuation;
        public float MaxHearingHeightDifference => _maxHearingHeightDifference;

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
