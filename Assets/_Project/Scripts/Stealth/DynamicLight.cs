using System.Collections.Generic;
using UnityEngine;

namespace Grimorio
{
    // Marca una luz que aparece durante la partida (chispas, explosiones, focos encendidos)
    // para que cuente en la visibilidad del jugador (GDD 6.2). Las luces que ya están en la escena
    // al empezar las encuentra PlayerVisibility por su cuenta; estas se registran al activarse.
    [RequireComponent(typeof(Light))]
    public class DynamicLight : MonoBehaviour
    {
        private static readonly HashSet<Light> _active = new HashSet<Light>();

        public static IReadOnlyCollection<Light> All => _active;

        private Light _light;

        private void Awake()
        {
            _light = GetComponent<Light>();
        }

        private void OnEnable()
        {
            _active.Add(_light);
        }

        private void OnDisable()
        {
            _active.Remove(_light);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _active.Clear();
        }
    }
}
