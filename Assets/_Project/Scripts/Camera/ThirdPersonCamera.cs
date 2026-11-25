using Unity.Cinemachine;
using UnityEngine;

namespace Grimorio
{
    // Cámara en tercera persona sobre Cinemachine 3.
    // No calcula la órbita: aplica CameraConfig a OrbitalFollow, Decollider y Deoccluder,
    // y mueve los ejes de la órbita (sola detrás del jugador, o con el ratón).
    [RequireComponent(typeof(CinemachineOrbitalFollow))]
    [RequireComponent(typeof(CinemachineDecollider))]
    public class ThirdPersonCamera : MonoBehaviour
    {
        // Etiqueta del jugador: el Deoccluder no lo trata como obstáculo
        private const string PLAYER_TAG = "Player";

        [SerializeField] private CameraConfig _config;
        [SerializeField] private InputReader _input;
        [Tooltip("Punto al que sigue y mira la cámara (hijo del jugador). Su altura la fija CameraConfig")]
        [SerializeField] private Transform _target;

        private CinemachineOrbitalFollow _orbital;
        private CinemachineDecollider _decollider;
        private CinemachineDeoccluder _deoccluder;   // opcional: acerca la cámara si una pared tapa al jugador
        private float _followVelocity;

        private void Awake()
        {
            _orbital = GetComponent<CinemachineOrbitalFollow>();
            _decollider = GetComponent<CinemachineDecollider>();
            _deoccluder = GetComponent<CinemachineDeoccluder>();

            if (_config == null || _input == null || _target == null)
            {
                Debug.LogError($"{nameof(ThirdPersonCamera)}: falta asignar CameraConfig, InputReader o Target en el inspector.", this);
                enabled = false;
                return;
            }

            ApplyConfig();

            // Empieza detrás del objetivo, con el ángulo vertical inicial
            InputAxis horizontal = _orbital.HorizontalAxis;
            horizontal.Value = _target.eulerAngles.y;
            _orbital.HorizontalAxis = horizontal;

            InputAxis vertical = _orbital.VerticalAxis;
            vertical.Value = vertical.ClampValue(_config.InitialPitch);
            _orbital.VerticalAxis = vertical;
        }

        private void OnEnable()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void Update()
        {
            // Se reaplica cada frame para poder ajustar CameraConfig en Play y notarlo al momento
            ApplyConfig();
            Orbit(_input.Look);
        }

        private void Orbit(Vector2 mouseDelta)
        {
            float pitchSign = _config.InvertY ? 1f : -1f;

            InputAxis horizontal = _orbital.HorizontalAxis;
            if (_config.FollowBehind)
            {
                // La cámara vuelve sola detrás del jugador; el ratón no la gira en horizontal
                float behind = Mathf.SmoothDampAngle(horizontal.Value, _target.eulerAngles.y,
                    ref _followVelocity, _config.FollowSmoothTime);
                horizontal.Value = horizontal.ClampValue(behind);
            }
            else
            {
                horizontal.Value = horizontal.ClampValue(
                    horizontal.Value + mouseDelta.x * _config.HorizontalSensitivity);
            }
            _orbital.HorizontalAxis = horizontal;

            InputAxis vertical = _orbital.VerticalAxis;
            vertical.Value = vertical.ClampValue(
                vertical.Value + mouseDelta.y * _config.VerticalSensitivity * pitchSign);
            _orbital.VerticalAxis = vertical;
        }

        private void ApplyConfig()
        {
            _target.localPosition = new Vector3(0f, _config.TargetHeight, 0f);

            _orbital.OrbitStyle = CinemachineOrbitalFollow.OrbitStyles.Sphere;
            _orbital.Radius = _config.Distance;

            InputAxis vertical = _orbital.VerticalAxis;
            vertical.Range = new Vector2(_config.MinPitch, _config.MaxPitch);
            vertical.Wrap = false;
            vertical.Recentering.Enabled = false;
            vertical.Value = vertical.ClampValue(vertical.Value);
            _orbital.VerticalAxis = vertical;

            InputAxis horizontal = _orbital.HorizontalAxis;
            horizontal.Recentering.Enabled = false;
            _orbital.HorizontalAxis = horizontal;

            _decollider.CameraRadius = _config.CollisionRadius;

            CinemachineDecollider.DecollisionSettings decollision = _decollider.Decollision;
            decollision.Enabled = true;
            decollision.ObstacleLayers = _config.CollisionLayers;
            _decollider.Decollision = decollision;

            // La detección de suelo mira poco hacia arriba: con el valor por defecto (10 m),
            // en interiores tomaba el techo por suelo y subía la cámara por encima
            CinemachineDecollider.TerrainSettings terrain = _decollider.TerrainResolution;
            terrain.Enabled = true;
            terrain.TerrainLayers = _config.CollisionLayers;
            terrain.MaximumRaycast = _config.GroundProbeHeight;
            _decollider.TerrainResolution = terrain;

            if (_deoccluder != null)
            {
                _deoccluder.CollideAgainst = _config.CollisionLayers;
                _deoccluder.IgnoreTag = PLAYER_TAG;
                _deoccluder.MinimumDistanceFromTarget = _config.MinDistanceWhenOccluded;

                CinemachineDeoccluder.ObstacleAvoidance avoid = _deoccluder.AvoidObstacles;
                avoid.Enabled = true;
                avoid.Strategy = CinemachineDeoccluder.ObstacleAvoidance.ResolutionStrategy.PullCameraForward;
                avoid.CameraRadius = _config.CollisionRadius;
                _deoccluder.AvoidObstacles = avoid;
            }
        }
    }
}
