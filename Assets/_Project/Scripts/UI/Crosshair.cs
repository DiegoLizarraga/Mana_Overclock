using UnityEngine;
using UnityEngine.UI;

namespace Grimorio
{
    // Mira (GDD 7, cómo se lanza): se dibuja en el punto exacto donde caerá el hechizo elegido.
    // Blanca si puedes lanzarlo; apagada si no te alcanza el maná o aún no ha pasado el intervalo.
    public class Crosshair : MonoBehaviour
    {
        private static readonly Color READY = new Color(1f, 1f, 1f, 0.9f);
        private static readonly Color NOT_READY = new Color(1f, 1f, 1f, 0.25f);

        [SerializeField] private PlayerSpellcaster _spellcaster;
        [SerializeField] private Image _image;

        private Camera _camera;

        private void Awake()
        {
            if (_spellcaster == null || _image == null)
            {
                Debug.LogError($"{nameof(Crosshair)}: faltan referencias.", this);
                enabled = false;
            }
        }

        private void LateUpdate()
        {
            if (_camera == null)
            {
                _camera = Camera.main;
                if (_camera == null)
                {
                    return;
                }
            }

            Vector3 screen = _camera.WorldToScreenPoint(_spellcaster.AimPoint);
            bool visible = screen.z > 0f;
            _image.enabled = visible;
            if (!visible)
            {
                return;
            }

            // En un Canvas Screen Space - Overlay la posición se da en píxeles de pantalla
            _image.rectTransform.position = new Vector3(screen.x, screen.y, 0f);
            _image.color = _spellcaster.CanCastSelected ? READY : NOT_READY;
        }
    }
}
