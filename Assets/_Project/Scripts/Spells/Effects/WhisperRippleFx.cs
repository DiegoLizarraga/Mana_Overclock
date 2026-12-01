using UnityEngine;

namespace Grimorio
{
    // Onda visible de Susurro: un anillo que se expande y se desvanece donde suena el susurro.
    // Solo lo ve el jugador para saber dónde ha caído; los autómatas reaccionan al ruido, no a esto.
    [RequireComponent(typeof(LineRenderer))]
    public class WhisperRippleFx : MonoBehaviour
    {
        private const int POINTS = 40;
        private const float WIDTH = 0.1f;

        private LineRenderer _line;
        private Color _color;
        private float _maxRadius;
        private float _duration;
        private float _startTime;

        public void Begin(Vector3 center, Color color, float maxRadius, float duration, float delay, Material material)
        {
            transform.position = center;
            _line = GetComponent<LineRenderer>();
            _line.sharedMaterial = material;
            _line.useWorldSpace = false;
            _line.loop = true;
            _line.widthMultiplier = WIDTH;
            _line.positionCount = POINTS;
            _line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _line.enabled = false;

            _color = color;
            _maxRadius = maxRadius;
            _duration = Mathf.Max(duration, 0.01f);
            _startTime = Time.time + delay;
        }

        private void Update()
        {
            float age = Time.time - _startTime;
            if (age < 0f)
            {
                return;
            }
            if (age >= _duration)
            {
                Destroy(gameObject);
                return;
            }

            _line.enabled = true;
            float t = age / _duration;
            // Sale rápido y frena al final, como una onda
            float radius = _maxRadius * (1f - (1f - t) * (1f - t));
            for (int i = 0; i < POINTS; i++)
            {
                float angle = i / (float)POINTS * Mathf.PI * 2f;
                _line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
            }

            Color color = _color;
            color.a = 1f - t;
            _line.startColor = color;
            _line.endColor = color;
        }
    }
}
