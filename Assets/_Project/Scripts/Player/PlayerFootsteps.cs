using UnityEngine;

namespace Grimorio
{
    // Los pasos del jugador hacen ruido (GDD 6.1): cada cierta distancia recorrida en el suelo
    // emite un ruido con el radio de su forma de moverse. No decide quién lo oye.
    public class PlayerFootsteps : MonoBehaviour
    {
        private const float FOOTSTEP_INTENSITY = 0.2f;   // pasos: ruido débil, no despierta a nadie
        private const float TELEPORT_DISTANCE = 1f;      // m en un solo frame: más que correr a cualquier velocidad

        [SerializeField] private PlayerConfig _config;
        [SerializeField] private PlayerMotor _motor;

        private Vector3 _lastPosition;
        private float _distanceSinceStep;

        public float LastStepRadius { get; private set; }
        public float LastStepTime { get; private set; } = -1f;

        private void Awake()
        {
            if (_config == null || _motor == null)
            {
                Debug.LogError($"{nameof(PlayerFootsteps)}: falta asignar PlayerConfig o PlayerMotor en el inspector.", this);
                enabled = false;
            }
        }

        private void Start()
        {
            _lastPosition = transform.position;
        }

        private void Update()
        {
            Vector3 position = transform.position;
            Vector3 moved = position - _lastPosition;
            moved.y = 0f;
            _lastPosition = position;

            // Un salto así en un frame es un teletransporte (checkpoint, reaparición), no andar
            if (moved.sqrMagnitude > TELEPORT_DISTANCE * TELEPORT_DISTANCE)
            {
                _distanceSinceStep = 0f;
                return;
            }

            // En el aire no hay pasos (el aterrizaje hará su propio ruido más adelante)
            if (!_motor.IsGrounded)
            {
                return;
            }

            _distanceSinceStep += moved.magnitude;
            if (_distanceSinceStep < _config.StepDistance)
            {
                return;
            }

            _distanceSinceStep = 0f;
            LastStepRadius = CurrentRadius();
            LastStepTime = Time.time;
            NoiseSystem.Emit(position, LastStepRadius, FOOTSTEP_INTENSITY, gameObject);
        }

        private float CurrentRadius()
        {
            if (_motor.IsCrouching)
            {
                return _config.CrouchNoiseRadius;
            }
            return _motor.IsRunning ? _config.RunNoiseRadius : _config.WalkNoiseRadius;
        }
    }
}
