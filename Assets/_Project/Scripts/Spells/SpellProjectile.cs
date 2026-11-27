using System;
using UnityEngine;

namespace Grimorio
{
    // Mueve un proyectil en línea recta hasta su objetivo y avisa al llegar (AGENT-BRIEF 5).
    // El objetivo ya es lo primero que toca la mira, así que no necesita física propia.
    public class SpellProjectile : MonoBehaviour
    {
        private Vector3 _target;
        private float _speed;
        private Action<Vector3> _onArrive;

        public void Launch(Vector3 target, float speed, Action<Vector3> onArrive)
        {
            _target = target;
            _speed = speed;
            _onArrive = onArrive;
            Vector3 direction = target - transform.position;
            if (direction.sqrMagnitude > 0.0001f)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }

        private void Update()
        {
            transform.position = Vector3.MoveTowards(transform.position, _target, _speed * Time.deltaTime);
            if ((transform.position - _target).sqrMagnitude > 0.0001f)
            {
                return;
            }

            _onArrive?.Invoke(_target);
            Destroy(gameObject);
        }
    }
}
