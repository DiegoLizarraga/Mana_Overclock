using UnityEngine;

namespace Grimorio
{
    // Calcula cuánto te ve el mundo ahora mismo (GDD 6.2):
    // visibilidad (0–100) = luz recibida × factor de postura × factor de movimiento.
    // El factor de distancia lo aplica cada enemigo al mirarte, no aquí.
    // No detecta enemigos: solo mide.
    public class PlayerVisibility : MonoBehaviour
    {
        private const float MAX_VISIBILITY = 100f;
        private const float STILL_SPEED = 0.1f;           // por debajo de esto, "quieto"
        private const float OCCLUSION_MARGIN = 0.3f;      // el rayo se para antes de tocar la propia luz
        private const float SKY_CHECK_DISTANCE = 200f;

        [SerializeField] private PlayerConfig _config;
        [SerializeField] private PlayerMotor _motor;
        [Tooltip("Capas que tapan la luz")]
        [SerializeField] private LayerMask _occluders = 1;   // capa Default

        private Light[] _lights;
        private float _nextSample;

        public float Visibility { get; private set; }
        public float LightLevel { get; private set; }
        public LightBand Band { get; private set; }

        // Punto (pecho) donde se mide la luz y al que miran los enemigos
        public Vector3 SamplePoint => transform.position + Vector3.up * _config.LightSampleHeight;

        private void Awake()
        {
            if (_config == null || _motor == null)
            {
                Debug.LogError($"{nameof(PlayerVisibility)}: falta asignar PlayerConfig o PlayerMotor en el inspector.", this);
                enabled = false;
            }
        }

        private void Start()
        {
            // Las luces de la ciudad no cambian de sitio. Cuando se puedan apagar (Tinieblas, Arco),
            // se comprobará light.enabled en cada medición, que ya se hace abajo.
            _lights = FindObjectsByType<Light>(FindObjectsSortMode.None);
        }

        private void Update()
        {
            if (Time.time < _nextSample)
            {
                return;
            }

            _nextSample = Time.time + _config.VisibilityInterval;
            LightLevel = MeasureLight();
            Band = LightLevel >= _config.LitThreshold ? LightBand.Lit
                : LightLevel >= _config.DimThreshold ? LightBand.Dim
                : LightBand.Dark;
            Visibility = Mathf.Clamp(LightLevel * PostureFactor() * MovementFactor() * MAX_VISIBILITY, 0f, MAX_VISIBILITY);
        }

        // Luz recibida (0–1) a la altura del pecho, sumando las luces con línea de vista
        private float MeasureLight()
        {
            Vector3 sample = transform.position + Vector3.up * _config.LightSampleHeight;
            float illuminance = 0f;

            foreach (Light light in _lights)
            {
                illuminance += Contribution(light, sample);
            }

            // Luces que han aparecido durante la partida (chispas, explosiones)
            foreach (Light light in DynamicLight.All)
            {
                illuminance += Contribution(light, sample);
            }

            return Mathf.Clamp01(illuminance / _config.FullLightIlluminance);
        }

        private float Contribution(Light light, Vector3 sample)
        {
            if (light == null || !light.isActiveAndEnabled || light.intensity <= 0f)
            {
                return 0f;
            }

            if (light.type == LightType.Directional)
            {
                return MoonContribution(light, sample);
            }
            if (light.type == LightType.Point || light.type == LightType.Spot)
            {
                return LocalContribution(light, sample);
            }
            return 0f;
        }

        // Atenuación de URP: intensidad / distancia², desvaneciéndose suavemente hasta el alcance
        private float LocalContribution(Light light, Vector3 sample)
        {
            Vector3 toSample = sample - light.transform.position;
            float distanceSqr = toSample.sqrMagnitude;
            float rangeSqr = light.range * light.range;
            if (distanceSqr >= rangeSqr)
            {
                return 0f;
            }

            if (light.type == LightType.Spot &&
                Vector3.Angle(light.transform.forward, toSample) > light.spotAngle / 2f)
            {
                return 0f;
            }

            float distance = Mathf.Sqrt(distanceSqr);
            if (Physics.Raycast(sample, -toSample / distance, distance - OCCLUSION_MARGIN, _occluders, QueryTriggerInteraction.Ignore))
            {
                return 0f;   // algo tapa la luz
            }

            float fade = 1f - (distanceSqr / rangeSqr) * (distanceSqr / rangeSqr);
            fade *= fade;
            return light.intensity / Mathf.Max(distanceSqr, 1f) * fade;
        }

        // La luna solo cuenta si no hay nada entre el jugador y el cielo en su dirección
        private float MoonContribution(Light moon, Vector3 sample)
        {
            Vector3 towardMoon = -moon.transform.forward;
            if (Physics.Raycast(sample, towardMoon, SKY_CHECK_DISTANCE, _occluders, QueryTriggerInteraction.Ignore))
            {
                return 0f;
            }
            return moon.intensity * _config.MoonlightWeight;
        }

        private float PostureFactor()
        {
            return _motor.IsCrouching ? _config.CrouchVisibility : _config.StandingVisibility;
        }

        private float MovementFactor()
        {
            if (_motor.IsRunning)
            {
                return _config.RunVisibility;
            }
            return _motor.HorizontalSpeed < STILL_SPEED ? _config.StillVisibility : _config.WalkVisibility;
        }
    }
}
