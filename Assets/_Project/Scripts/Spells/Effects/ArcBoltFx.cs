using UnityEngine;

namespace Grimorio
{
    // Rayo visible de Arco: una línea quebrada que cambia de forma varias veces (chisporrotea)
    // y se apaga en poco tiempo. Solo es visual: el aturdimiento lo aplica ArcEffect.
    [RequireComponent(typeof(LineRenderer))]
    public class ArcBoltFx : MonoBehaviour
    {
        private const int SEGMENTS = 10;
        private const float JITTER = 0.3f;           // desvío máximo (m) de cada quiebro
        private const float RESHAPE_INTERVAL = 0.04f;
        private const float WIDTH = 0.12f;

        private LineRenderer _line;
        private Vector3 _origin;
        private Vector3 _target;
        private Color _color;
        private float _duration;
        private float _startTime;
        private float _nextReshape;

        public void Begin(Vector3 origin, Vector3 target, Color color, float duration, Material material)
        {
            _line = GetComponent<LineRenderer>();
            _line.sharedMaterial = material;
            _line.widthMultiplier = WIDTH;
            _line.positionCount = SEGMENTS + 1;
            _line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _line.numCapVertices = 2;

            _origin = origin;
            _target = target;
            _color = color;
            _duration = Mathf.Max(duration, 0.01f);
            _startTime = Time.time;
            Reshape();
        }

        private void Update()
        {
            float age = Time.time - _startTime;
            if (age >= _duration)
            {
                Destroy(gameObject);
                return;
            }

            if (Time.time >= _nextReshape)
            {
                Reshape();
            }

            // Núcleo casi blanco que se apaga hacia el color del hechizo
            float fade = 1f - age / _duration;
            Color core = Color.Lerp(_color, Color.white, 0.6f);
            core.a = fade;
            Color tail = _color;
            tail.a = fade;
            _line.startColor = core;
            _line.endColor = tail;
        }

        private void Reshape()
        {
            _nextReshape = Time.time + RESHAPE_INTERVAL;
            for (int i = 0; i <= SEGMENTS; i++)
            {
                float t = i / (float)SEGMENTS;
                Vector3 point = Vector3.Lerp(_origin, _target, t);
                if (i > 0 && i < SEGMENTS)
                {
                    point += Random.insideUnitSphere * JITTER;
                }
                _line.SetPosition(i, point);
            }
        }
    }
}
