using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Grimorio
{
    // Traduce teclado y ratón a valores y eventos de juego. No decide qué hacer con ellos.
    // Las acciones se definen en código (decisión 12 del GDD): no hay asset .inputactions.
    public class InputReader : MonoBehaviour
    {
        // Teclas de los espacios de hechizo (GDD 5: 1–5; de momento hay 2 espacios)
        private static readonly string[] SLOT_KEYS = { "<Keyboard>/1", "<Keyboard>/2", "<Keyboard>/3", "<Keyboard>/4", "<Keyboard>/5" };

        public event Action OnCrouchPressed;
        public event Action OnCrouchReleased;
        public event Action OnInteractPressed;
        public event Action OnCastPressed;
        public event Action<int> OnSlotPressed;   // 0 = tecla 1
        public event Action OnQualityCyclePressed;   // F2: calidad gráfica (provisional, menú en M8)
        public event Action OnTimeOfDayPressed;      // F3: día / noche (provisional, menú en M8)
        public event Action OnHelpPressed;           // H: ver los controles
        public event Action OnConfirmPressed;        // Enter, Espacio o Esc: cerrar la pantalla de controles

        private InputAction _move;
        private InputAction _look;
        private InputAction _sprint;
        private InputAction _crouch;
        private InputAction _interact;
        private InputAction _cast;
        private InputAction _qualityCycle;
        private InputAction _timeOfDay;
        private InputAction _help;
        private InputAction _confirm;
        private InputAction[] _slots;
        private Action<InputAction.CallbackContext>[] _slotHandlers;

        // Dirección WASD normalizada (x = lateral, y = adelante)
        public Vector2 Move => _move.ReadValue<Vector2>();

        // Desplazamiento del ratón en este frame, en píxeles
        public Vector2 Look => _look.ReadValue<Vector2>();

        public bool IsSprintHeld => _sprint.IsPressed();
        public bool IsCrouchHeld => _crouch.IsPressed();

        private void Awake()
        {
            _move = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
            _move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");

            _look = new InputAction("Look", InputActionType.Value, "<Mouse>/delta", expectedControlType: "Vector2");

            _sprint = new InputAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");

            // Agacharse con Ctrl o C (GDD 5)
            _crouch = new InputAction("Crouch", InputActionType.Button);
            _crouch.AddBinding("<Keyboard>/leftCtrl");
            _crouch.AddBinding("<Keyboard>/c");

            _interact = new InputAction("Interact", InputActionType.Button, "<Keyboard>/e");

            // Lanzar el hechizo activo con clic izquierdo (GDD 5)
            _cast = new InputAction("Cast", InputActionType.Button, "<Mouse>/leftButton");

            // Opciones provisionales hasta el menú de M8
            _qualityCycle = new InputAction("QualityCycle", InputActionType.Button, "<Keyboard>/f2");
            _timeOfDay = new InputAction("TimeOfDay", InputActionType.Button, "<Keyboard>/f3");

            // Pantalla de controles
            _help = new InputAction("Help", InputActionType.Button, "<Keyboard>/h");
            _confirm = new InputAction("Confirm", InputActionType.Button);
            _confirm.AddBinding("<Keyboard>/enter");
            _confirm.AddBinding("<Keyboard>/numpadEnter");
            _confirm.AddBinding("<Keyboard>/space");
            _confirm.AddBinding("<Keyboard>/escape");

            _slots = new InputAction[SLOT_KEYS.Length];
            _slotHandlers = new Action<InputAction.CallbackContext>[SLOT_KEYS.Length];
            for (int i = 0; i < SLOT_KEYS.Length; i++)
            {
                int slot = i;
                _slots[i] = new InputAction($"Slot{i + 1}", InputActionType.Button, SLOT_KEYS[i]);
                _slotHandlers[i] = _ => OnSlotPressed?.Invoke(slot);
            }
        }

        private void OnEnable()
        {
            _crouch.performed += HandleCrouchPerformed;
            _crouch.canceled += HandleCrouchCanceled;
            _interact.performed += HandleInteractPerformed;
            _cast.performed += HandleCastPerformed;
            _qualityCycle.performed += HandleQualityCyclePerformed;
            _timeOfDay.performed += HandleTimeOfDayPerformed;
            _help.performed += HandleHelpPerformed;
            _confirm.performed += HandleConfirmPerformed;
            _help.Enable();
            _confirm.Enable();
            for (int i = 0; i < _slots.Length; i++)
            {
                _slots[i].performed += _slotHandlers[i];
                _slots[i].Enable();
            }

            _move.Enable();
            _look.Enable();
            _sprint.Enable();
            _crouch.Enable();
            _interact.Enable();
            _cast.Enable();
            _qualityCycle.Enable();
            _timeOfDay.Enable();
        }

        private void OnDisable()
        {
            _crouch.performed -= HandleCrouchPerformed;
            _crouch.canceled -= HandleCrouchCanceled;
            _interact.performed -= HandleInteractPerformed;
            _cast.performed -= HandleCastPerformed;
            _qualityCycle.performed -= HandleQualityCyclePerformed;
            _timeOfDay.performed -= HandleTimeOfDayPerformed;
            _help.performed -= HandleHelpPerformed;
            _confirm.performed -= HandleConfirmPerformed;
            _help.Disable();
            _confirm.Disable();

            _move.Disable();
            _look.Disable();
            _sprint.Disable();
            _crouch.Disable();
            _interact.Disable();
            _cast.Disable();
            _qualityCycle.Disable();
            _timeOfDay.Disable();
            for (int i = 0; i < _slots.Length; i++)
            {
                _slots[i].performed -= _slotHandlers[i];
                _slots[i].Disable();
            }
        }

        private void OnDestroy()
        {
            _move.Dispose();
            _look.Dispose();
            _sprint.Dispose();
            _crouch.Dispose();
            _interact.Dispose();
            _cast.Dispose();
            _qualityCycle.Dispose();
            _timeOfDay.Dispose();
            _help.Dispose();
            _confirm.Dispose();
            foreach (InputAction slot in _slots)
            {
                slot.Dispose();
            }
        }

        private void HandleCrouchPerformed(InputAction.CallbackContext context) => OnCrouchPressed?.Invoke();
        private void HandleCrouchCanceled(InputAction.CallbackContext context) => OnCrouchReleased?.Invoke();
        private void HandleInteractPerformed(InputAction.CallbackContext context) => OnInteractPressed?.Invoke();
        private void HandleCastPerformed(InputAction.CallbackContext context) => OnCastPressed?.Invoke();
        private void HandleQualityCyclePerformed(InputAction.CallbackContext context) => OnQualityCyclePressed?.Invoke();
        private void HandleTimeOfDayPerformed(InputAction.CallbackContext context) => OnTimeOfDayPressed?.Invoke();
        private void HandleHelpPerformed(InputAction.CallbackContext context) => OnHelpPressed?.Invoke();
        private void HandleConfirmPerformed(InputAction.CallbackContext context) => OnConfirmPressed?.Invoke();
    }
}
