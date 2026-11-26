using UnityEngine;

namespace Grimorio
{
    // Medidor de detección de un autómata, de 0 a 100 (GDD 6.1). Suma mientras te ve y se enfría
    // cuando no. No cambia estados: eso lo hace EnemyBrain leyendo Value.
    // Lo actualiza PerceptionManager a 10 Hz, justo después de la visión.
    public class DetectionMeter : MonoBehaviour
    {
        private const float MAX_VALUE = 100f;
        private const float MAX_VISIBILITY = 100f;

        [SerializeField] private EnemyStats _stats;

        public float Value { get; private set; }
        public float LastRate { get; private set; }

        private void Awake()
        {
            if (_stats == null)
            {
                Debug.LogError($"{nameof(DetectionMeter)}: falta asignar EnemyStats.", this);
                enabled = false;
            }
        }

        public void Tick(VisionSensor sensor, PlayerVisibility player, float deltaTime)
        {
            if (sensor.CanSeePlayer)
            {
                float visibility = player.Visibility / MAX_VISIBILITY;
                float weight = _stats.BaseDetectionWeight + (1f - _stats.BaseDetectionWeight) * visibility;
                float closeness = sensor.CurrentRange > 0f ? Mathf.Clamp01(sensor.DistanceToPlayer / sensor.CurrentRange) : 1f;
                float distanceFactor = Mathf.Lerp(1f, _stats.FarDistanceFactor, closeness);
                LastRate = _stats.MaxDetectionRate * weight * distanceFactor;
            }
            else
            {
                LastRate = -_stats.DetectionDecay;
            }

            Value = Mathf.Clamp(Value + LastRate * deltaTime, 0f, MAX_VALUE);
        }

        // Para casos que fuerzan la detección (ruido fuerte, aviso de otro autómata: iteraciones siguientes)
        public void Raise(float minimum)
        {
            Value = Mathf.Max(Value, Mathf.Clamp(minimum, 0f, MAX_VALUE));
        }
    }
}
