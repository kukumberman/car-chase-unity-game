using System;
using UnityEngine;

namespace CarChase.Gameplay
{
    public sealed class CarView : MonoBehaviour
    {
        public CarController Controller;

        [SerializeField]
        public float TurnSpeed;
        
        [SerializeField]
        public float MoveSpeed;

        [SerializeField]
        public Rigidbody2D Rigidbody;

        [SerializeField]
        public GameObject ParticleSystem;

        [SerializeField]
        private Transform _hitZone;

        private void OnDrawGizmos()
        {
            if (_hitZone == null)
            {
                return;
            }
            
            var position = _hitZone.position;
            var size = _hitZone.localScale;
            var angle = _hitZone.eulerAngles.z;

            var collider = Physics2D.OverlapBox(position, size, angle);

            Gizmos.color = collider != null ? Color.red : Color.white;
            Gizmos.matrix = Matrix4x4.TRS(position, Quaternion.AngleAxis(angle, Vector3.forward), size);
            Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
        }

        public bool CheckCollision(out CarController result)
        {
            result = null;

            var position = _hitZone.position;
            var size = _hitZone.localScale;
            var angle = _hitZone.eulerAngles.z;

            var collider = Physics2D.OverlapBox(position, size, angle);

            if (collider == null)
            {
                return false;
            }

            if (collider.attachedRigidbody == Rigidbody)
            {
                return false;
            }

            if (collider.attachedRigidbody.TryGetComponent<CarView>(out var carView))
            {
                result = carView.Controller;

                return true;
            }

            return false;
        }
    }
}
