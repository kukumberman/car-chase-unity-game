using System.Collections.Generic;
using Game.UI;
using Injection;
using CarChase.Gameplay;
using UnityEngine;

namespace CarChase.Level
{
    public sealed class PickableItemSpawner
    {
        private readonly PickupItemView _prefab;
        private readonly Context _context;
        private readonly Camera _camera;
        private readonly PlayerCarController _playerController;

        private List<PickableItemController> _spawnedItems = new();

        public PickableItemSpawner(PickupItemView prefab, Context context)
        {
            _prefab = prefab;
            _context = context;
            _camera = _context.Get<GameView>().Camera;
            _playerController = _context.Get<PlayerCarController>();

            _playerController.View.OnCollisionWithPickupItem += View_OnCollisionWithPickupItem;
        }

        public void Dispose()
        {
            _playerController.View.OnCollisionWithPickupItem -= View_OnCollisionWithPickupItem;

            for (int i = _spawnedItems.Count - 1; i >= 0; i--)
            {
                var item = _spawnedItems[i];
                item.Dispose();
            }

            _spawnedItems.Clear();
        }

        public void DoUpdate()
        {
            for (int i = _spawnedItems.Count - 1; i >= 0; i--)
            {
                var item = _spawnedItems[i];
                
                if (IsItemOutsideCamera(item))
                {
                    item.ElapsedTimeOutsideScreen += Time.deltaTime;
                }
                else
                {
                    item.ElapsedTimeOutsideScreen = 0;
                }
                
                if (item.ElapsedTimeOutsideScreen > 1)
                {
                    item.Dispose();
                    _spawnedItems.RemoveAt(i);
                }
            }
        }

        public void Spawn()
        {
            var position = CalculateRandomPosition();
            var view = GameObject.Instantiate(_prefab, position, Quaternion.identity);
            var item = new PickableItemController(view);
            _spawnedItems.Add(item);
        }

        private Vector3 RandomizedPositionOutsideScreen()
        {
            Vector2 cameraSize = Vector2.zero;
            cameraSize.y = _camera.orthographicSize * 2;
            cameraSize.x = _camera.aspect * cameraSize.y;

            float radius = Mathf.Max(cameraSize.x * 0.5f, cameraSize.y * 0.5f);
            radius += 5;

            int segmentCount = 8;
            int sideIndex = Random.Range(0, segmentCount) + 1;
            float angle = 360f / segmentCount * sideIndex;

            Vector3 pos = Vector3.zero;
            pos.x = Mathf.Sin(angle * Mathf.Deg2Rad) * radius;
            pos.y = Mathf.Cos(angle * Mathf.Deg2Rad) * radius;

            pos += _playerController.View.transform.position;

            return pos;
        }

        private Vector3 CalculateRandomPosition()
        {
            Vector2 cameraSize = Vector2.zero;
            cameraSize.y = _camera.orthographicSize * 2;
            cameraSize.x = _camera.aspect * cameraSize.y;

            float radius = Mathf.Max(cameraSize.x * 0.5f, cameraSize.y * 0.5f);
            radius += 1;

            var position = _playerController.View.transform.position + _playerController.View.transform.up * radius;
            return position;
        }

        private bool IsItemOutsideCamera(PickableItemController item)
        {
            var worldPosition = item.View.transform.position;

            var screenPosition = _camera.WorldToScreenPoint(worldPosition);

            var min = Vector2.zero;
            var max = new Vector2(Screen.width, Screen.height);

            if (screenPosition.x < min.x || screenPosition.x > max.x || screenPosition.y < min.y || screenPosition.y > max.y)
            {
                return true;
            }

            return false;
        }

        private void View_OnCollisionWithPickupItem(PickupItemView item)
        {
            for (int i = _spawnedItems.Count - 1; i >= 0; i--)
            {
                if (item == _spawnedItems[i].View)
                {
                    _spawnedItems.RemoveAt(i);
                }
            }
        }
    }
}
