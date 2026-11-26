using UnityEngine;

namespace Grimorio
{
    // Ojos de un autómata (GDD 6.1 y 8): cono, alcance según la luz y línea de vista.
    // No tiene Update: lo actualiza PerceptionManager a 10 Hz. No cambia el estado de la IA.
    public class VisionSensor : MonoBehaviour
    {
        private const float HEAD_OFFSET = 0.5f;            // la cabeza está ~0.5 m por encima del pecho
        private const float LINE_OF_SIGHT_MARGIN = 0.5f;   // el rayo llega un poco más allá del objetivo

        private static readonly Color GIZMO_IDLE = new Color(0.3f, 1f, 0.4f, 0.8f);
        private static readonly Color GIZMO_SEES = new Color(1f, 0.25f, 0.2f, 0.9f);
        private const int GIZMO_SEGMENTS = 24;

        [SerializeField] private EnemyStats _stats;
        [Tooltip("Capas que tapan la vista (y la del propio jugador)")]
        [SerializeField] private LayerMask _sightBlockers = 1;   // capa Default

        public bool CanSeePlayer { get; private set; }
        public float DistanceToPlayer { get; private set; }
        public float CurrentRange { get; private set; }
        public Vector3 LastSeenPosition { get; private set; }
        public EnemyStats Stats => _stats;

        public Vector3 EyePosition => transform.position + Vector3.up * _stats.EyeHeight;

        private void Awake()
        {
            if (_stats == null)
            {
                Debug.LogError($"{nameof(VisionSensor)}: falta asignar EnemyStats.", this);
                enabled = false;
            }
        }

        // Llamado por PerceptionManager. target es la visibilidad del jugador.
        public void Tick(PlayerVisibility target)
        {
            CurrentRange = _stats.RangeFor(target.Band);

            Vector3 chest = target.SamplePoint;
            Vector3 eye = EyePosition;
            Vector3 toChest = chest - eye;
            DistanceToPlayer = toChest.magnitude;

            bool inRange = DistanceToPlayer <= CurrentRange;
            Vector3 flat = new Vector3(toChest.x, 0f, toChest.z);
            bool inCone = flat.sqrMagnitude < 0.0001f ||
                          Vector3.Angle(transform.forward, flat) <= _stats.VisionAngle / 2f;

            CanSeePlayer = inRange && inCone &&
                           (HasLineOfSight(eye, chest, target.transform) ||
                            HasLineOfSight(eye, chest + Vector3.up * HEAD_OFFSET, target.transform));

            if (CanSeePlayer)
            {
                LastSeenPosition = target.transform.position;
            }
        }

        // Hay línea de vista si lo primero que toca el rayo es el propio jugador
        private bool HasLineOfSight(Vector3 eye, Vector3 point, Transform player)
        {
            Vector3 direction = point - eye;
            float distance = direction.magnitude;
            if (!Physics.Raycast(eye, direction / distance, out RaycastHit hit, distance + LINE_OF_SIGHT_MARGIN,
                    _sightBlockers, QueryTriggerInteraction.Ignore))
            {
                return true;   // nada en medio (el jugador puede no tener collider en esa capa)
            }
            return hit.transform == player || hit.transform.IsChildOf(player);
        }

        // Cono en la vista de escena: verde si no te ve, rojo si te ve
        private void OnDrawGizmos()
        {
            if (_stats == null)
            {
                return;
            }

            float range = Application.isPlaying ? CurrentRange : _stats.RangeFor(LightBand.Lit);
            Gizmos.color = CanSeePlayer ? GIZMO_SEES : GIZMO_IDLE;
            Vector3 origin = transform.position + Vector3.up * 0.1f;
            float half = _stats.VisionAngle / 2f;

            Vector3 previous = origin + Quaternion.Euler(0f, -half, 0f) * transform.forward * range;
            Gizmos.DrawLine(origin, previous);
            for (int i = 1; i <= GIZMO_SEGMENTS; i++)
            {
                float angle = -half + _stats.VisionAngle * i / GIZMO_SEGMENTS;
                Vector3 next = origin + Quaternion.Euler(0f, angle, 0f) * transform.forward * range;
                Gizmos.DrawLine(previous, next);
                previous = next;
            }
            Gizmos.DrawLine(origin, previous);
        }
    }
}
