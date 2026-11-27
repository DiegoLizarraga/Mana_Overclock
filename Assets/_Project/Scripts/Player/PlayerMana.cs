using UnityEngine;

namespace Grimorio
{
    // Maná del jugador (GDD 6.5): se gasta al lanzar y se recupera tras un retardo,
    // más despacio si algún autómata está en Alerta. No sabe de hechizos ni de interfaz.
    public class PlayerMana : MonoBehaviour
    {
        [SerializeField] private PlayerConfig _config;

        private float _lastSpendTime = float.NegativeInfinity;

        public float Current { get; private set; }
        public float Max => _config.MaxMana;
        public bool IsRegenerating { get; private set; }

        private void Awake()
        {
            if (_config == null)
            {
                Debug.LogError($"{nameof(PlayerMana)}: falta asignar PlayerConfig en el inspector.", this);
                enabled = false;
                return;
            }
            Current = _config.MaxMana;
        }

        public bool CanAfford(float cost)
        {
            return Current >= cost;
        }

        // Gasta si hay suficiente; si no, no gasta nada y devuelve false
        public bool Spend(float cost)
        {
            if (!CanAfford(cost))
            {
                return false;
            }
            Current -= cost;
            _lastSpendTime = Time.time;
            return true;
        }

        private void Update()
        {
            IsRegenerating = Current < _config.MaxMana && Time.time - _lastSpendTime >= _config.ManaRegenDelay;
            if (!IsRegenerating)
            {
                return;
            }

            float rate = GameEvents.AnyAlert ? _config.ManaRegenDuringAlert : _config.ManaRegen;
            Current = Mathf.Min(_config.MaxMana, Current + rate * Time.deltaTime);
        }
    }
}
