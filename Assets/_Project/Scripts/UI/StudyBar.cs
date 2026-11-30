using UnityEngine;

namespace Grimorio
{
    // Barra de estudio sobre el autómata observado (GDD 12): solo se ve durante la observación.
    // Al dejar de estudiar se queda un momento a la vista (más apagada) para que se note
    // si se ha pausado o si ha bajado a la mitad porque te han visto.
    public class StudyBar : MonoBehaviour
    {
        private const float BAR_WIDTH = 0.8f;
        private const float LINGER_SECONDS = 1.5f;
        private const float CONSTANT_SIZE_DISTANCE = 5f;
        private static readonly int COLOR_ID = Shader.PropertyToID("_Color");

        private static readonly Color STUDYING = new Color(0.72f, 0.45f, 1f, 0.95f);
        private static readonly Color PAUSED = new Color(0.45f, 0.32f, 0.6f, 0.8f);
        private static readonly Color BACKGROUND = new Color(0f, 0f, 0f, 0.55f);

        [SerializeField] private StudySubject _subject;
        [SerializeField] private StudyTracker _tracker;
        [SerializeField] private MeshRenderer _background;
        [SerializeField] private MeshRenderer _fill;

        private MaterialPropertyBlock _block;
        private Camera _camera;
        private float _visibleUntil = -1f;

        private void Awake()
        {
            _block = new MaterialPropertyBlock();
            if (_subject == null || _tracker == null || _background == null || _fill == null)
            {
                Debug.LogError($"{nameof(StudyBar)}: faltan referencias.", this);
                enabled = false;
                return;
            }

            SetColor(_background, BACKGROUND);
            Show(false);
        }

        private void LateUpdate()
        {
            bool isCurrent = _tracker.CurrentSubject == _subject;
            bool studying = isCurrent && _tracker.CurrentStatus == StudyTracker.Status.Studying;
            if (studying)
            {
                _visibleUntil = Time.time + LINGER_SECONDS;
            }

            bool show = isCurrent && Time.time < _visibleUntil;
            Show(show);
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
                // Se estudia desde lejos (hasta 12 m): más allá de esta distancia la barra crece
                // para conservar su tamaño en pantalla
                float distance = Vector3.Distance(_camera.transform.position, transform.position);
                transform.localScale = Vector3.one * Mathf.Max(1f, distance / CONSTANT_SIZE_DISTANCE);
            }

            float fraction = Mathf.Clamp01(_tracker.CurrentProgress);
            Vector3 scale = _fill.transform.localScale;
            scale.x = Mathf.Max(0.001f, BAR_WIDTH * fraction);
            _fill.transform.localScale = scale;
            _fill.transform.localPosition = new Vector3(-BAR_WIDTH / 2f + scale.x / 2f, 0f, -0.01f);
            SetColor(_fill, studying ? STUDYING : PAUSED);
        }

        private void Show(bool show)
        {
            _background.enabled = show;
            _fill.enabled = show;
        }

        private void SetColor(MeshRenderer target, Color color)
        {
            target.GetPropertyBlock(_block);
            _block.SetColor(COLOR_ID, color);
            target.SetPropertyBlock(_block);
        }
    }
}
