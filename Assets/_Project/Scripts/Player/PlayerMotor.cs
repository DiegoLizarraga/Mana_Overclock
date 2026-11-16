using UnityEngine;

namespace Grimorio
{
    // Mueve al jugador con un CharacterController: andar, correr, gravedad y giro suave.
    // Agacharse llega en la iteración 4 de M1. Aquí no hay hechizos ni nada de sigilo.
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotor : MonoBehaviour
    {
        // Por debajo de esto el input se considera "sin mover" (evita giros con ruido mínimo)
        private const float MIN_INPUT_SQR = 0.0001f;

        [SerializeField] private PlayerConfig _config;
        [SerializeField] private InputReader _input;
        [Tooltip("Cámara de referencia para la dirección de WASD. Si se deja vacío, usa Camera.main")]
        [SerializeField] private Transform _cameraTransform;

        private CharacterController _controller;
        private Vector3 _horizontalVelocity;
        private Vector3 _accelerationRef;
        private float _verticalSpeed;
        private float _turnVelocity;

        public bool IsRunning { get; private set; }
        public bool IsGrounded => _controller.isGrounded;

        // Velocidad horizontal real (después de chocar con paredes), en m/s
        public float HorizontalSpeed
        {
            get
            {
                Vector3 v = _controller.velocity;
                v.y = 0f;
                return v.magnitude;
            }
        }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();

            if (_cameraTransform == null && Camera.main != null)
            {
                _cameraTransform = Camera.main.transform;
            }

            if (_config == null || _input == null)
            {
                Debug.LogError($"{nameof(PlayerMotor)}: falta asignar PlayerConfig o InputReader en el inspector.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            Vector3 direction = GetCameraRelativeDirection(_input.Move);
            bool hasInput = direction.sqrMagnitude > MIN_INPUT_SQR;

            UpdateHorizontalVelocity(direction, hasInput);
            if (hasInput)
            {
                RotateTowards(direction);
            }
            UpdateVerticalSpeed(dt);

            Vector3 motion = _horizontalVelocity + Vector3.up * _verticalSpeed;
            _controller.Move(motion * dt);
        }

        // Convierte WASD en una dirección sobre el suelo relativa a hacia dónde mira la cámara
        private Vector3 GetCameraRelativeDirection(Vector2 input)
        {
            if (_cameraTransform == null)
            {
                return new Vector3(input.x, 0f, input.y);
            }

            Vector3 forward = _cameraTransform.forward;
            Vector3 right = _cameraTransform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            return forward * input.y + right * input.x;
        }

        private void UpdateHorizontalVelocity(Vector3 direction, bool hasInput)
        {
            IsRunning = hasInput && _input.IsSprintHeld;
            float targetSpeed = IsRunning ? _config.RunSpeed : _config.WalkSpeed;
            Vector3 targetVelocity = direction * targetSpeed;

            _horizontalVelocity = Vector3.SmoothDamp(
                _horizontalVelocity, targetVelocity, ref _accelerationRef, _config.AccelerationTime);
        }

        private void RotateTowards(Vector3 direction)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            float angle = Mathf.SmoothDampAngle(
                transform.eulerAngles.y, targetAngle, ref _turnVelocity, _config.TurnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
        }

        private void UpdateVerticalSpeed(float dt)
        {
            // En el suelo se mantiene una velocidad pequeña hacia abajo para seguir pegado en rampas
            if (_controller.isGrounded && _verticalSpeed < 0f)
            {
                _verticalSpeed = _config.GroundedVerticalSpeed;
            }
            else
            {
                _verticalSpeed += _config.Gravity * dt;
            }
        }
    }
}
