using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Grimorio.EditorTools
{
    // Pasada 4 de la ciudad: noche, lluvia y posprocesado (GDD 13).
    // Luna fría y débil, ambiente azul oscuro, niebla, lluvia que sigue al jugador
    // y bloom para que brillen ventanas, farolas y neones.
    public static class CityAtmosphere
    {
        private const string VOLUME_PROFILE_PATH = "Assets/_Project/Art/CityNightVolume.asset";

        // Luna
        private static readonly Color MOON_COLOR = new Color(0.6f, 0.7f, 1f);
        private const float MOON_INTENSITY = 0.15f;
        private static readonly Vector3 MOON_ROTATION = new Vector3(40f, 150f, 0f);

        // Ambiente y niebla
        private static readonly Color AMBIENT = new Color(0.13f, 0.14f, 0.21f);
        private static readonly Color NIGHT_SKY = new Color(0.05f, 0.06f, 0.1f);
        private const float FOG_DENSITY = 0.007f;

        // Lluvia
        private const float RAIN_AREA = 40f;
        private const float RAIN_HEIGHT = 14f;
        private const float RAIN_RATE = 2500f;
        private const float RAIN_SPEED = 20f;
        private const float RAIN_LIFETIME = 1.1f;
        private const float RAIN_DROP_SIZE = 0.03f;
        private const int RAIN_MAX_PARTICLES = 5000;
        private static readonly Color RAIN_COLOR = new Color(0.62f, 0.68f, 0.8f);

        // Posprocesado
        private const float BLOOM_THRESHOLD = 0.85f;
        private const float BLOOM_INTENSITY = 1.3f;
        private const float BLOOM_SCATTER = 0.65f;
        private const float VIGNETTE_INTENSITY = 0.3f;

        public static void Apply(Transform player)
        {
            SetupMoon();
            SetupSkyAndFog();
            SetupRain(player);
            SetupPostProcessing();
        }

        private static void SetupMoon()
        {
            foreach (Light light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (light.type != LightType.Directional)
                {
                    continue;
                }

                light.name = "Moon";
                light.color = MOON_COLOR;
                light.intensity = MOON_INTENSITY;
                light.shadows = LightShadows.Soft;
                light.transform.rotation = Quaternion.Euler(MOON_ROTATION);
            }
        }

        private static void SetupSkyAndFog()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = AMBIENT;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = FOG_DENSITY;
            RenderSettings.fogColor = NIGHT_SKY;

            Camera camera = Camera.main;
            if (camera != null)
            {
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = NIGHT_SKY;
                camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            }
        }

        // La lluvia va colgada del jugador (que solo gira en horizontal) para caer siempre a su alrededor.
        // Las gotas se simulan en espacio de mundo, así que no se arrastran cuando el jugador se mueve.
        private static void SetupRain(Transform player)
        {
            GameObject rain = new GameObject("Rain");
            rain.transform.SetParent(player, false);
            rain.transform.localPosition = new Vector3(0f, RAIN_HEIGHT, 0f);
            rain.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);   // emite hacia abajo

            ParticleSystem particles = rain.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = particles.main;
            main.loop = true;
            main.startLifetime = RAIN_LIFETIME;
            main.startSpeed = RAIN_SPEED;
            main.startSize = RAIN_DROP_SIZE;
            main.maxParticles = RAIN_MAX_PARTICLES;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startColor = RAIN_COLOR;
            main.prewarm = true;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = RAIN_RATE;

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(RAIN_AREA, RAIN_AREA, 0.5f);

            // Las gotas mueren al tocar cualquier superficie: así no llueve dentro de los edificios
            ParticleSystem.CollisionModule collision = particles.collision;
            collision.enabled = true;
            collision.type = ParticleSystemCollisionType.World;
            collision.mode = ParticleSystemCollisionMode.Collision3D;
            collision.quality = ParticleSystemCollisionQuality.Medium;
            collision.lifetimeLoss = 1f;
            collision.collidesWith = 1;   // capa Default
            collision.enableDynamicColliders = false;

            ParticleSystemRenderer renderer = rain.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = 0.05f;
            renderer.lengthScale = 1f;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.sharedMaterial = FlatMaterials.GetParticle("City_Rain", RAIN_COLOR);

            // Bajo techo deja de llover (ver RainController)
            rain.AddComponent<RainController>();
        }

        private static void SetupPostProcessing()
        {
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VOLUME_PROFILE_PATH);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, VOLUME_PROFILE_PATH);
            }

            Bloom bloom = GetOrAdd<Bloom>(profile);
            bloom.threshold.Override(BLOOM_THRESHOLD);
            bloom.intensity.Override(BLOOM_INTENSITY);
            bloom.scatter.Override(BLOOM_SCATTER);

            Tonemapping tonemapping = GetOrAdd<Tonemapping>(profile);
            tonemapping.mode.Override(TonemappingMode.ACES);

            Vignette vignette = GetOrAdd<Vignette>(profile);
            vignette.intensity.Override(VIGNETTE_INTENSITY);

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();

            GameObject volumeObject = new GameObject("NightVolume");
            Volume volume = volumeObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = profile;
        }

        // Los efectos del perfil se guardan como sub-assets del propio perfil
        private static T GetOrAdd<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (profile.TryGet(out T component))
            {
                return component;
            }

            component = profile.Add<T>(true);
            component.name = typeof(T).Name;
            AssetDatabase.AddObjectToAsset(component, profile);
            return component;
        }
    }
}
