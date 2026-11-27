using UnityEngine;

namespace Grimorio
{
    // Luz temporal (impacto de Chispa): dura un tiempo, se apaga poco a poco al final y desaparece.
    // Cuenta en la visibilidad del jugador mientras existe (DynamicLight).
    [RequireComponent(typeof(Light))]
    public class TimedLight : MonoBehaviour
    {
        private const float FADE_TIME = 1f;   // último segundo apagándose

        private Light _light;
        private float _baseIntensity;
        private float _dieAt;

        public void Begin(float intensity, float range, float duration, Color color)
        {
            _light = GetComponent<Light>();
            _light.type = LightType.Point;
            _light.intensity = intensity;
            _light.range = range;
            _light.color = color;
            _light.shadows = LightShadows.None;
            _baseIntensity = intensity;
            _dieAt = Time.time + duration;
        }

        private void Update()
        {
            float remaining = _dieAt - Time.time;
            if (remaining <= 0f)
            {
                Destroy(gameObject);
                return;
            }
            _light.intensity = _baseIntensity * Mathf.Clamp01(remaining / FADE_TIME);
        }
    }
}
