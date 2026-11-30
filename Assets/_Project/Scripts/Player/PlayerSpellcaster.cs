using System;
using UnityEngine;

namespace Grimorio
{
    // Lanzar, apuntar y cambiar de hechizo (AGENT-BRIEF 5). Traduce el input en un lanzamiento:
    // elige el espacio, calcula a dónde apunta la mira, cobra el maná y pide a SpellCaster que lo ejecute.
    // No implementa efectos concretos.
    public class PlayerSpellcaster : MonoBehaviour
    {
        // La línea de la mira empieza un poco más allá del jugador para no chocar con él
        private const float AIM_START_OFFSET = 0.3f;

        [SerializeField] private PlayerConfig _config;
        [SerializeField] private InputReader _input;
        [SerializeField] private PlayerMana _mana;
        [SerializeField] private SpellCaster _caster;
        [Tooltip("Hechizos de cada espacio, en orden (tecla 1, tecla 2...)")]
        [SerializeField] private SpellData[] _slots;
        [Tooltip("Capas contra las que choca la mira")]
        [SerializeField] private LayerMask _aimLayers = (1 << 0) | (1 << 2);   // Default e Ignore Raycast

        private Camera _camera;
        private float _nextCastTime;

        public event Action<int> OnSlotChanged;

        public int SelectedSlot { get; private set; }
        public SpellData SelectedSpell => _slots != null && _slots.Length > 0 ? _slots[SelectedSlot] : null;
        public bool CanCastSelected => SelectedSpell != null && _mana.CanAfford(SelectedSpell.Cost) && Time.time >= _nextCastTime;
        public Vector3 AimPoint { get; private set; }
        public int CastCount { get; private set; }

        public Vector3 CastOrigin => transform.position + Vector3.up * _config.CastOriginHeight;

        private void Awake()
        {
            if (_config == null || _input == null || _mana == null || _caster == null || _slots == null || _slots.Length == 0)
            {
                Debug.LogError($"{nameof(PlayerSpellcaster)}: faltan referencias o hechizos en los espacios.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_input == null)
            {
                return;
            }
            _input.OnCastPressed += HandleCast;
            _input.OnSlotPressed += HandleSlot;
        }

        private void OnDisable()
        {
            if (_input == null)
            {
                return;
            }
            _input.OnCastPressed -= HandleCast;
            _input.OnSlotPressed -= HandleSlot;
        }

        private void Update()
        {
            if (_camera == null)
            {
                _camera = Camera.main;
            }
            if (SelectedSpell != null)
            {
                AimPoint = ComputeAimPoint(SelectedSpell.Range);
            }
        }

        public int SlotCount => _slots != null ? _slots.Length : 0;

        // Pone un hechizo recién aprendido en el siguiente espacio libre (GDD 9).
        // Devuelve su espacio (0 = tecla 1), o el que ya tenía si estaba puesto.
        public int AddSpell(SpellData spell)
        {
            int existing = Array.IndexOf(_slots, spell);
            if (existing >= 0)
            {
                return existing;
            }

            Array.Resize(ref _slots, _slots.Length + 1);
            _slots[_slots.Length - 1] = spell;
            return _slots.Length - 1;
        }

        private void HandleSlot(int slot)
        {
            if (slot < 0 || slot >= _slots.Length || slot == SelectedSlot)
            {
                return;
            }
            SelectedSlot = slot;
            OnSlotChanged?.Invoke(slot);
        }

        private void HandleCast()
        {
            TryCast();
        }

        // Público para poder probarlo sin ratón (CLI de pruebas)
        public bool TryCast()
        {
            SpellData spell = SelectedSpell;
            if (spell == null || Time.time < _nextCastTime || !_mana.Spend(spell.Cost))
            {
                return false;
            }

            _nextCastTime = Time.time + _config.CastInterval;
            AimPoint = ComputeAimPoint(spell.Range);
            _caster.Cast(spell, CastOrigin, AimPoint);
            CastCount++;
            return true;
        }

        // Dirección de puntería: hacia donde mira la cámara, levantada AimPitchOffset grados.
        // La cámara a la espalda mira 20° hacia abajo; sin esto el centro de la pantalla apuntaría
        // al suelo a 4 m. Con la vista en su ángulo normal se apunta en horizontal.
        public Vector3 AimDirection
        {
            get
            {
                if (_camera == null)
                {
                    return transform.forward;
                }
                Transform view = _camera.transform;
                return Quaternion.AngleAxis(-_config.AimPitchOffset, view.right) * view.forward;
            }
        }

        // Lo primero que toca la línea de puntería desde las manos, o su punto a 'range'.
        // La mira (Crosshair) se dibuja en este punto, así que nunca engaña.
        private Vector3 ComputeAimPoint(float range)
        {
            Vector3 direction = AimDirection;
            Vector3 start = CastOrigin + direction * AIM_START_OFFSET;

            if (Physics.Raycast(start, direction, out RaycastHit hit, range, _aimLayers, QueryTriggerInteraction.Ignore))
            {
                return hit.point;
            }

            return start + direction * range;
        }
    }
}
