using UnityEngine;

namespace Grimorio
{
    // Efecto de Susurro (GDD 7): un ruido en el punto exacto de la mira.
    // El ruido no es del jugador (source = null): quien lo oiga irá a investigar allí, no a ti.
    // Además se ven unas ondas donde suena, para que el jugador sepa dónde ha caído.
    public static class WhisperEffect
    {
        private const int RIPPLES = 3;
        private const float RIPPLE_DELAY = 0.18f;
        private const float RIPPLE_RADIUS = 1.6f;
        private const float RIPPLE_SECONDS = 0.9f;
        private const float RIPPLE_HEIGHT = 0.15f;   // un poco por encima del punto para no hundirse en el suelo

        public static void Execute(SpellData spell, Vector3 target, Material lineMaterial)
        {
            NoiseSystem.Emit(target, spell.EffectNoiseRadius, spell.EffectNoiseIntensity, null);

            if (lineMaterial == null)
            {
                return;
            }
            for (int i = 0; i < RIPPLES; i++)
            {
                GameObject ripple = new GameObject("WhisperRipple");
                ripple.AddComponent<LineRenderer>();
                ripple.AddComponent<WhisperRippleFx>().Begin(target + Vector3.up * RIPPLE_HEIGHT, spell.LightColor,
                    RIPPLE_RADIUS, RIPPLE_SECONDS, i * RIPPLE_DELAY, lineMaterial);
            }
        }
    }
}
