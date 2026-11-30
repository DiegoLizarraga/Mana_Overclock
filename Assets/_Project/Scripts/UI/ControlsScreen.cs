using UnityEngine;

namespace Grimorio
{
    // Pantalla de controles (GDD 12): aparece al empezar la partida con el juego en pausa.
    // Enter, Espacio o Esc la cierran; H la vuelve a abrir en cualquier momento.
    // Mientras está abierta, el jugador no se mueve ni lanza hechizos.
    public class ControlsScreen : MonoBehaviour
    {
        [SerializeField] private InputReader _input;
        [SerializeField] private GameObject _panel;
        [Tooltip("Lo que se desactiva mientras la pantalla está abierta (movimiento y hechizos)")]
        [SerializeField] private Behaviour[] _blockedWhileOpen;
        [SerializeField] private bool _showOnStart = true;

        private DebugOverlay _overlay;
        private float _timeScaleBeforeOpen = 1f;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            if (_input == null || _panel == null)
            {
                Debug.LogError($"{nameof(ControlsScreen)}: faltan referencias.", this);
                enabled = false;
                return;
            }
            _panel.SetActive(false);
        }

        private void OnEnable()
        {
            if (_input != null)
            {
                _input.OnHelpPressed += Toggle;
                _input.OnConfirmPressed += Close;
            }
        }

        private void OnDisable()
        {
            if (_input != null)
            {
                _input.OnHelpPressed -= Toggle;
                _input.OnConfirmPressed -= Close;
            }
        }

        private void Start()
        {
            _overlay = FindAnyObjectByType<DebugOverlay>();
            if (_showOnStart)
            {
                Open();
            }
        }

        private void Toggle()
        {
            if (IsOpen)
            {
                Close();
            }
            else
            {
                Open();
            }
        }

        public void Open()
        {
            if (IsOpen)
            {
                return;
            }

            IsOpen = true;
            _panel.SetActive(true);
            _timeScaleBeforeOpen = Time.timeScale;
            Time.timeScale = 0f;   // el mundo se detiene: nadie te ve mientras lees
            SetBlocked(true);
        }

        public void Close()
        {
            if (!IsOpen)
            {
                return;
            }

            IsOpen = false;
            _panel.SetActive(false);
            Time.timeScale = _timeScaleBeforeOpen > 0f ? _timeScaleBeforeOpen : 1f;
            SetBlocked(false);
        }

        private void SetBlocked(bool blocked)
        {
            if (_blockedWhileOpen != null)
            {
                foreach (Behaviour behaviour in _blockedWhileOpen)
                {
                    if (behaviour != null)
                    {
                        behaviour.enabled = !blocked;
                    }
                }
            }
            if (_overlay != null)
            {
                _overlay.Suppressed = blocked;
            }
        }

        private void OnDestroy()
        {
            // Si se sale de Play con la pantalla abierta, el tiempo no se queda parado
            if (IsOpen)
            {
                Time.timeScale = 1f;
            }
        }
    }
}
