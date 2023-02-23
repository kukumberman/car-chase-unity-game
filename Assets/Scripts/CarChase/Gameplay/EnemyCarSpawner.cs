using Game.UI;
using Injection;
using CarChase.Level;
using UnityEngine;

namespace CarChase.Gameplay
{
    public sealed class EnemyCarSpawner
    {
        [Inject] private LevelView _levelView;
        [Inject] private GameView _gameView;
        [Inject] private PlayerCarController _player;

        public EnemyCarController SpawnOutsideScreen()
        {
            return SpawnEnemyAt(RandomizedPosition());
        }

        public EnemyCarController SpawnEnemyAt(Vector3 position)
        {
            var prefab = _levelView.EnemyCarPrefab;
            var enemyView = Object.Instantiate(prefab, position, Quaternion.identity);
            var enemyCar = new EnemyCarController(enemyView);

            return enemyCar;
        }

        private Vector3 RandomizedPosition()
        {
            var radius = CalculateSpawnRadius();

            int segmentCount = 8;
            int sideIndex = Random.Range(0, segmentCount) + 1;
            float angle = 360f / segmentCount * sideIndex;

            Vector3 pos = Vector3.zero;
            pos.x = Mathf.Sin(angle * Mathf.Deg2Rad) * radius;
            pos.y = Mathf.Cos(angle * Mathf.Deg2Rad) * radius;

            pos += _player.View.transform.position;

            return pos;
        }

        public float CalculateCameraRadius()
        {
            var camera = _gameView.Camera;

            Vector2 cameraSize = Vector2.zero;
            cameraSize.y = camera.orthographicSize * 2;
            cameraSize.x = camera.aspect * cameraSize.y;

            float radius = Mathf.Max(cameraSize.x * 0.5f, cameraSize.y * 0.5f);
            return radius;
        }

        public float CalculateSpawnRadius()
        {
            var radius = CalculateCameraRadius();
            return radius + radius * 0.5f;
        }
    }
}
