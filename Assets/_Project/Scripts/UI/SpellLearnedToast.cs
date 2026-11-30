using UnityEngine;
using UnityEngine.UI;

namespace Grimorio
{
    // Aviso en pantalla al aprender un hechizo: "Hechizo aprendido: Arco · tecla 3".
    // Se ve unos segundos y se desvanece. Provisional hasta la interfaz definitiva (M8).
    public class SpellLearnedToast : MonoBehaviour
    {
        private const float SHOW_SECONDS = 3.5f;
        private const float FADE_SECONDS = 1f;

        [SerializeField] private Grimoire _grimoire;
        [SerializeField] private Text _text;

        private float _hideAt = -1f;

        private void Awake()
        {
            if (_grimoire == null || _text == null)
            {
                Debug.LogError($"{nameof(SpellLearnedToast)}: faltan referencias.", this);
                enabled = false;
                return;
            }
            _text.enabled = false;
        }

        private void OnEnable()
        {
            if (_grimoire != null)
            {
                _grimoire.OnSpellLearned += Show;
            }
        }

        private void OnDisable()
        {
            if (_grimoire != null)
            {
                _grimoire.OnSpellLearned -= Show;
            }
        }

        private void Show(SpellData spell, int slot)
        {
            _text.text = $"Hechizo aprendido: {spell.DisplayName}  ·  tecla {slot + 1}";
            _text.enabled = true;
            _hideAt = Time.time + SHOW_SECONDS;
        }

        private void Update()
        {
            if (!_text.enabled)
            {
                return;
            }

            float remaining = _hideAt - Time.time;
            if (remaining <= 0f)
            {
                _text.enabled = false;
                return;
            }

            Color color = _text.color;
            color.a = Mathf.Clamp01(remaining / FADE_SECONDS);
            _text.color = color;
        }
    }
}
