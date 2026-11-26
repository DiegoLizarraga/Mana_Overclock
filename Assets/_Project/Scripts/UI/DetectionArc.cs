using UnityEngine;

namespace Grimorio
{
    // Indicador de detección sobre la cabeza de un autómata (GDD 6.1 y 12).
    // Barra que se llena con el medidor; solo se ve cuando es mayor que 0.
    // Amarillo en Patrulla/Sospecha, rojo en Alerta y naranja en Búsqueda.
    // Versión provisional de M2; el arco definitivo del HUD llega con la interfaz.
    public class DetectionArc : MonoBehaviour
    {
        private const float MAX_VALUE = 100f;
        private const float BAR_WIDTH = 0.8f;
        private static readonly int COLOR_ID = Shader.PropertyToID("_Color");

        private static readonly Color SUSPICION = new Color(1f, 0.85f, 0.2f, 0.95f);
        private static readonly Color ALERT = new Color(1f, 0.2f, 0.15f, 0.95f);
        private static readonly Color SEARCH = new Color(1f, 0.55f, 0.1f, 0.95f);
        private static readonly Color BACKGROUND = new Color(0f, 0f, 0f, 0.55f);

        [SerializeField] private DetectionMeter _meter;
        [SerializeField] private EnemyBrain _brain;
        [SerializeField] private MeshRenderer _background;
        [SerializeField] private MeshRenderer _fill;

        private MaterialPropertyBlock _block;
        private Camera _camera;

        private void Awake()
        {
            _block = new MaterialPropertyBlock();
            if (_meter == null || _brain == null || _background == null || _fill == null)
            {
                Debug.LogError($"{nameof(DetectionArc)}: faltan referencias.", this);
                enabled = false;
                return;
            }

            SetColor(_background, BACKGROUND);
        }

        private void LateUpdate()
        {
            float value = _meter.Value;
            bool show = value > 0f || _brain.CurrentState != EnemyBrain.State.Patrol;
            _background.enabled = show;
            _fill.enabled = show;
            if (!show)
            {
                return;
            }

            // Siempre de cara a la cámara
            if (_camera == null)
            {
                _camera = Camera.main;
            }
            if (_camera != null)
            {
                transform.rotation = _camera.transform.rotation;
            }

            // La barra se llena de izquierda a derecha
            float fraction = Mathf.Clamp01(value / MAX_VALUE);
            Vector3 scale = _fill.transform.localScale;
            scale.x = Mathf.Max(0.001f, BAR_WIDTH * fraction);
            _fill.transform.localScale = scale;
            _fill.transform.localPosition = new Vector3(-BAR_WIDTH / 2f + scale.x / 2f, 0f, -0.01f);

            Color color = _brain.CurrentState switch
            {
                EnemyBrain.State.Alert => ALERT,
                EnemyBrain.State.Search => SEARCH,
                _ => SUSPICION,
            };
            SetColor(_fill, color);
        }

        private void SetColor(MeshRenderer target, Color color)
        {
            target.GetPropertyBlock(_block);
            _block.SetColor(COLOR_ID, color);
            target.SetPropertyBlock(_block);
        }
    }
}
