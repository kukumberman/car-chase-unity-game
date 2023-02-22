using System;
using UnityEngine;

namespace CarChase.Gameplay
{
    public sealed class CarView : MonoBehaviour
    {
        public CarController Controller;

        [SerializeField]
        public CarProperties Props;

        [SerializeField]
        public Rigidbody2D Rigidbody;

        [SerializeField]
        public GameObject ParticleSystem;

        [SerializeField]
        private Transform _hitZone;

        [SerializeField]
        private GameObject[] _cars;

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

        public void ShowSkin(string id)
        {
            var index = Array.FindIndex(_cars, car => car.gameObject.name == id);

            if (index == -1)
            {
                index = 0;

                Debug.LogWarning($"Skin with id [{id}] not found, used first element instead");
            }

            for (int i = 0; i < _cars.Length; i++)
            {
                _cars[i].SetActive(i == index);
            }
        }
    }
}
