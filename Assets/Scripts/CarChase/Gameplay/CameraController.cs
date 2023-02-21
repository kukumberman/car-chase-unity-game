using UnityEngine;

namespace CarChase.Gameplay
{
    public sealed class CameraController : MonoBehaviour
    {
        [SerializeField] private bool _useSmoothing;
        [SerializeField] private float _lerpFactor;
        [SerializeField] private float _upOffset;

        private float _z;

        private void Awake()
        {
            _z = transform.position.z;
        }

        public void SetPosition(Vector3 position)
        {
            position.z = _z;
            transform.position = position;
        }
        
        public void FollowTarget(CarView carView)
        {
            var target = carView.transform.position;
           
            target += carView.transform.up * _upOffset;

            if (_useSmoothing)
            {
                target = Vector3.Lerp(transform.position, target, _lerpFactor);
            }

            target.z = _z;

            transform.position = target;
        }
    }
}
