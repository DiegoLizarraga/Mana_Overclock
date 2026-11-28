using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Grimorio.EditorTools
{
    // Crea los niveles de calidad Baja / Media / Alta, cada uno con su copia del asset de URP
    // (menú Grimorio → Configurar calidad gráfica). Usa la API de Unity: nunca edita los .asset como texto.
    // Se puede repetir: si los niveles ya existen, solo vuelve a aplicar los valores.
    public static class GraphicsQualitySetup
    {
        private const string SOURCE_RP_ASSET = "Assets/Settings/PC_RPAsset.asset";
        private const string QUALITY_FOLDER = "Assets/_Project/Settings/Quality";
        private const string QUALITY_SETTINGS_PATH = "ProjectSettings/QualitySettings.asset";
        private const int DEFAULT_LEVEL = 1;   // Media

        private struct Preset
        {
            public string Name;
            public float RenderScale;
            public int Msaa;
            public float ShadowDistance;
            public int ShadowResolution;
            public int ShadowCascades;
            public bool SoftShadows;
            public bool Hdr;
        }

        // Valores técnicos de render (no son números de diseño del juego)
        private static readonly Preset[] PRESETS =
        {
            new Preset { Name = "Baja",  RenderScale = 0.75f, Msaa = 1, ShadowDistance = 30f, ShadowResolution = 512,  ShadowCascades = 1, SoftShadows = false, Hdr = false },
            new Preset { Name = "Media", RenderScale = 1f,    Msaa = 2, ShadowDistance = 50f, ShadowResolution = 1024, ShadowCascades = 2, SoftShadows = true,  Hdr = true },
            new Preset { Name = "Alta",  RenderScale = 1f,    Msaa = 4, ShadowDistance = 80f, ShadowResolution = 2048, ShadowCascades = 4, SoftShadows = true,  Hdr = true },
        };

        [MenuItem("Grimorio/Configurar calidad gráfica")]
        public static void Setup()
        {
            EnsureQualityLevels();
            Debug.Log("Grimorio: niveles de calidad Baja / Media / Alta configurados.");
        }

        public static void EnsureQualityLevels()
        {
            BootstrapSceneBuilder.EnsureFolder("Assets/_Project", "Settings");
            BootstrapSceneBuilder.EnsureFolder("Assets/_Project/Settings", "Quality");

            UniversalRenderPipelineAsset[] assets = new UniversalRenderPipelineAsset[PRESETS.Length];
            for (int i = 0; i < PRESETS.Length; i++)
            {
                assets[i] = GetOrCreateRenderAsset(PRESETS[i]);
            }

            Object qualitySettings = AssetDatabase.LoadAllAssetsAtPath(QUALITY_SETTINGS_PATH)[0];
            SerializedObject serialized = new SerializedObject(qualitySettings);
            SerializedProperty levels = serialized.FindProperty("m_QualitySettings");

            // Al crecer la lista, Unity copia el último nivel (PC) en los nuevos
            levels.arraySize = PRESETS.Length;
            for (int i = 0; i < PRESETS.Length; i++)
            {
                SerializedProperty level = levels.GetArrayElementAtIndex(i);
                level.FindPropertyRelative("name").stringValue = PRESETS[i].Name;
                level.FindPropertyRelative("customRenderPipeline").objectReferenceValue = assets[i];
                // El antiguo nivel "Mobile" estaba excluido para PC: Unity lo ocultaba en Windows y
                // los índices de calidad se desplazaban. Los tres niveles valen para todas las plataformas.
                SerializedProperty excluded = level.FindPropertyRelative("excludedTargetPlatforms");
                if (excluded != null)
                {
                    excluded.arraySize = 0;
                }
            }

            serialized.FindProperty("m_CurrentQuality").intValue = DEFAULT_LEVEL;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        private static UniversalRenderPipelineAsset GetOrCreateRenderAsset(Preset preset)
        {
            string path = $"{QUALITY_FOLDER}/URP_{preset.Name}.asset";
            UniversalRenderPipelineAsset asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            if (asset == null)
            {
                // Copia del asset de PC: conserva su renderer (Forward+) y el resto de ajustes
                AssetDatabase.CopyAsset(SOURCE_RP_ASSET, path);
                asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            }

            asset.renderScale = preset.RenderScale;
            asset.msaaSampleCount = preset.Msaa;
            asset.shadowDistance = preset.ShadowDistance;
            asset.mainLightShadowmapResolution = preset.ShadowResolution;
            asset.shadowCascadeCount = preset.ShadowCascades;
            asset.supportsHDR = preset.Hdr;

            // Las sombras suaves solo se pueden cambiar por su campo serializado
            SerializedObject serialized = new SerializedObject(asset);
            serialized.FindProperty("m_SoftShadowsSupported").boolValue = preset.SoftShadows;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(asset);
            return asset;
        }
    }
}
