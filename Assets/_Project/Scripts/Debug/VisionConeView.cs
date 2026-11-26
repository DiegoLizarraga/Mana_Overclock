using UnityEngine;
using UnityEngine.InputSystem;

namespace Grimorio
{
    // Dibuja en el suelo el cono de visión de un autómata con su alcance actual (según tu luz):
    // verde si no te ve, rojo si te ve. Herramienta de depuración (AGENT-BRIEF regla 10):
    // F1 lo muestra u oculta junto al panel, y en la build final se desactiva.
    // No recorta el cono contra paredes: muestra el alcance, la línea de vista la decide el sensor.
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class VisionConeView : MonoBehaviour
    {
        private const int SEGMENTS = 32;
        private const float HEIGHT_ABOVE_GROUND = 0.2f;   // por encima de las aceras (0.15 m)
        private static readonly Color IDLE = new Color(0.3f, 1f, 0.4f, 0.22f);
        private static readonly Color SEES = new Color(1f, 0.2f, 0.15f, 0.35f);

        [SerializeField] private VisionSensor _sensor;

        private Mesh _mesh;
        private MeshRenderer _renderer;
        private Vector3[] _vertices;
        private Color[] _colors;
        private bool _visible = true;

        private void Awake()
        {
            if (!Debug.isDebugBuild || _sensor == null)
            {
                gameObject.SetActive(false);
                return;
            }

            _renderer = GetComponent<MeshRenderer>();
            _mesh = new Mesh { name = "VisionCone" };
            _mesh.MarkDynamic();
            GetComponent<MeshFilter>().sharedMesh = _mesh;

            // Abanico: el vértice 0 es el centro y los demás forman el arco
            _vertices = new Vector3[SEGMENTS + 2];
            _colors = new Color[SEGMENTS + 2];
            int[] triangles = new int[SEGMENTS * 3];
            for (int i = 0; i < SEGMENTS; i++)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = i + 2;
            }
            _mesh.vertices = _vertices;
            _mesh.triangles = triangles;
            transform.localPosition = Vector3.up * HEIGHT_ABOVE_GROUND;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f1Key.wasPressedThisFrame)
            {
                _visible = !_visible;
                _renderer.enabled = _visible;
            }

            if (!_visible)
            {
                return;
            }

            float range = _sensor.CurrentRange;
            float angle = _sensor.Stats.VisionAngle;
            Color color = _sensor.CanSeePlayer ? SEES : IDLE;

            _vertices[0] = Vector3.zero;
            _colors[0] = color;
            for (int i = 0; i <= SEGMENTS; i++)
            {
                float a = (-angle / 2f + angle * i / SEGMENTS) * Mathf.Deg2Rad;
                _vertices[i + 1] = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * range;
                _colors[i + 1] = color;
            }

            _mesh.vertices = _vertices;
            _mesh.colors = _colors;
            _mesh.RecalculateBounds();
        }
    }
}
