using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Grimorio
{
    // Calidad gráfica Baja / Media / Alta (opción provisional: F2; el menú de opciones llega en M8).
    // Cambia el nivel de calidad de Unity (cada uno con su asset de URP), el posprocesado y la lluvia,
    // y lo recuerda entre partidas.
    public class GraphicsQuality : MonoBehaviour
    {
        private const string PREFS_KEY = "Grimorio.QualityLevel";

        [SerializeField] private EnvironmentConfig _config;
        [SerializeField] private InputReader _input;
        [Tooltip("Opcional: lluvia cuya cantidad depende de la calidad")]
        [SerializeField] private RainController _rain;

        public int Level => QualitySettings.GetQualityLevel();
        public string LevelName => QualitySettings.names[Level];

        private void Awake()
        {
            if (_config == null || _input == null)
            {
                Debug.LogError($"{nameof(GraphicsQuality)}: faltan EnvironmentConfig o InputReader.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_input != null)
            {
                _input.OnQualityCyclePressed += Cycle;
            }
        }

        private void OnDisable()
        {
            if (_input != null)
            {
                _input.OnQualityCyclePressed -= Cycle;
            }
        }

        private void Start()
        {
            int saved = PlayerPrefs.GetInt(PREFS_KEY, Level);
            SetLevel(saved);
        }

        public void Cycle()
        {
            SetLevel((Level + 1) % QualitySettings.names.Length);
        }

        public void SetLevel(int level)
        {
            level = Mathf.Clamp(level, 0, QualitySettings.names.Length - 1);
            QualitySettings.SetQualityLevel(level, true);
            PlayerPrefs.SetInt(PREFS_KEY, level);

            Camera camera = Camera.main;
            if (camera != null)
            {
                camera.GetUniversalAdditionalCameraData().renderPostProcessing = _config.PostProcessingFor(level);
            }
            if (_rain != null)
            {
                _rain.SetAmount(_config.RainFor(level));
            }
        }
    }
}
