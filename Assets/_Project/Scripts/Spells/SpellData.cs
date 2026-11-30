using UnityEngine;

namespace Grimorio
{
    // Datos de un hechizo (GDD 7): un asset por hechizo. Solo datos; el comportamiento está en SpellCaster.
    [CreateAssetMenu(fileName = "Spell", menuName = "Grimorio/Spell")]
    public class SpellData : ScriptableObject
    {
        [SerializeField] private string _displayName = "Hechizo";
        [SerializeField] private SpellEffect _effect;
        [Tooltip("Maná que cuesta lanzarlo")]
        [SerializeField, Min(0f)] private float _cost = 10f;
        [Tooltip("Alcance máximo (m) desde el jugador")]
        [SerializeField, Min(0f)] private float _range = 15f;

        [Header("Efecto")]
        [Tooltip("Radio (m) del ruido que hace el efecto donde ocurre (Susurro: el propio susurro; Chispa: el impacto)")]
        [SerializeField, Min(0f)] private float _effectNoiseRadius = 10f;
        [Tooltip("Intensidad 0–1 de ese ruido (servirá para despertar o romper estados)")]
        [SerializeField, Range(0f, 1f)] private float _effectNoiseIntensity = 0.5f;

        [Header("Proyectil y luz (Chispa)")]
        [Tooltip("Velocidad (m/s) del proyectil")]
        [SerializeField, Min(0.1f)] private float _projectileSpeed = 25f;
        [Tooltip("Intensidad de la luz que lleva el proyectil mientras vuela")]
        [SerializeField, Min(0f)] private float _flightLightIntensity = 6f;
        [Tooltip("Intensidad de la luz que deja al impactar (una farola es 30)")]
        [SerializeField, Min(0f)] private float _impactLightIntensity = 15f;
        [Tooltip("Alcance (m) de la luz del impacto")]
        [SerializeField, Min(0f)] private float _impactLightRange = 10f;
        [Tooltip("Segundos que dura la luz del impacto (el último se apaga poco a poco)")]
        [SerializeField, Min(0f)] private float _impactLightDuration = 4f;
        [SerializeField] private Color _lightColor = new Color(1f, 0.78f, 0.35f);

        [Header("Aturdir (Arco)")]
        [Tooltip("Segundos que queda aturdido el autómata alcanzado")]
        [SerializeField, Min(0f)] private float _stunDuration = 4f;

        public float StunDuration => _stunDuration;
        public string DisplayName => _displayName;
        public float ProjectileSpeed => _projectileSpeed;
        public float FlightLightIntensity => _flightLightIntensity;
        public float ImpactLightIntensity => _impactLightIntensity;
        public float ImpactLightRange => _impactLightRange;
        public float ImpactLightDuration => _impactLightDuration;
        public Color LightColor => _lightColor;
        public float EffectNoiseRadius => _effectNoiseRadius;
        public float EffectNoiseIntensity => _effectNoiseIntensity;
        public SpellEffect Effect => _effect;
        public float Cost => _cost;
        public float Range => _range;
    }
}
