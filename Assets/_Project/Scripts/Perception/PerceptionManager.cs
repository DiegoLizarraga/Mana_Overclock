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
            }
        }

        public void Unregister(VisionSensor sensor)
        {
            _sensors.Remove(sensor);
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
                    continue;
                }
                if (sensor.isActiveAndEnabled)
                {
                    sensor.Tick(_player);
                }
            }
        }
    }
}
