using System;
using System.Collections.Generic;
using UnityEngine;

namespace Grimorio
{
    // Avisos globales del juego que interesan a sistemas que no se conocen entre sí
    // (AGENT-BRIEF 5: eventos C# en vez de buscar objetos).
    // Por ahora: cuántos autómatas están en Alerta (el maná regenera más lento, GDD 6.5).
    public static class GameEvents
    {
        private static readonly HashSet<object> _alerted = new HashSet<object>();

        public static event Action<bool> OnAnyAlertChanged;

        public static bool AnyAlert => _alerted.Count > 0;
        public static int AlertCount => _alerted.Count;

        // Lo llama cada autómata al entrar o salir de Alerta
        public static void ReportAlert(object enemy, bool isAlert)
        {
            bool before = AnyAlert;
            if (isAlert)
            {
                _alerted.Add(enemy);
            }
            else
            {
                _alerted.Remove(enemy);
            }

            if (before != AnyAlert)
            {
                OnAnyAlertChanged?.Invoke(AnyAlert);
            }
        }

        // Al entrar en Play sin recargar el dominio, el estado estático no debe arrastrarse
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _alerted.Clear();
            OnAnyAlertChanged = null;
        }
    }
}
