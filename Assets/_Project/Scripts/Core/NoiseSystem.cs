using System;
using UnityEngine;

namespace Grimorio
{
    // Un ruido que acaba de ocurrir en el mundo
    public readonly struct NoiseEvent
    {
        public readonly Vector3 Position;
        public readonly float Radius;      // metros, antes de muros y oído del oyente
        public readonly float Intensity;   // 0–1; servirá para despertar o romper estados (GDD 6.4)
        public readonly GameObject Source; // quién lo hizo (para no oírse a sí mismo)

        public NoiseEvent(Vector3 position, float radius, float intensity, GameObject source)
        {
            Position = position;
            Radius = radius;
            Intensity = intensity;
            Source = source;
        }
    }

    // El único canal de ruido del juego (GDD 6.3): un evento, sin física ni AudioSource.
    // Quien hace ruido llama a Emit; quien escucha se suscribe a OnNoise y decide si le llega.
    public static class NoiseSystem
    {
        public static event Action<NoiseEvent> OnNoise;

        public static void Emit(Vector3 position, float radius, float intensity, GameObject source = null)
        {
            if (radius <= 0f)
            {
                return;
            }
            OnNoise?.Invoke(new NoiseEvent(position, radius, Mathf.Clamp01(intensity), source));
        }
    }
}
