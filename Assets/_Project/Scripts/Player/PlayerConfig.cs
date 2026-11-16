using UnityEngine;

namespace Grimorio
{
    // Números de diseño del jugador. Los valores por defecto son los iniciales del GDD 6.6;
    // los que mandan son los del asset en Assets/_Project/Data.
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Grimorio/Player Config")]
    public class PlayerConfig : ScriptableObject
    {
        [Header("Velocidades (m/s)")]
        [SerializeField, Min(0f)] private float _walkSpeed = 3.2f;
        [SerializeField, Min(0f)] private float _runSpeed = 6.0f;

        [Header("Respuesta")]
        [Tooltip("Tiempo aproximado (s) para alcanzar la velocidad objetivo al arrancar o frenar")]
        [SerializeField, Min(0.01f)] private float _accelerationTime = 0.1f;
        [Tooltip("Tiempo aproximado (s) para girar hacia la dirección de movimiento")]
        [SerializeField, Min(0.01f)] private float _turnSmoothTime = 0.1f;

        [Header("Gravedad (m/s²)")]
        [SerializeField] private float _gravity = -20f;
        [Tooltip("Velocidad vertical (m/s) mientras pisa suelo, para que no rebote al bajar rampas")]
        [SerializeField] private float _groundedVerticalSpeed = -2f;

        public float WalkSpeed => _walkSpeed;
        public float RunSpeed => _runSpeed;
        public float AccelerationTime => _accelerationTime;
        public float TurnSmoothTime => _turnSmoothTime;
        public float Gravity => _gravity;
        public float GroundedVerticalSpeed => _groundedVerticalSpeed;
    }
}
