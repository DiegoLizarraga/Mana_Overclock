using System.Collections.Generic;
using UnityEngine;

namespace Grimorio
{
    // Actualiza la percepción de todos los autómatas a 10 Hz (GDD 6.1, AGENT-BRIEF 5):
    // nunca un Update de percepción por enemigo. No contiene la lógica de ningún enemigo.
    public class PerceptionManager : MonoBehaviour
    {
        private const float TICK_INTERVAL = 0.1f;   // 10 Hz

        [SerializeField] private PlayerVisibility _player;

        private readonly List<VisionSensor> _sensors = new List<VisionSensor>();
        private readonly List<DetectionMeter> _meters = new List<DetectionMeter>();   // mismo índice que _sensors
        private float _nextTick;

        public IReadOnlyList<VisionSensor> Sensors => _sensors;

        private void Awake()
        {
            if (_player == null)
            {
                Debug.LogError($"{nameof(PerceptionManager)}: falta asignar el PlayerVisibility del jugador.", this);
                enabled = false;
            }
        }

        private void Start()
        {
            // Los autómatas del Recinto ya están en la escena al empezar. Los que aparezcan
            // después (capas de progresión, M6) se registrarán con Register.
            foreach (VisionSensor sensor in FindObjectsByType<VisionSensor>(FindObjectsSortMode.None))
            {
                Register(sensor);
            }
        }

        public void Register(VisionSensor sensor)
        {
            if (sensor != null && !_sensors.Contains(sensor))
            {
                _sensors.Add(sensor);
                _meters.Add(sensor.GetComponent<DetectionMeter>());
            }
        }

        public void Unregister(VisionSensor sensor)
        {
            int index = _sensors.IndexOf(sensor);
            if (index >= 0)
            {
                _sensors.RemoveAt(index);
                _meters.RemoveAt(index);
            }
        }

        private void Update()
        {
            if (Time.time < _nextTick)
            {
                return;
            }

            _nextTick = Time.time + TICK_INTERVAL;
            for (int i = _sensors.Count - 1; i >= 0; i--)
            {
                VisionSensor sensor = _sensors[i];
                if (sensor == null)
                {
                    _sensors.RemoveAt(i);
                    _meters.RemoveAt(i);
                    continue;
                }
                if (!sensor.isActiveAndEnabled)
                {
                    continue;
                }

                // Primero mira, después actualiza cuánto te ha detectado
                sensor.Tick(_player);
                DetectionMeter meter = _meters[i];
                if (meter != null && meter.isActiveAndEnabled)
                {
                    meter.Tick(sensor, _player, TICK_INTERVAL);
                }
            }
        }
    }
}
