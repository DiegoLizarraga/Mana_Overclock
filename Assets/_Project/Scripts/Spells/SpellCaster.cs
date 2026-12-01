using System;
using UnityEngine;

namespace Grimorio
{
    // Ejecuta un SpellData (AGENT-BRIEF 5): el ruido de lanzar y el efecto de cada hechizo.
    // No sabe de teclas ni de maná: eso es de PlayerSpellcaster.
    public class SpellCaster : MonoBehaviour
    {
        private const float CAST_NOISE_INTENSITY = 0.4f;

        [SerializeField] private PlayerConfig _config;
        [Tooltip("Material brillante del proyectil de Chispa")]
        [SerializeField] private Material _sparkMaterial;
        [Tooltip("Material sin luz con color por vértice para el rayo de Arco y las ondas de Susurro")]
        [SerializeField] private Material _effectLineMaterial;

        public event Action<SpellData, Vector3> OnSpellCast;

        private void Awake()
        {
            if (_config == null)
            {
                Debug.LogError($"{nameof(SpellCaster)}: falta asignar PlayerConfig en el inspector.", this);
                enabled = false;
            }
        }

        // origin: desde dónde sale (las manos); target: el punto al que se apunta
        public void Cast(SpellData spell, Vector3 origin, Vector3 target)
        {
            // Lanzar un hechizo hace ruido donde estás (GDD 6.1)
            NoiseSystem.Emit(transform.position, _config.CastNoiseRadius, CAST_NOISE_INTENSITY, gameObject);

            switch (spell.Effect)
            {
                case SpellEffect.Whisper:
                    WhisperEffect.Execute(spell, target, _effectLineMaterial);
                    break;

                case SpellEffect.Spark:
                    SparkEffect.Execute(spell, origin, target, _sparkMaterial);
                    break;

                case SpellEffect.Arc:
                    ArcEffect.Execute(spell, origin, target, _effectLineMaterial, gameObject);
                    break;
            }

            OnSpellCast?.Invoke(spell, target);
        }
    }
}
