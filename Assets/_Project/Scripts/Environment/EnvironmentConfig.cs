using UnityEngine;

namespace Grimorio
{
    // Valores del ambiente que se pueden cambiar en partida: la versión de día de la ciudad y
    // lo que cambia con la calidad gráfica además del asset de URP. La noche es la que monta el builder.
    [CreateAssetMenu(fileName = "EnvironmentConfig", menuName = "Grimorio/Environment Config")]
    public class EnvironmentConfig : ScriptableObject
    {
        [Header("Día")]
        [SerializeField] private Color _sunColor = new Color(1f, 0.95f, 0.85f);
        [Tooltip("Intensidad del sol. Cuenta en la visibilidad del jugador como la luna (× su peso)")]
        [SerializeField, Min(0f)] private float _sunIntensity = 1.2f;
        [SerializeField] private Vector3 _sunRotation = new Vector3(50f, -30f, 0f);
        [SerializeField] private Color _dayAmbient = new Color(0.55f, 0.6f, 0.68f);
        [SerializeField] private Color _daySky = new Color(0.55f, 0.72f, 0.9f);
        [SerializeField] private Color _dayFogColor = new Color(0.7f, 0.78f, 0.88f);
        [SerializeField, Min(0f)] private float _dayFogDensity = 0.0015f;
        [Tooltip("¿Llueve de día?")]
        [SerializeField] private bool _rainDuringDay = false;
        [Tooltip("¿Farolas encendidas de día?")]
        [SerializeField] private bool _streetLightsDuringDay = false;

        [Header("Por nivel de calidad (Baja, Media, Alta)")]
        [Tooltip("Posprocesado (bloom, viñeta) activado en cada nivel")]
        [SerializeField] private bool[] _postProcessingPerLevel = { false, true, true };
        [Tooltip("Cantidad de lluvia en cada nivel (1 = la del builder)")]
        [SerializeField] private float[] _rainPerLevel = { 0.4f, 0.7f, 1f };

        public Color SunColor => _sunColor;
        public float SunIntensity => _sunIntensity;
        public Vector3 SunRotation => _sunRotation;
        public Color DayAmbient => _dayAmbient;
        public Color DaySky => _daySky;
        public Color DayFogColor => _dayFogColor;
        public float DayFogDensity => _dayFogDensity;
        public bool RainDuringDay => _rainDuringDay;
        public bool StreetLightsDuringDay => _streetLightsDuringDay;

        public bool PostProcessingFor(int level)
        {
            return _postProcessingPerLevel.Length == 0 || _postProcessingPerLevel[Mathf.Clamp(level, 0, _postProcessingPerLevel.Length - 1)];
        }

        public float RainFor(int level)
        {
            return _rainPerLevel.Length == 0 ? 1f : _rainPerLevel[Mathf.Clamp(level, 0, _rainPerLevel.Length - 1)];
        }
    }
}
