using UnityEditor;
using UnityEngine;

namespace Grimorio.EditorTools
{
    // Materiales de color liso (URP Lit) para el estilo low-poly plano (GDD 13).
    // Se guardan en Assets/_Project/Art/Materials. Si el material ya existe, se le aplican el color
    // y los valores pedidos, así que cambiar un color en un builder y regenerar actualiza el material.
    public static class FlatMaterials
    {
        private const string FOLDER = "Assets/_Project/Art/Materials";
        private const string LIT_SHADER = "Universal Render Pipeline/Lit";
        private const string PARTICLE_SHADER = "Universal Render Pipeline/Particles/Unlit";
        private const string VERTEX_COLOR_SHADER = "Sprites/Default";

        // Color mate (smoothness 0) o algo brillante si se pide, por ejemplo asfalto mojado
        public static Material Get(string name, Color color, float smoothness = 0f)
        {
            Material material = LoadOrCreate(name, LIT_SHADER);
            Apply(material, "_BaseColor", color);
            ApplyFloat(material, "_Smoothness", smoothness);
            return material;
        }

        // Material que brilla por sí mismo: ventanas encendidas, neones, focos, pantallas
        public static Material GetEmissive(string name, Color color, float intensity)
        {
            Material material = LoadOrCreate(name, LIT_SHADER);
            Apply(material, "_BaseColor", color);
            ApplyFloat(material, "_Smoothness", 0f);
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            Apply(material, "_EmissionColor", color * intensity);
            return material;
        }

        // Material de partículas sin iluminación (lluvia)
        public static Material GetParticle(string name, Color color)
        {
            Material material = LoadOrCreate(name, PARTICLE_SHADER);
            Apply(material, "_BaseColor", color);
            return material;
        }

        // Material sin luz, transparente y con color por vértice (ayudas visuales de depuración)
        public static Material GetVertexColor(string name)
        {
            return LoadOrCreate(name, VERTEX_COLOR_SHADER);
        }

        private static Material LoadOrCreate(string name, string shaderName)
        {
            BootstrapSceneBuilder.EnsureFolder("Assets/_Project", "Art");
            BootstrapSceneBuilder.EnsureFolder("Assets/_Project/Art", "Materials");

            string path = $"{FOLDER}/{name}.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find(shaderName));
                AssetDatabase.CreateAsset(material, path);
            }
            return material;
        }

        private static void Apply(Material material, string property, Color value)
        {
            if (material.GetColor(property) != value)
            {
                material.SetColor(property, value);
                EditorUtility.SetDirty(material);
            }
        }

        private static void ApplyFloat(Material material, string property, float value)
        {
            if (!Mathf.Approximately(material.GetFloat(property), value))
            {
                material.SetFloat(property, value);
                EditorUtility.SetDirty(material);
            }
        }
    }
}
