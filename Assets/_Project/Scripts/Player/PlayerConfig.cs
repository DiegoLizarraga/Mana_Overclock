using UnityEngine;

namespace Grimorio
{
    // Números de diseño del jugador. Los valores por defecto son los iniciales del GDD 6.6;
    // los que mandan son los del asset en Assets/_Project/Data.
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Grimorio/Player Config")]
    public class PlayerConfig : ScriptableObject
    {
        [Header("Velocidades (m/s)")]
        [SerializeField, Min(0f)] private float _walkSpeed = 3.2f;
        [SerializeField, Min(0f)] private float _runSpeed = 6.0f;
        [SerializeField, Min(0f)] private float _crouchSpeed = 1.6f;

        [Header("Postura")]
        [Tooltip("Altura (m) de la cápsula de pie")]
        [SerializeField, Min(0.5f)] private float _standingHeight = 1.8f;
        [Tooltip("Altura (m) de la cápsula agachado")]
        [SerializeField, Min(0.5f)] private float _crouchHeight = 1.1f;
        [Tooltip("Segundos que tarda en pasar de una altura a otra")]
        [SerializeField, Min(0.01f)] private float _heightTransitionTime = 0.15f;
        [Tooltip("Activado: Ctrl/C alterna agachado. Desactivado: hay que mantener la tecla")]
        [SerializeField] private bool _crouchIsToggle = true;

        [Header("Controles")]
        [Tooltip("CharacterRelative: W avanza, S retrocede, A/D giran (cámara a la espalda). CameraRelative: WASD respecto a la cámara")]
        [SerializeField] private ControlScheme _controlScheme = ControlScheme.CharacterRelative;
        [Tooltip("Grados por segundo que gira el personaje con A/D (solo en CharacterRelative)")]
        [SerializeField, Min(0f)] private float _turnSpeed = 150f;
        [Tooltip("Velocidad al retroceder con S, como fracción de la de andar (solo en CharacterRelative)")]
        [SerializeField, Range(0.1f, 1f)] private float _backwardSpeedFactor = 0.6f;

        [Header("Respuesta")]
        [Tooltip("Tiempo aproximado (s) para alcanzar la velocidad objetivo al arrancar o frenar")]
        [SerializeField, Min(0.01f)] private float _accelerationTime = 0.1f;
        [Tooltip("Tiempo aproximado (s) para girar hacia la dirección de movimiento")]
        [SerializeField, Min(0.01f)] private float _turnSmoothTime = 0.1f;

        [Header("Gravedad (m/s²)")]
        [SerializeField] private float _gravity = -20f;
        [Tooltip("Velocidad vertical (m/s) mientras pisa suelo, para que no rebote al bajar rampas")]
        [SerializeField] private float _groundedVerticalSpeed = -2f;

        [Header("Visibilidad (GDD 6.2)")]
        [SerializeField, Min(0f)] private float _standingVisibility = 1f;
        [SerializeField, Min(0f)] private float _crouchVisibility = 0.45f;
        [SerializeField, Min(0f)] private float _stillVisibility = 0.8f;
        [SerializeField, Min(0f)] private float _walkVisibility = 1f;
        [SerializeField, Min(0f)] private float _runVisibility = 1.4f;
        [Tooltip("Iluminación (intensidad / distancia²) que cuenta como luz plena")]
        [SerializeField, Min(0.01f)] private float _fullLightIlluminance = 1f;
        [Tooltip("Peso de la luna (luz direccional) en la luz recibida")]
        [SerializeField, Min(0f)] private float _moonlightWeight = 0.5f;
        [Tooltip("Luz recibida a partir de la cual estás 'iluminado'")]
        [SerializeField, Range(0f, 1f)] private float _litThreshold = 0.5f;
        [Tooltip("Luz recibida a partir de la cual estás en 'penumbra'")]
        [SerializeField, Range(0f, 1f)] private float _dimThreshold = 0.15f;
        [Tooltip("Altura (m) sobre los pies a la que se mide la luz")]
        [SerializeField, Min(0f)] private float _lightSampleHeight = 1f;
        [Tooltip("Segundos entre mediciones de visibilidad")]
        [SerializeField, Min(0.02f)] private float _visibilityInterval = 0.1f;

        [Header("Ruido de pasos (GDD 6.1 y 6.3)")]
        [Tooltip("Metros recorridos entre un paso y el siguiente")]
        [SerializeField, Min(0.1f)] private float _stepDistance = 0.8f;
        [Tooltip("Radio (m) del ruido de cada paso andando")]
        [SerializeField, Min(0f)] private float _walkNoiseRadius = 2f;
        [Tooltip("Radio (m) del ruido de cada paso corriendo")]
        [SerializeField, Min(0f)] private float _runNoiseRadius = 8f;
        [Tooltip("Radio (m) del ruido de cada paso agachado")]
        [SerializeField, Min(0f)] private float _crouchNoiseRadius = 0.5f;

        [Header("Maná (GDD 6.5)")]
        [SerializeField, Min(1f)] private float _maxMana = 100f;
        [Tooltip("Maná por segundo que se recupera")]
        [SerializeField, Min(0f)] private float _manaRegen = 5f;
        [Tooltip("Segundos tras lanzar antes de empezar a recuperar")]
        [SerializeField, Min(0f)] private float _manaRegenDelay = 2.5f;
        [Tooltip("Maná por segundo mientras algún autómata está en Alerta")]
        [SerializeField, Min(0f)] private float _manaRegenDuringAlert = 2f;

        [Header("Lanzar hechizos (GDD 7)")]
        [Tooltip("Radio (m) del ruido que hace lanzar un hechizo donde estás")]
        [SerializeField, Min(0f)] private float _castNoiseRadius = 6f;
        [Tooltip("Segundos mínimos entre dos lanzamientos")]
        [SerializeField, Min(0f)] private float _castInterval = 0.3f;
        [Tooltip("Altura (m) sobre los pies desde la que salen los hechizos (las manos)")]
        [SerializeField, Min(0f)] private float _castOriginHeight = 1.2f;

        [Tooltip("Grados que se levanta la puntería respecto a la cámara. Igual al ángulo inicial de la cámara: " +
                 "con la vista en su posición normal se apunta en horizontal")]
        [SerializeField, Range(0f, 60f)] private float _aimPitchOffset = 20f;

        [Header("Estudiar hechizos (GDD 7.1)")]
        [Tooltip("Distancia máxima (m) al autómata para poder estudiarlo")]
        [SerializeField, Min(0f)] private float _studyRange = 12f;
        [Tooltip("Segundos acumulados de observación para aprender el hechizo")]
        [SerializeField, Min(0.1f)] private float _studyTime = 4f;
        [Tooltip("Parte de la barra que se conserva si te detectan (0.5 = se vacía a la mitad)")]
        [SerializeField, Range(0f, 1f)] private float _studyKeptOnDetection = 0.5f;

        public float StudyRange => _studyRange;
        public float StudyTime => _studyTime;
        public float StudyKeptOnDetection => _studyKeptOnDetection;

        public float AimPitchOffset => _aimPitchOffset;
        public float CastNoiseRadius => _castNoiseRadius;
        public float CastInterval => _castInterval;
        public float CastOriginHeight => _castOriginHeight;

        public float MaxMana => _maxMana;
        public float ManaRegen => _manaRegen;
        public float ManaRegenDelay => _manaRegenDelay;
        public float ManaRegenDuringAlert => _manaRegenDuringAlert;

        public float StepDistance => _stepDistance;
        public float WalkNoiseRadius => _walkNoiseRadius;
        public float RunNoiseRadius => _runNoiseRadius;
        public float CrouchNoiseRadius => _crouchNoiseRadius;

        public float StandingVisibility => _standingVisibility;
        public float CrouchVisibility => _crouchVisibility;
        public float StillVisibility => _stillVisibility;
        public float WalkVisibility => _walkVisibility;
        public float RunVisibility => _runVisibility;
        public float FullLightIlluminance => _fullLightIlluminance;
        public float MoonlightWeight => _moonlightWeight;
        public float LitThreshold => _litThreshold;
        public float DimThreshold => _dimThreshold;
        public float LightSampleHeight => _lightSampleHeight;
        public float VisibilityInterval => _visibilityInterval;

        public ControlScheme ControlScheme => _controlScheme;
        public float TurnSpeed => _turnSpeed;
        public float BackwardSpeedFactor => _backwardSpeedFactor;
        public float WalkSpeed => _walkSpeed;
        public float RunSpeed => _runSpeed;
        public float CrouchSpeed => _crouchSpeed;
        public float StandingHeight => _standingHeight;
        public float CrouchHeight => _crouchHeight;
        public float HeightTransitionTime => _heightTransitionTime;
        public bool CrouchIsToggle => _crouchIsToggle;
        public float AccelerationTime => _accelerationTime;
        public float TurnSmoothTime => _turnSmoothTime;
        public float Gravity => _gravity;
        public float GroundedVerticalSpeed => _groundedVerticalSpeed;
    }
}
