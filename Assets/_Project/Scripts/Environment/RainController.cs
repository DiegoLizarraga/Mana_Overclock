using UnityEngine;

namespace Grimorio
{
    // Para la lluvia cuando el jugador tiene un techo encima (interiores).
    // La lluvia cuelga del jugador; si el emisor queda dentro de un edificio alto, las gotas nacen
    // dentro de su volumen, no colisionan con él y acabarían cayendo dentro. Por eso, bajo techo,
    // se corta la emisión y se quitan las gotas que ya caen.
    // Son ajustes visuales del ambiente, no números de diseño del juego.
    [RequireComponent(typeof(ParticleSystem))]
    public class RainController : MonoBehaviour
    {
        private const float CHECK_INTERVAL = 0.25f;
        private const float HEAD_HEIGHT = 2.2f;          // el rayo sale por encima de la cabeza
        private const float ROOF_CHECK_DISTANCE = 80f;

        [Tooltip("Capas que cuentan como techo")]
        [SerializeField] private LayerMask _roofLayers = 1;   // capa Default

        private ParticleSystem _particles;
        private Transform _player;
        private float _nextCheck;
        private bool _isIndoors;

        private void Awake()
        {
            _particles = GetComponent<ParticleSystem>();
            _player = transform.parent;
        }

        private void Update()
        {
            if (_player == null || Time.time < _nextCheck)
            {
                return;
            }

            _nextCheck = Time.time + CHECK_INTERVAL;
            Vector3 origin = _player.position + Vector3.up * HEAD_HEIGHT;
            bool indoors = Physics.Raycast(origin, Vector3.up, ROOF_CHECK_DISTANCE, _roofLayers, QueryTriggerInteraction.Ignore);

            if (indoors == _isIndoors)
            {
                return;
            }

            _isIndoors = indoors;
            ParticleSystem.EmissionModule emission = _particles.emission;
            emission.enabled = !indoors;
            if (indoors)
            {
                _particles.Clear();
            }
        }
    }
}
