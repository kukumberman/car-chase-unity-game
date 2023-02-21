using UnityEngine;

namespace CarChase.Level
{
    public sealed class LevelBackground : MonoBehaviour
    {
        [SerializeField] private Vector2 _cellSize;
        [SerializeField] private Transform _followTarget;

        private Vector3 _position;

        private void LateUpdate()
        {
            _position.x = Mathf.Round(_followTarget.position.x / _cellSize.x) * _cellSize.x;
            _position.y = Mathf.Round(_followTarget.position.y / _cellSize.y) * _cellSize.y;

            transform.position = _position;
        }
    }
}
