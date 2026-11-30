using UnityEngine;
using UnityEngine.AI;

namespace Grimorio
{
    // Máquina de estados de un autómata (GDD 6.1): Patrulla → Sospecha → Alerta → Búsqueda → Patrulla.
    // Decide qué hacer leyendo el medidor de detección y la visión; el NavMeshAgent lo mueve.
    // No percibe por su cuenta: eso lo hacen VisionSensor y DetectionMeter a 10 Hz.
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyBrain : MonoBehaviour
    {
        public enum State
        {
            Patrol,
            Suspicious,
            Alert,
            Search,
        }

        // Solo se vuelve a pedir ruta si el objetivo se ha movido más que esto (m)
        private const float REPATH_DISTANCE = 0.5f;
        private const float SEARCH_SAMPLE_DISTANCE = 2f;
        private const int SEARCH_SAMPLE_TRIES = 6;

        [SerializeField] private EnemyStats _stats;
        [SerializeField] private PatrolRoute _route;
        [SerializeField] private VisionSensor _vision;
        [SerializeField] private DetectionMeter _meter;
        [Tooltip("Opcional: si se asigna, reacciona a los ruidos que oye")]
        [SerializeField] private HearingSensor _hearing;
        [Tooltip("Opcional: el hechizo que ejecuta en Alerta (Androide de seguridad: Arco)")]
        [SerializeField] private EnemyArcStrike _arc;

        private NavMeshAgent _agent;
        // Último sitio donde te vio o te oyó: a donde va al sospechar y alrededor de donde busca
        private Vector3 _interestPoint;
        private int _routeIndex;
        private float _waitUntil;
        private bool _isWaiting;
        private Vector3 _destination;
        private float _lostSightAt;
        private float _searchEndsAt;
        private Vector3 _searchCenter;
        private bool _finalStrikeDone;
        private bool _wasStriking;
        private float _stunnedUntil = -1f;

        public State CurrentState { get; private set; } = State.Patrol;
        public bool IsPausing => _isWaiting;
        public int RouteIndex => _routeIndex;
        public EnemyArcStrike Arc => _arc;
        // Aturdido (GDD 6.4): no se mueve ni ataca, pero sigue viendo y oyendo
        public bool IsStunned => Time.time < _stunnedUntil;
        public float StunRemaining => Mathf.Max(0f, _stunnedUntil - Time.time);

        // Lo llama el Arco del jugador. Un segundo aturdimiento no acorta el que ya lleva.
        public void Stun(float seconds)
        {
            _stunnedUntil = Mathf.Max(_stunnedUntil, Time.time + seconds);
            _agent.isStopped = true;
            _agent.velocity = Vector3.zero;
            _isWaiting = false;
            if (_arc != null)
            {
                // Aturdido no ejecuta Arco: se corta la descarga y no se puede estudiar
                _arc.SetEnergized(false);
            }
        }

        private void UpdateStun()
        {
            _agent.isStopped = true;
            _agent.velocity = Vector3.zero;
            if (_arc != null && _arc.IsEnergized)
            {
                _arc.SetEnergized(false);
            }
        }

        // Al despertar sigue en el estado en el que esté (Alerta, Sospecha...) desde donde se quedó
        private void RecoverFromStun()
        {
            _stunnedUntil = -1f;
            _wasStriking = false;
            Enter(CurrentState);
        }

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();

            if (_stats == null || _route == null || _route.Count == 0 || _vision == null || _meter == null)
            {
                Debug.LogError($"{nameof(EnemyBrain)}: faltan EnemyStats, PatrolRoute con puntos, VisionSensor o DetectionMeter.", this);
                enabled = false;
                return;
            }

            _agent.angularSpeed = _stats.AngularSpeed;
            _agent.acceleration = _stats.Acceleration;
            _agent.autoBraking = true;
        }

        private void OnEnable()
        {
            if (_hearing != null)
            {
                _hearing.OnHeard += HandleHeard;
            }
        }

        private void OnDisable()
        {
            if (_hearing != null)
            {
                _hearing.OnHeard -= HandleHeard;
            }
            GameEvents.ReportAlert(this, false);
        }

        private void Start()
        {
            Enter(State.Patrol);
        }

        // Oír algo lo pone como mínimo en Sospecha y lo manda al punto exacto del ruido (GDD 6.3)
        private void HandleHeard(NoiseEvent noise)
        {
            if (_vision.CanSeePlayer)
            {
                // Si ya te ve, el ruido no le cambia el objetivo (sigue mirándote a ti),
                // pero sí lo pone como mínimo en Sospecha: un hechizo en su cara no pasa desapercibido
                _meter.Raise(_stats.SuspicionThreshold);
                if (CurrentState == State.Patrol || CurrentState == State.Search)
                {
                    Enter(State.Suspicious);
                }
                return;
            }

            _interestPoint = noise.Position;

            switch (CurrentState)
            {
                case State.Patrol:
                    _meter.Raise(_stats.SuspicionThreshold);
                    Enter(State.Suspicious);
                    break;

                case State.Suspicious:
                    _meter.Raise(_stats.SuspicionThreshold);
                    _isWaiting = false;
                    MoveTo(_interestPoint, true);
                    break;

                case State.Search:
                    _meter.Raise(_stats.SuspicionThreshold);
                    Enter(State.Suspicious);
                    break;

                case State.Alert:
                    // Te persigue sin verte: el ruido le dice dónde estás ahora
                    _lostSightAt = Time.time;
                    _agent.stoppingDistance = 0f;
                    MoveTo(_interestPoint, true);
                    break;
            }
        }

        private void Update()
        {
            if (_vision.CanSeePlayer)
            {
                _interestPoint = _vision.LastSeenPosition;
            }

            if (_stunnedUntil >= 0f)
            {
                if (IsStunned)
                {
                    UpdateStun();
                    return;
                }
                RecoverFromStun();
            }

            float detection = _meter.Value;

            switch (CurrentState)
            {
                case State.Patrol:
                    if (detection >= _stats.SuspicionThreshold) { Enter(State.Suspicious); return; }
                    UpdatePatrol();
                    break;

                case State.Suspicious:
                    if (detection >= _stats.AlertThreshold) { Enter(State.Alert); return; }
                    UpdateSuspicious(detection);
                    break;

                case State.Alert:
                    UpdateAlert();
                    break;

                case State.Search:
                    if (detection >= _stats.AlertThreshold) { Enter(State.Alert); return; }
                    UpdateSearch();
                    break;
            }
        }

        private void Enter(State state)
        {
            CurrentState = state;
            GameEvents.ReportAlert(this, state == State.Alert);
            if (_arc != null)
            {
                // La porra solo está cargada mientras te persigue (GDD 8)
                _arc.SetEnergized(state == State.Alert);
            }
            _wasStriking = false;
            _isWaiting = false;
            _agent.isStopped = false;
            _agent.stoppingDistance = 0f;

            switch (state)
            {
                case State.Patrol:
                    // Retoma la ruta desde el punto más cercano, no desde cero (GDD 6.1)
                    _agent.speed = _stats.PatrolSpeed;
                    _routeIndex = _route.ClosestIndex(transform.position);
                    MoveTo(_route.GetPoint(_routeIndex), true);
                    break;

                case State.Suspicious:
                    _agent.speed = _stats.PatrolSpeed;
                    MoveTo(_interestPoint, true);
                    break;

                case State.Alert:
                    _agent.speed = _stats.ChaseSpeed;
                    _agent.stoppingDistance = _stats.CatchDistance;
                    _lostSightAt = -1f;
                    _finalStrikeDone = false;
                    MoveTo(_interestPoint, true);
                    break;

                case State.Search:
                    _agent.speed = _stats.SearchSpeed;
                    _searchEndsAt = Time.time + _stats.SearchDuration;
                    _searchCenter = _interestPoint;
                    MoveTo(PickSearchPoint(), true);
                    break;
            }
        }

        private void UpdatePatrol()
        {
            if (_isWaiting)
            {
                if (Time.time >= _waitUntil)
                {
                    _isWaiting = false;
                    _routeIndex = (_routeIndex + 1) % _route.Count;
                    MoveTo(_route.GetPoint(_routeIndex), true);
                }
                return;
            }

            if (HasArrived())
            {
                // Llega al punto y se para un rato al azar dentro del rango
                Wait(Random.Range(_stats.MinPause, _stats.MaxPause));
            }
        }

        // Va al último punto donde te vio y allí mira alrededor
        private void UpdateSuspicious(float detection)
        {
            if (_vision.CanSeePlayer)
            {
                _isWaiting = false;
                ApproachVisiblePlayer();
                return;
            }

            _agent.isStopped = false;
            if (_isWaiting)
            {
                transform.Rotate(0f, _stats.ScanTurnSpeed * Time.deltaTime, 0f);
                if (Time.time >= _waitUntil)
                {
                    if (detection < _stats.SuspicionThreshold)
                    {
                        Enter(State.Patrol);
                    }
                    else
                    {
                        Wait(_stats.SuspiciousLookTime);
                    }
                }
                return;
            }

            if (HasArrived())
            {
                Wait(_stats.SuspiciousLookTime);
            }
        }

        // Te persigue mientras te ve; si te pierde, va a tu último punto y luego busca
        private void UpdateAlert()
        {
            // Mientras avisa y descarga Arco se queda quieto mirando al objetivo
            if (_arc != null && _arc.IsStriking)
            {
                _wasStriking = true;
                _agent.isStopped = true;
                _agent.velocity = Vector3.zero;
                FaceTowards(_interestPoint);
                return;
            }
            if (_wasStriking)
            {
                _wasStriking = false;
                _agent.isStopped = false;
                if (_finalStrikeDone)
                {
                    // Ya descargó en tu último punto conocido: ahora te busca
                    Enter(State.Search);
                    return;
                }
            }

            if (_vision.CanSeePlayer)
            {
                _lostSightAt = -1f;
                ApproachVisiblePlayer();
                if (_arc != null)
                {
                    _arc.TryStrike(_interestPoint);
                }
                return;
            }

            if (_lostSightAt < 0f)
            {
                _lostSightAt = Time.time;
                _finalStrikeDone = false;
                _agent.isStopped = false;
                _agent.stoppingDistance = 0f;
                MoveTo(_interestPoint, true);
            }

            if (HasArrived())
            {
                // Al llegar a donde te perdió descarga una vez allí antes de buscarte (GDD 7.1)
                if (!_finalStrikeDone && _arc != null && _arc.TryStrike(_interestPoint, true))
                {
                    _finalStrikeDone = true;
                    return;
                }
                Enter(State.Search);
                return;
            }

            if (Time.time - _lostSightAt >= _stats.AlertLoseTime)
            {
                Enter(State.Search);
            }
        }

        private void FaceTowards(Vector3 point)
        {
            Vector3 direction = point - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0001f)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation,
                    Quaternion.LookRotation(direction), _stats.AngularSpeed * Time.deltaTime);
            }
        }

        // Va hacia el jugador que está viendo y se para a la distancia de captura, mirándolo.
        // A 4.5 m/s el agente necesita ~1.3 m para frenar y se pasaba hasta ~0.7 m, así que
        // al llegar a esa distancia se detiene en seco.
        private void ApproachVisiblePlayer()
        {
            _agent.stoppingDistance = _stats.CatchDistance;
            Vector3 toPlayer = _interestPoint - transform.position;
            toPlayer.y = 0f;

            if (toPlayer.magnitude <= _stats.CatchDistance)
            {
                if (!_agent.isStopped)
                {
                    _agent.isStopped = true;
                    _agent.velocity = Vector3.zero;
                }
                if (toPlayer.sqrMagnitude > 0.0001f)
                {
                    transform.rotation = Quaternion.RotateTowards(transform.rotation,
                        Quaternion.LookRotation(toPlayer), _stats.AngularSpeed * Time.deltaTime);
                }
                return;
            }

            _agent.isStopped = false;
            MoveTo(_interestPoint, false);
        }

        // Recorre puntos al azar alrededor de donde te perdió hasta que se acaba el tiempo
        private void UpdateSearch()
        {
            if (Time.time >= _searchEndsAt)
            {
                Enter(State.Patrol);
                return;
            }

            if (_vision.CanSeePlayer)
            {
                _searchCenter = _interestPoint;
            }

            if (_isWaiting)
            {
                if (Time.time >= _waitUntil)
                {
                    _isWaiting = false;
                    MoveTo(PickSearchPoint(), true);
                }
                return;
            }

            if (HasArrived())
            {
                Wait(_stats.SearchPause);
            }
        }

        private Vector3 PickSearchPoint()
        {
            for (int i = 0; i < SEARCH_SAMPLE_TRIES; i++)
            {
                Vector2 offset = Random.insideUnitCircle * _stats.SearchRadius;
                Vector3 candidate = _searchCenter + new Vector3(offset.x, 0f, offset.y);
                if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, SEARCH_SAMPLE_DISTANCE, NavMesh.AllAreas))
                {
                    return hit.position;
                }
            }
            return _searchCenter;
        }

        private void Wait(float seconds)
        {
            _isWaiting = true;
            _waitUntil = Time.time + seconds;
        }

        // Pide ruta solo si el destino cambia de verdad (force para cambios de estado)
        private void MoveTo(Vector3 destination, bool force)
        {
            if (!force && (destination - _destination).sqrMagnitude < REPATH_DISTANCE * REPATH_DISTANCE)
            {
                return;
            }
            _destination = destination;
            _agent.SetDestination(destination);
        }

        private bool HasArrived()
        {
            return !_agent.pathPending &&
                   _agent.remainingDistance <= Mathf.Max(_stats.ArrivalDistance, _agent.stoppingDistance + 0.05f);
        }
    }
}
