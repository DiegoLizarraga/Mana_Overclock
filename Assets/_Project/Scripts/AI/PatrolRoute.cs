using UnityEngine;

namespace Grimorio
{
    // Ruta de patrulla: sus hijos son los puntos, en orden, y la ruta es cerrada (del último vuelve al primero).
    // Solo guarda posiciones; las pausas y velocidades están en EnemyStats.
    public class PatrolRoute : MonoBehaviour
    {
        private static readonly Color GIZMO_COLOR = new Color(1f, 0.6f, 0.1f);
        private const float GIZMO_POINT_RADIUS = 0.3f;

        public int Count => transform.childCount;

        public Vector3 GetPoint(int index)
        {
            return transform.GetChild(index % transform.childCount).position;
        }

        // Índice del punto más cercano: al volver de una persecución se retoma desde ahí (GDD 6.1)
        public int ClosestIndex(Vector3 position)
        {
            int best = 0;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < transform.childCount; i++)
            {
                float distance = (transform.GetChild(i).position - position).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = i;
                }
            }
            return best;
        }

        private void OnDrawGizmos()
        {
            if (transform.childCount == 0)
            {
                return;
            }

            Gizmos.color = GIZMO_COLOR;
            for (int i = 0; i < transform.childCount; i++)
            {
                Vector3 point = transform.GetChild(i).position;
                Gizmos.DrawWireSphere(point, GIZMO_POINT_RADIUS);
                Gizmos.DrawLine(point, GetPoint(i + 1));
            }
        }
    }
}
