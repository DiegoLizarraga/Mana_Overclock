using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Grimorio.EditorTools
{
    // Junta muchas cajas pequeñas (ventanas, cornisas, marcas) en una sola malla sin collider.
    // Miles de ventanas como objetos sueltos hundirían el rendimiento; así cada edificio
    // dibuja sus ventanas en una sola llamada.
    public class BoxBatch
    {
        private static Mesh _cubeMesh;
        private readonly List<CombineInstance> _boxes = new List<CombineInstance>();

        public int Count => _boxes.Count;

        // Posición y tamaño en el espacio local del objeto que recibirá la malla
        public void Add(Vector3 localPosition, Vector3 size, Quaternion rotation)
        {
            _boxes.Add(new CombineInstance
            {
                mesh = CubeMesh(),
                transform = Matrix4x4.TRS(localPosition, rotation, size),
            });
        }

        public void Add(Vector3 localPosition, Vector3 size)
        {
            Add(localPosition, size, Quaternion.identity);
        }

        // Crea el objeto hijo con la malla combinada. No hace nada si el lote está vacío.
        public GameObject Build(string name, Transform parent, Material material)
        {
            if (_boxes.Count == 0)
            {
                return null;
            }

            Mesh mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32 };
            mesh.CombineMeshes(_boxes.ToArray(), true, true);
            mesh.RecalculateBounds();

            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = material;
            go.isStatic = true;
            return go;
        }

        private static Mesh CubeMesh()
        {
            if (_cubeMesh == null)
            {
                GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
                _cubeMesh = temp.GetComponent<MeshFilter>().sharedMesh;
                Object.DestroyImmediate(temp);
            }
            return _cubeMesh;
        }
    }
}
