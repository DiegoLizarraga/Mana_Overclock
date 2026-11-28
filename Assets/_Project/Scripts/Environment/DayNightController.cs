using UnityEngine;
using UnityEngine.Rendering;

namespace Grimorio
{
    // Cambia la ciudad entre noche y día (opción provisional: F3; el menú de opciones llega en M8).
    // La noche es la que montó el builder: se guarda al empezar y se restaura al volver.
    // El día cambia el sol, el cielo, la niebla, las farolas y la lluvia. Afecta al sigilo:
    // el sol cuenta como luz en la visibilidad del jugador, así que de día se te ve mucho más.
    public class DayNightController : MonoBehaviour
    {
        private const string PREFS_KEY = "Grimorio.IsDay";

        [SerializeField] private EnvironmentConfig _config;
        [SerializeField] private InputReader _input;
        [SerializeField] private Light _sun;
        [Tooltip("Objeto que agrupa las farolas (sus luces se apagan de día)")]
        [SerializeField] private Transform _streetLights;
        [SerializeField] private RainController _rain;

        // Estado de noche tal como lo dejó el builder
        private Color _nightLightColor;
        private float _nightLightIntensity;
        private Quaternion _nightLightRotation;
        private Color _nightAmbient;
        private Color _nightFogColor;
        private float _nightFogDensity;
        private Color _nightSky;
        private Light[] _lamps;

        public bool IsDay { get; private set; }

        private void Awake()
        {
            if (_config == null || _input == null || _sun == null)
            {
                Debug.LogError($"{nameof(DayNightController)}: faltan EnvironmentConfig, InputReader o la luz del sol/luna.", this);
                enabled = false;
                return;
            }

            _nightLightColor = _sun.color;
            _nightLightIntensity = _sun.intensity;
            _nightLightRotation = _sun.transform.rotation;
            _nightAmbient = RenderSettings.ambientLight;
            _nightFogColor = RenderSettings.fogColor;
            _nightFogDensity = RenderSettings.fogDensity;
            _nightSky = Camera.main != null ? Camera.main.backgroundColor : _nightFogColor;
            _lamps = _streetLights != null ? _streetLights.GetComponentsInChildren<Light>(true) : new Light[0];
        }

        private void OnEnable()
        {
            if (_input != null)
            {
                _input.OnTimeOfDayPressed += Toggle;
            }
        }

        private void OnDisable()
        {
            if (_input != null)
            {
                _input.OnTimeOfDayPressed -= Toggle;
            }
        }

        private void Start()
        {
            SetDay(PlayerPrefs.GetInt(PREFS_KEY, 0) == 1);
        }

        public void Toggle()
        {
            SetDay(!IsDay);
        }

        public void SetDay(bool day)
        {
            IsDay = day;
            PlayerPrefs.SetInt(PREFS_KEY, day ? 1 : 0);

            _sun.color = day ? _config.SunColor : _nightLightColor;
            _sun.intensity = day ? _config.SunIntensity : _nightLightIntensity;
            _sun.transform.rotation = day ? Quaternion.Euler(_config.SunRotation) : _nightLightRotation;
            _sun.name = day ? "Sun" : "Moon";

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = day ? _config.DayAmbient : _nightAmbient;
            RenderSettings.fogColor = day ? _config.DayFogColor : _nightFogColor;
            RenderSettings.fogDensity = day ? _config.DayFogDensity : _nightFogDensity;

            Camera camera = Camera.main;
            if (camera != null)
            {
                camera.backgroundColor = day ? _config.DaySky : _nightSky;
            }

            bool lampsOn = !day || _config.StreetLightsDuringDay;
            foreach (Light lamp in _lamps)
            {
                lamp.enabled = lampsOn;
            }

            if (_rain != null)
            {
                _rain.SetRaining(!day || _config.RainDuringDay);
            }
        }
    }
}
