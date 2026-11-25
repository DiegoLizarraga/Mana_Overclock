using UnityEditor;
using UnityEngine;

namespace Grimorio.EditorTools
{
    // Materiales de color liso y sin brillo (URP Lit) para el estilo low-poly plano (GDD 13).
    // Se guardan en Assets/_Project/Art/Materials. Si el material ya existe, se le aplica el color
    // pedido, así que cambiar un color en un builder y regenerar actualiza el material.
    public static class FlatMaterials
    {
        private const string FOLDER = "Assets/_Project/Art/Materials";

        public static Material Get(string name, Color color)
        {
            BootstrapSceneBuilder.EnsureFolder("Assets/_Project", "Art");
            BootstrapSceneBuilder.EnsureFolder("Assets/_Project/Art", "Materials");

            string path = $"{FOLDER}/{name}.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                material.SetFloat("_Smoothness", 0f);
                material.SetColor("_BaseColor", color);
                AssetDatabase.CreateAsset(material, path);
                return material;
            }

            if (material.GetColor("_BaseColor") != color)
            {
                material.SetColor("_BaseColor", color);
                EditorUtility.SetDirty(material);
            }

            return material;
        }
    }
}
