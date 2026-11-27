using UnityEngine;

namespace Grimorio
{
    // Efecto de Chispa (GDD 7): proyectil con luz propia que, al llegar, deja una luz temporal
    // y hace ruido. Ambas luces cuentan en la visibilidad del jugador (DynamicLight).
    public static class SparkEffect
    {
        private const float PROJECTILE_SIZE = 0.15f;
        private const float FLIGHT_LIGHT_RANGE = 6f;
        private const float IMPACT_LIGHT_HEIGHT = 0.4f;   // la luz se levanta un poco del punto de impacto

        public static void Execute(SpellData spell, Vector3 origin, Vector3 target, Material sparkMaterial)
        {
            GameObject projectile = GameObject.CreatePrimitive(PrimitiveType.Cube);
            projectile.name = "SparkProjectile";
            Object.Destroy(projectile.GetComponent<Collider>());
            projectile.transform.position = origin;
            projectile.transform.localScale = Vector3.one * PROJECTILE_SIZE;
            MeshRenderer renderer = projectile.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = sparkMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            Light flightLight = projectile.AddComponent<Light>();
            flightLight.type = LightType.Point;
            flightLight.intensity = spell.FlightLightIntensity;
            flightLight.range = FLIGHT_LIGHT_RANGE;
            flightLight.color = spell.LightColor;
            flightLight.shadows = LightShadows.None;
            projectile.AddComponent<DynamicLight>();

            SpellProjectile mover = projectile.AddComponent<SpellProjectile>();
            mover.Launch(target, spell.ProjectileSpeed, point => Impact(spell, point));
        }

        private static void Impact(SpellData spell, Vector3 point)
        {
            GameObject glow = new GameObject("SparkImpactLight");
            glow.transform.position = point + Vector3.up * IMPACT_LIGHT_HEIGHT;
            glow.AddComponent<Light>();
            glow.AddComponent<TimedLight>().Begin(spell.ImpactLightIntensity, spell.ImpactLightRange,
                spell.ImpactLightDuration, spell.LightColor);
            glow.AddComponent<DynamicLight>();

            // El ruido del impacto no es del jugador: quien lo oiga irá a mirar allí
            NoiseSystem.Emit(point, spell.EffectNoiseRadius, spell.EffectNoiseIntensity, null);
        }
    }
}
