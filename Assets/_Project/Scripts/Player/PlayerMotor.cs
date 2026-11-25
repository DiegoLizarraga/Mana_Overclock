using UnityEngine;

namespace Grimorio
{
    // Mueve al jugador con un CharacterController: andar, correr, agacharse, gravedad y giro suave.
    // Aquí no hay hechizos ni nada de sigilo: solo movimiento y postura.
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotor : MonoBehaviour
    {
        // Por debajo de esto el input se considera "sin mover" (evita giros con ruido mínimo)
        private const float MIN_INPUT_SQR = 0.0001f;
        private const float MIN_AXIS_INPUT = 0.01f;

        // El sondeo de techo usa una esfera algo más estrecha que la cápsula para no rozar paredes
        private const float CEILING_PROBE_RADIUS_FACTOR = 0.9f;

        [SerializeField] private PlayerConfig _config;
        [SerializeField] private InputReader _input;
        [Tooltip("Cámara de referencia para la dirección de WASD. Si se deja vacío, usa Camera.main")]
        [SerializeField] private Transform _cameraTransform;
        [Tooltip("Malla visible del jugador. Se escala con la altura de la cápsula. Opcional")]
        [SerializeField] private Transform _body;

        private CharacterController _controller;
        private Vector3 _horizontalVelocity;
        private Vector3 _accelerationRef;
        private float _verticalSpeed;
        private float _turnVelocity;

        private bool _crouchToggled;
        private float _currentHeight;
        private Vector3 _bodyBaseScale;

        public bool IsRunning { get; private set; }
        public bool IsCrouching { get; private set; }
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
                return;
            }

            if (_body != null)
            {
                _bodyBaseScale = _body.localScale;
            }

            _currentHeight = _config.StandingHeight;
            ApplyHeight(_currentHeight);
        }

        private void OnEnable()
        {
            if (_input != null)
            {
                _input.OnCrouchPressed += HandleCrouchPressed;
            }
        }

        private void OnDisable()
        {
            if (_input != null)
            {
                _input.OnCrouchPressed -= HandleCrouchPressed;
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            Vector2 move = _input.Move;
            Vector3 direction;
            bool movingBackward = false;

            if (_config.ControlScheme == ControlScheme.CharacterRelative)
            {
                // A/D giran al personaje; W/S avanzan o retroceden hacia donde mira
                transform.Rotate(0f, move.x * _config.TurnSpeed * dt, 0f);
                float forwardInput = Mathf.Abs(move.y) > MIN_AXIS_INPUT ? Mathf.Sign(move.y) : 0f;
                direction = transform.forward * forwardInput;
                movingBackward = forwardInput < 0f;
            }
            else
            {
                direction = GetCameraRelativeDirection(move);
            }

            bool hasInput = direction.sqrMagnitude > MIN_INPUT_SQR;
            // Solo se corre hacia delante: retroceder con Shift no levanta ni acelera
            bool canSprint = hasInput && !movingBackward;

            UpdatePosture(canSprint, dt);
            UpdateHorizontalVelocity(direction, canSprint, movingBackward);
            if (hasInput && _config.ControlScheme == ControlScheme.CameraRelative)
            {
                RotateTowards(direction);
            }
            UpdateVerticalSpeed(dt);

            Vector3 motion = _horizontalVelocity + Vector3.up * _verticalSpeed;
            _controller.Move(motion * dt);
        }

        private void HandleCrouchPressed()
        {
            if (_config.CrouchIsToggle)
            {
                _crouchToggled = !_crouchToggled;
            }
        }

        // Decide si está agachado y ajusta la altura de la cápsula hacia la de esa postura
        private void UpdatePosture(bool hasInput, float dt)
        {
            bool wantsCrouch = _config.CrouchIsToggle ? _crouchToggled : _input.IsCrouchHeld;

            // Correr te levanta (GDD decisión 11). En modo alternar también quita el agachado.
            if (wantsCrouch && hasInput && _input.IsSprintHeld)
            {
                wantsCrouch = false;
                _crouchToggled = false;
            }

            // Nunca se levanta dentro de geometría: con techo encima sigue agachado
            IsCrouching = wantsCrouch || (_currentHeight < _config.StandingHeight && !HasRoomToStand());

            float targetHeight = IsCrouching ? _config.CrouchHeight : _config.StandingHeight;
            float heightRange = Mathf.Abs(_config.StandingHeight - _config.CrouchHeight);
            float step = heightRange / _config.HeightTransitionTime * dt;
            float newHeight = Mathf.MoveTowards(_currentHeight, targetHeight, step);

            if (!Mathf.Approximately(newHeight, _currentHeight))
            {
                _currentHeight = newHeight;
                ApplyHeight(_currentHeight);
            }
        }

        // Comprueba si hay hueco libre entre la cabeza actual y la altura de pie
        private bool HasRoomToStand()
        {
            float probeRadius = _controller.radius * CEILING_PROBE_RADIUS_FACTOR;
            Vector3 origin = transform.position + Vector3.up * (_currentHeight - _controller.radius);
            float distance = _config.StandingHeight - _currentHeight;

            // SphereCast ignora los colliders en los que ya empieza metido, así que no choca
            // con el propio CharacterController
            return !Physics.SphereCast(origin, probeRadius, Vector3.up, out _, distance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        }

        // Cambia la altura de la cápsula manteniendo los pies en el mismo sitio
        private void ApplyHeight(float height)
        {
            _controller.height = height;
            _controller.center = new Vector3(0f, height / 2f, 0f);

            if (_body != null)
            {
                float ratio = height / _config.StandingHeight;
                _body.localScale = new Vector3(_bodyBaseScale.x, _bodyBaseScale.y * ratio, _bodyBaseScale.z);
                _body.localPosition = new Vector3(_body.localPosition.x, height / 2f, _body.localPosition.z);
            }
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

        private void UpdateHorizontalVelocity(Vector3 direction, bool canSprint, bool movingBackward)
        {
            IsRunning = canSprint && !IsCrouching && _input.IsSprintHeld;

            float targetSpeed = _config.WalkSpeed;
            if (IsCrouching)
            {
                targetSpeed = _config.CrouchSpeed;
            }
            else if (IsRunning)
            {
                targetSpeed = _config.RunSpeed;
            }

            if (movingBackward)
            {
                targetSpeed *= _config.BackwardSpeedFactor;
            }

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
