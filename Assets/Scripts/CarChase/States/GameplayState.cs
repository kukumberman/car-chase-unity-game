using System.Collections.Generic;
using Game.Core;
using Game.States;
using Game.Managers;
using Game.Utilities;
using Injection;
using CarChase.Level;
using CarChase.UI;
using CarChase.Gameplay;
using CarChase.Manager;
using CarChase.Enums;
using UnityEngine;
using CarChase.Config;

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
        [Inject] private CarManager _carManager;
        [Inject] private CarChaseGameConfig _config;

        private TimerDelayer _timerDelayer;
        private EnemyCarSpawner _enemySpawner;
        private PlayerCarController _playerCar;
        private CameraController _cameraController;
        private PickableItemSpawner _coinSpawner;

        private List<EnemyCarController> _enemyCars = new();

        public override void Initialize()
        {
            _timerDelayer = new TimerDelayer();

            _levelView.AudioPoliceSiren.Play();

            _audioManager.EnterGameplay();

            _levelView.CarsContainer.SetActive(false);

            _timer.TICK += Timer_TICK;
            _timer.FIXED_TICK += Timer_FIXED_TICK;
            _timer.ONE_SECOND_TICK += Timer_ONE_SECOND_TICK;

            var playerView = GameObject.Instantiate(_levelView.PlayerCarPrefab, _levelView.StartPoint.position, _levelView.StartPoint.rotation);
            playerView.ShowSkin(_carManager.GetSelectedCarId());
            _playerCar = new PlayerCarController(playerView);
            _playerCar.CurrentHealth = _playerCar.MaxHealth = kPlayerMaxHealth;
            _playerCar.OnDeath += PlayerCar_OnDeath;
            _playerCar.OnDamageTaken += PlayerCar_OnDamageTaken;
            _playerCar.View.OnCollisionWithPickupItem += PlayerView_OnCollisionWithPickupItem;

            _cameraController = _levelView.CameraController;
            _cameraController.SetPosition(Vector3.zero);

            _enemySpawner = new EnemyCarSpawner();

            _context.Install(_enemySpawner);
            _context.Install(_playerCar);
            _context.ApplyInstall();

            _hudManager.ShowAdditional<GameplayHudMediator>();

            SpawnTempEnemy();

            _coinSpawner = new PickableItemSpawner(_levelView.PickableCoin, _context);

            _timer.DRAW_GIZMOS += Timer_DRAW_GIZMOS;
        }

        public override void Dispose()
        {
            _timer.DRAW_GIZMOS -= Timer_DRAW_GIZMOS;

            _coinSpawner.Dispose();

            _levelView.AudioPoliceSiren.Stop();

            _playerCar.View.OnCollisionWithPickupItem += PlayerView_OnCollisionWithPickupItem;
            _playerCar.OnDamageTaken -= PlayerCar_OnDamageTaken;
            _playerCar.OnDeath -= PlayerCar_OnDeath;
            _playerCar.Dispose();

            _hudManager.HideAdditional<GameplayHudMediator>();

            _timer.TICK -= Timer_TICK;
            _timer.FIXED_TICK -= Timer_FIXED_TICK;
            _timer.ONE_SECOND_TICK -= Timer_ONE_SECOND_TICK;

            _cameraController.SetPosition(Vector3.zero);

            DisposeEnemyCars();
        }

        private void Timer_DRAW_GIZMOS()
        {
            var position = _playerCar.View.transform.position;
            var cameraRadius = _enemySpawner.CalculateCameraRadius();
            var spawnRadius = _enemySpawner.CalculateSpawnRadius();
            
            Gizmos.DrawWireSphere(position, cameraRadius);
            Gizmos.DrawWireSphere(position, spawnRadius);
        }

        private void Timer_TICK()
        {
            if (_pauseManager.IsPaused)
            {
                return;
            }

            _timerDelayer.Tick();

            _coinSpawner.DoUpdate();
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

            if (!_playerCar.IsDead() && _enemyCars.Count <= 1)
            {
                var enemyCar = _enemySpawner.SpawnOutsideScreen();
                ApplyEnemyDefaults(enemyCar);
            }

            if (!_playerCar.IsDead())
            {
                _playerCar.Score += 1;

                _coinSpawner.Spawn();
            }
        }

        private void EnemyCar_OnDeath(CarController car)
        {
            SpawnExplosionAt(car.View.transform.position);

            _audioManager.PlayOneShot(AudioSoundType.CarPoliceExplode);

            MakeLightShake();

            var enemyCar = car as EnemyCarController;
            _enemyCars.Remove(enemyCar);

            car.OnDeath -= EnemyCar_OnDeath;
            car.OnDamageTaken -= EnemyCar_OnDamageTaken;
            car.Dispose();
        }

        private void EnemyCar_OnDamageTaken()
        {
            _audioManager.PlayOneShot(AudioSoundType.CarHit);
        }

        private void PlayerCar_OnDeath(CarController car)
        {
            SpawnExplosionAt(car.View.transform.position);

            _audioManager.PlayOneShot(AudioSoundType.CarExplode);

            MakeStrongShake();

            for (int i = 0; i < _enemyCars.Count; i++)
            {
                _enemyCars[i].SetTarget(null);
            }

            ShowFailureHudDelayed();
        }

        private void PlayerCar_OnDamageTaken()
        {
            _audioManager.PlayOneShot(AudioSoundType.CarHit);

            MakeLightShake();
        }

        private void PlayerView_OnCollisionWithPickupItem(PickupItemView item)
        {
            switch (item.ItemType)
            {
                case PickupItemType.Coin:
                    GameObject.Destroy(item.gameObject);
                    _audioManager.PlayOneShot(AudioSoundType.PickupCoin);
                    _playerCar.Coins += _config.PickupCoinsAmount;
                    break;
                case PickupItemType.EasterEgg:
                    GameObject.Destroy(item.gameObject);
                    _audioManager.PlayOneShot(AudioSoundType.PickupEasterEgg);
                    _playerCar.Coins += _config.PickupEasterEggBonus;
                    break;
                default:
                    break;
            }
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
                enemyCar.OnDamageTaken -= EnemyCar_OnDamageTaken;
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
            enemyCar.OnDamageTaken += EnemyCar_OnDamageTaken;
            enemyCar.SetTarget(_playerCar.View);
            
            _enemyCars.Add(enemyCar);
        }

        private void MakeLightShake()
        {
            var amplitude = Vector3.zero;
            amplitude.x = amplitude.y = 0.25f;
            amplitude.z = 5;
            _levelView.CameraShake.MakeShake(0.5f, 10, amplitude);
        }

        private void MakeStrongShake()
        {
            var amplitude = Vector3.zero;
            amplitude.x = amplitude.y = 0.5f;
            amplitude.z = 10;
            _levelView.CameraShake.MakeShake(0.5f, 10, amplitude);;
        }

        private void SpawnExplosionAt(Vector3 position)
        {
            GameObject.Instantiate(_levelView.ExplosionPrefab, position, Quaternion.identity);
        }

        private void ShowFailureHudDelayed()
        {
            _timerDelayer.DelayAction(1, ShowFailureHud);
        }

        private void ShowFailureHud()
        {
            _hudManager.ShowAdditional<GameplayFailureHudMediator>();
        }
    }
}
