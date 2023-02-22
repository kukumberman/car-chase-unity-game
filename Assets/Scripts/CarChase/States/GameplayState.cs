using System.Collections.Generic;
using Game.Core;
using Game.States;
using Game.Managers;
using Injection;
using CarChase.Level;
using CarChase.UI;
using CarChase.Gameplay;
using CarChase.Manager;
using UnityEngine;

namespace CarChase.States
{
    public sealed class GameplayState : GameState
    {
        public const int kPlayerMaxHealth = 2;
        public const int kEnemyMaxHealth = 2;

        [Inject] private LevelView _levelView;
        [Inject] private HudManager _hudManager;
        [Inject] private PauseManager _pauseManager;
        [Inject] private Timer _timer;
        [Inject] private Context _context;
        [Inject] private AudioManager _audioManager;

        private EnemyCarSpawner _enemySpawner;
        private PlayerCarController _playerCar;
        private CameraController _cameraController;

        private List<EnemyCarController> _enemyCars = new();

        public override void Initialize()
        {
            _audioManager.EnterGameplay();

            _levelView.CarsContainer.SetActive(false);

            _timer.FIXED_TICK += Timer_FIXED_TICK;
            _timer.ONE_SECOND_TICK += Timer_ONE_SECOND_TICK;

            var playerView = GameObject.Instantiate(_levelView.PlayerCarPrefab, _levelView.StartPoint.position, _levelView.StartPoint.rotation);
            _playerCar = new PlayerCarController(playerView);
            _playerCar.CurrentHealth = _playerCar.MaxHealth = kPlayerMaxHealth;
            _playerCar.OnDeath += PlayerCar_OnDeath;

            _cameraController = _levelView.CameraController;
            _cameraController.SetPosition(Vector3.zero);

            _enemySpawner = new EnemyCarSpawner();

            _context.Install(_enemySpawner);
            _context.Install(_playerCar);
            _context.ApplyInstall();

            _hudManager.ShowAdditional<GameplayHudMediator>();

            SpawnTempEnemy();
        }

        public override void Dispose()
        {
            _playerCar.OnDeath -= PlayerCar_OnDeath;
            _playerCar.Dispose();

            _hudManager.HideAdditional<GameplayHudMediator>();

            _timer.FIXED_TICK -= Timer_FIXED_TICK;
            _timer.ONE_SECOND_TICK -= Timer_ONE_SECOND_TICK;

            _cameraController.SetPosition(Vector3.zero);

            DisposeEnemyCars();
        }

        private void Timer_FIXED_TICK()
        {
            if (!_pauseManager.IsPaused)
            {
                HandleUpdate();
            }
        }

        private void Timer_ONE_SECOND_TICK()
        {
            if (_pauseManager.IsPaused)
            {
                return;
            }

            if (_enemyCars.Count <= 1)
            {
                var enemyCar = _enemySpawner.SpawnOutsideScreen();
                ApplyEnemyDefaults(enemyCar);
            }

            if (!_playerCar.IsDead())
            {
                _playerCar.Score += 1;
                //test
                _playerCar.Coins += 10;
            }
        }

        private void EnemyCar_OnDeath(CarController car)
        {
            var enemyCar = car as EnemyCarController;
            _enemyCars.Remove(enemyCar);

            car.OnDeath -= EnemyCar_OnDeath;
            car.Dispose();
        }

        private void PlayerCar_OnDeath(CarController car)
        {
            for (int i = 0; i < _enemyCars.Count; i++)
            {
                _enemyCars[i].SetTarget(null);
            }

            _hudManager.ShowAdditional<GameplayFailureHudMediator>();
        }

        private void HandleUpdate()
        {
            if (!_playerCar.IsDead())
            {
                _playerCar.DoUpdate();
            }
            
            _cameraController.FollowTarget(_playerCar.View);

            for (int i = 0; i < _enemyCars.Count; i++)
            {
                var enemy = _enemyCars[i];
                enemy.DoUpdate();
                
                if (enemy.View.CheckCollision(out var car))
                {
                    car.TakeDamage(enemy);
                }
            }
        }

        private void DisposeEnemyCars()
        {
            for (int i = _enemyCars.Count - 1; i >= 0; i--)
            {
                var enemyCar = _enemyCars[i];
                enemyCar.OnDeath -= EnemyCar_OnDeath;
                _enemyCars.RemoveAt(i);
                enemyCar.Dispose();
            }

            _enemyCars.Clear();
        }

        private void SpawnTempEnemy()
        {
            var enemyPosition = _playerCar.View.transform.position - _playerCar.View.transform.up * 5;
            var enemyCar = _enemySpawner.SpawnEnemyAt(enemyPosition);
            ApplyEnemyDefaults(enemyCar);
        }

        private void ApplyEnemyDefaults(EnemyCarController enemyCar)
        {
            enemyCar.CurrentHealth = enemyCar.MaxHealth = kEnemyMaxHealth;
            enemyCar.OnDeath += EnemyCar_OnDeath;
            enemyCar.SetTarget(_playerCar.View);
            
            _enemyCars.Add(enemyCar);
        }
    }
}
