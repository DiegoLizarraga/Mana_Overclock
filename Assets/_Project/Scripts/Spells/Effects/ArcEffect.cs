using UnityEngine;

namespace Grimorio
{
    // Efecto de Arco (GDD 7), versión básica de M4: una descarga instantánea desde las manos
    // hasta el punto de la mira. Si alcanza a un autómata, lo aturde. Deja un rayo visible,
    // un destello de luz (que también te ilumina a ti) y un ruido donde impacta.
    // El resto de usos (cámaras, generadores, cadenas entre mojados) llega en M7.
    public static class ArcEffect
    {
        private const int BOLT_SEGMENTS = 8;
        private const float BOLT_JITTER = 0.25f;     // desvío máximo (m) de cada quiebro del rayo
        private const float BOLT_WIDTH = 0.06f;
        private const float BOLT_SECONDS = 0.15f;
        private const float HIT_MARGIN = 0.2f;       // el rayo llega un poco más allá de la mira
        private static readonly int AIM_LAYERS = (1 << 0) | (1 << 2);   // Default e Ignore Raycast, como la mira

        public static void Execute(SpellData spell, Vector3 origin, Vector3 target, Material boltMaterial, GameObject caster)
        {
            Vector3 toTarget = target - origin;
            float distance = toTarget.magnitude;
            if (distance > 0.01f &&
                Physics.Raycast(origin, toTarget / distance, out RaycastHit hit, distance + HIT_MARGIN, AIM_LAYERS, QueryTriggerInteraction.Ignore))
            {
                EnemyBrain enemy = hit.collider.GetComponentInParent<EnemyBrain>();
                if (enemy != null)
                {
                    enemy.Stun(spell.StunDuration);
                }
            }

            DrawBolt(origin, target, boltMaterial);

            GameObject flash = new GameObject("ArcFlash");
            flash.transform.position = target;
            flash.AddComponent<Light>();
            flash.AddComponent<TimedLight>().Begin(spell.ImpactLightIntensity, spell.ImpactLightRange,
                spell.ImpactLightDuration, spell.LightColor);
            flash.AddComponent<DynamicLight>();

            NoiseSystem.Emit(target, spell.EffectNoiseRadius, spell.EffectNoiseIntensity, caster);
        }

        // Línea quebrada entre las manos y el impacto, que desaparece enseguida
        private static void DrawBolt(Vector3 origin, Vector3 target, Material material)
        {
            GameObject bolt = new GameObject("ArcBolt");
            LineRenderer line = bolt.AddComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.widthMultiplier = BOLT_WIDTH;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.positionCount = BOLT_SEGMENTS + 1;

            for (int i = 0; i <= BOLT_SEGMENTS; i++)
            {
                float t = i / (float)BOLT_SEGMENTS;
                Vector3 point = Vector3.Lerp(origin, target, t);
                if (i > 0 && i < BOLT_SEGMENTS)
                {
                    point += Random.insideUnitSphere * BOLT_JITTER;
                }
                line.SetPosition(i, point);
            }

            Object.Destroy(bolt, BOLT_SECONDS);
        }
    }
}
