using UnityEngine;
using UnityEngine.AI;

namespace Grimorio
{
    // Máquina de estados de un autómata (GDD 6.1). Decide qué hacer; el NavMeshAgent lo mueve.
    // M2, iteración 1: solo el estado Patrulla. Sospecha, Alerta y Búsqueda llegan en la iteración 4.
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyBrain : MonoBehaviour
    {
        public enum State
        {
            Patrol,
        }

        [SerializeField] private EnemyStats _stats;
        [SerializeField] private PatrolRoute _route;

        private NavMeshAgent _agent;
        private int _routeIndex;
        private float _pauseUntil;
        private bool _isPausing;

        public State CurrentState { get; private set; } = State.Patrol;
        public bool IsPausing => _isPausing;
        public int RouteIndex => _routeIndex;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();

            if (_stats == null || _route == null || _route.Count == 0)
            {
                Debug.LogError($"{nameof(EnemyBrain)}: falta asignar EnemyStats o una PatrolRoute con puntos.", this);
                enabled = false;
                return;
            }

            ApplyStats();
        }

        private void Start()
        {
            _routeIndex = _route.ClosestIndex(transform.position);
            GoToCurrentPoint();
        }

        private void Update()
        {
            switch (CurrentState)
            {
                case State.Patrol:
                    UpdatePatrol();
                    break;
            }
        }

        private void UpdatePatrol()
        {
            if (_isPausing)
            {
                if (Time.time >= _pauseUntil)
                {
                    _isPausing = false;
                    _routeIndex = (_routeIndex + 1) % _route.Count;
                    GoToCurrentPoint();
                }
                return;
            }

            if (!_agent.pathPending && _agent.remainingDistance <= _stats.ArrivalDistance)
            {
                // Llega al punto y se para un rato al azar dentro del rango
                _isPausing = true;
                _pauseUntil = Time.time + Random.Range(_stats.MinPause, _stats.MaxPause);
            }
        }

        private void GoToCurrentPoint()
        {
            _agent.speed = _stats.PatrolSpeed;
            _agent.SetDestination(_route.GetPoint(_routeIndex));
        }

        private void ApplyStats()
        {
            _agent.speed = _stats.PatrolSpeed;
            _agent.angularSpeed = _stats.AngularSpeed;
            _agent.acceleration = _stats.Acceleration;
            _agent.stoppingDistance = 0f;   // la llegada la decide ArrivalDistance
            _agent.autoBraking = true;
        }
    }
}
