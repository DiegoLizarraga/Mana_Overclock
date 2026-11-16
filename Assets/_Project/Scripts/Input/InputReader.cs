using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Grimorio
{
    // Traduce teclado y ratón a valores y eventos de juego. No decide qué hacer con ellos.
    // Las acciones se definen en código (decisión 12 del GDD): no hay asset .inputactions.
    public class InputReader : MonoBehaviour
    {
        public event Action OnCrouchPressed;
        public event Action OnCrouchReleased;
        public event Action OnInteractPressed;

        private InputAction _move;
        private InputAction _look;
        private InputAction _sprint;
        private InputAction _crouch;
        private InputAction _interact;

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
        }

        private void OnEnable()
        {
            _crouch.performed += HandleCrouchPerformed;
            _crouch.canceled += HandleCrouchCanceled;
            _interact.performed += HandleInteractPerformed;

            _move.Enable();
            _look.Enable();
            _sprint.Enable();
            _crouch.Enable();
            _interact.Enable();
        }

        private void OnDisable()
        {
            _crouch.performed -= HandleCrouchPerformed;
            _crouch.canceled -= HandleCrouchCanceled;
            _interact.performed -= HandleInteractPerformed;

            _move.Disable();
            _look.Disable();
            _sprint.Disable();
            _crouch.Disable();
            _interact.Disable();
        }

        private void OnDestroy()
        {
            _move.Dispose();
            _look.Dispose();
            _sprint.Dispose();
            _crouch.Dispose();
            _interact.Dispose();
        }

        private void HandleCrouchPerformed(InputAction.CallbackContext context) => OnCrouchPressed?.Invoke();
        private void HandleCrouchCanceled(InputAction.CallbackContext context) => OnCrouchReleased?.Invoke();
        private void HandleInteractPerformed(InputAction.CallbackContext context) => OnInteractPressed?.Invoke();
    }
}
