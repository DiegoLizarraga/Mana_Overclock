using UnityEngine;

namespace Grimorio
{
    // Efecto de Susurro (GDD 7): un ruido en el punto exacto de la mira.
    // El ruido no es del jugador (source = null): quien lo oiga irá a investigar allí, no a ti.
    public static class WhisperEffect
    {
        public static void Execute(SpellData spell, Vector3 target)
        {
            NoiseSystem.Emit(target, spell.EffectNoiseRadius, spell.EffectNoiseIntensity, null);
        }
    }
}
