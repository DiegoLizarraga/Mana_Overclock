using UnityEngine;
using UnityEngine.InputSystem;

namespace Grimorio
{
    // Dibuja en el suelo un círculo con el radio de cada ruido (NoiseSystem) que se desvanece.
    // Herramienta de depuración (AGENT-BRIEF regla 10): F1 la muestra u oculta, y en la build final
    // se desactiva. Muestra el radio del ruido antes de muros; si alguien lo oye lo decide su oído.
    public class NoiseRingView : MonoBehaviour
    {
        private const int RING_COUNT = 8;
        private const int SEGMENTS = 40;
        private const float LIFETIME = 0.7f;
        private const float LINE_WIDTH = 0.06f;
        private const float HEIGHT_ABOVE_GROUND = 0.22f;
        private static readonly Color RING_COLOR = new Color(0.4f, 0.8f, 1f, 0.9f);

        [SerializeField] private Material _lineMaterial;

        private LineRenderer[] _rings;
        private float[] _bornAt;
        private int _next;
        private bool _visible = true;

        private void Awake()
        {
            if (!Debug.isDebugBuild || _lineMaterial == null)
            {
                enabled = false;
                return;
            }

            _rings = new LineRenderer[RING_COUNT];
            _bornAt = new float[RING_COUNT];
            for (int i = 0; i < RING_COUNT; i++)
            {
                GameObject ring = new GameObject($"NoiseRing_{i}");
                ring.transform.SetParent(transform, false);
                LineRenderer line = ring.AddComponent<LineRenderer>();
                line.sharedMaterial = _lineMaterial;
                line.loop = true;
                line.useWorldSpace = true;
                line.positionCount = SEGMENTS;
                line.widthMultiplier = LINE_WIDTH;
                line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                line.enabled = false;
                _rings[i] = line;
                _bornAt[i] = -LIFETIME;
            }
        }

        private void OnEnable()
        {
            NoiseSystem.OnNoise += HandleNoise;
        }

        private void OnDisable()
        {
            NoiseSystem.OnNoise -= HandleNoise;
        }

        private void HandleNoise(NoiseEvent noise)
        {
            if (!_visible || _rings == null)
            {
                return;
            }

            LineRenderer line = _rings[_next];
            _bornAt[_next] = Time.time;
            _next = (_next + 1) % RING_COUNT;

            Vector3 center = noise.Position + Vector3.up * HEIGHT_ABOVE_GROUND;
            for (int i = 0; i < SEGMENTS; i++)
            {
                float angle = i * Mathf.PI * 2f / SEGMENTS;
                line.SetPosition(i, center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * noise.Radius);
            }
            line.enabled = true;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f1Key.wasPressedThisFrame)
            {
                _visible = !_visible;
            }

            for (int i = 0; i < RING_COUNT; i++)
            {
                LineRenderer line = _rings[i];
                float age = Time.time - _bornAt[i];
                if (!_visible || age >= LIFETIME)
                {
                    line.enabled = false;
                    continue;
                }

                Color color = RING_COLOR;
                color.a *= 1f - age / LIFETIME;
                line.startColor = color;
                line.endColor = color;
            }
        }
    }
}
