using UnityEngine;

namespace Grimorio
{
    // El Androide de seguridad ejecuta Arco (GDD 7.1 y 8): una porra eléctrica.
    // En Alerta la porra está cargada y brilla; a corta distancia avisa y descarga.
    // No decide cuándo: se lo pide EnemyBrain. Todavía no hace daño (M5).
    public class EnemyArcStrike : MonoBehaviour
    {
        private enum Phase
        {
            Idle,
            Telegraph,
            Strike,
        }

        private const float FLICKER_SPEED = 30f;   // parpadeo del aviso (rad/s)

        [SerializeField] private EnemyStats _stats;
        [Tooltip("Luz de la porra (con DynamicLight: cuenta en la visibilidad del jugador)")]
        [SerializeField] private Light _batonLight;

        private Phase _phase = Phase.Idle;
        private float _phaseEndsAt;
        private float _nextStrikeAt;
        private Vector3 _target;

        // La porra está cargada: el autómata está ejecutando Arco (lo que se estudia)
        public bool IsEnergized { get; private set; }
        // Avisando o descargando: el cerebro no debe moverlo
        public bool IsStriking => _phase != Phase.Idle;
        public int StrikeCount { get; private set; }

        private void Awake()
        {
            if (_stats == null || _batonLight == null)
            {
                Debug.LogError($"{nameof(EnemyArcStrike)}: falta asignar EnemyStats o la luz de la porra.", this);
                enabled = false;
                return;
            }

            _batonLight.type = LightType.Point;
            _batonLight.color = _stats.ArcColor;
            _batonLight.range = _stats.BatonLightRange;
            _batonLight.shadows = LightShadows.None;
            _batonLight.enabled = false;
        }

        public void SetEnergized(bool energized)
        {
            IsEnergized = energized;
            if (!energized)
            {
                _phase = Phase.Idle;
            }
        }

        // Empieza una descarga hacia target si está a su alcance y no está recargando.
        // ignoreCooldown: la descarga final en tu último punto conocido no espera.
        public bool TryStrike(Vector3 target, bool ignoreCooldown = false)
        {
            if (!enabled || !IsEnergized || IsStriking || (!ignoreCooldown && Time.time < _nextStrikeAt))
            {
                return false;
            }

            Vector3 offset = target - transform.position;
            offset.y = 0f;
            if (offset.magnitude > _stats.StrikeRange)
            {
                return false;
            }

            _target = target;
            _phase = Phase.Telegraph;
            _phaseEndsAt = Time.time + _stats.StrikeTelegraph;
            return true;
        }

        private void Update()
        {
            if (_phase == Phase.Telegraph && Time.time >= _phaseEndsAt)
            {
                _phase = Phase.Strike;
                _phaseEndsAt = Time.time + _stats.StrikeDuration;
                StrikeCount++;
                NoiseSystem.Emit(_target, _stats.StrikeNoiseRadius, 1f, gameObject);
            }
            else if (_phase == Phase.Strike && Time.time >= _phaseEndsAt)
            {
                _phase = Phase.Idle;
                _nextStrikeAt = Time.time + _stats.StrikeCooldown;
            }

            UpdateLight();
        }

        private void UpdateLight()
        {
            _batonLight.enabled = IsEnergized;
            if (!IsEnergized)
            {
                return;
            }

            switch (_phase)
            {
                case Phase.Telegraph:
                    // Parpadea cada vez más fuerte hasta la descarga
                    float progress = 1f - Mathf.Clamp01((_phaseEndsAt - Time.time) / Mathf.Max(_stats.StrikeTelegraph, 0.01f));
                    float flicker = 0.5f + 0.5f * Mathf.Sin(Time.time * FLICKER_SPEED);
                    _batonLight.intensity = Mathf.Lerp(_stats.BatonGlowIntensity, _stats.BatonTelegraphIntensity, progress * flicker);
                    break;

                case Phase.Strike:
                    _batonLight.intensity = _stats.StrikeFlashIntensity;
                    break;

                default:
                    _batonLight.intensity = _stats.BatonGlowIntensity;
                    break;
            }
        }
    }
}
