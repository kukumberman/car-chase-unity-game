using System;
using System.Collections.Generic;
using UnityEngine;

namespace CarChase.Gameplay
{
    public abstract class CarController
    {
        public event Action OnHealthChanged;
        public event Action<CarController> OnDeath;
        public event Action OnDamageTaken;

        public int CurrentHealth;
        public int MaxHealth;

        public readonly CarView View;

        protected float _steeringInput;
        protected float _accelerationInput;

        private Dictionary<CarController, int> _attackersWithTime = new();

        public CarController(CarView view)
        {
            View = view;
            View.Controller = this;
        }

        public void Dispose()
        {
            _attackersWithTime.Clear();

            GameObject.Destroy(View.gameObject);
        }

        protected abstract void CalculateMoveDirection();

        public void DoUpdate()
        {
            CalculateMoveDirection();

            View.Rigidbody.rotation -= _steeringInput * View.Props.TurnSpeed;

            Vector2 dir = View.transform.up * View.Props.MoveSpeed * _accelerationInput;
            View.Rigidbody.MovePosition(View.Rigidbody.position + dir * Time.fixedDeltaTime);
        }

        public bool IsDead()
        {
            return CurrentHealth == 0;
        }

        public bool IsAlmostDead()
        {
            return CurrentHealth == 1;
        }

        public virtual void TakeDamage(CarController attacker)
        {
            if (!CanTakeDamage(attacker))
            {
                return;
            }

            if (IsDead())
            {
                return;
            }

            TakeDamageImmediately();
        }

        private void TakeDamageImmediately()
        {
            CurrentHealth = Mathf.Max(CurrentHealth - 1, 0);

            OnDamageTaken.SafeInvoke();

            if (IsDead())
            {
                OnDeath.SafeInvoke(this);
            }
            else
            {
                OnHealthChanged.SafeInvoke();
            }

            if (IsAlmostDead())
            {
                View.ParticleSystem.SetActive(true);
            }
        }

        private bool CanTakeDamage(CarController attacker)
        {
            const int kThresholdMs = 1 * 1000;

            var attackTime = Mathf.FloorToInt(Time.time * 1000);

            if (_attackersWithTime.TryGetValue(attacker, out var lastAttackTime))
            {
                if (attackTime - lastAttackTime < kThresholdMs)
                {
                    return false;
                }
            }

            _attackersWithTime[attacker] = attackTime;

            return true;
        }
    }
    
    public sealed class PlayerCarController : CarController
    {
        public event Action OnScoreChanged;
        public event Action OnCoinsChanged;

        private int _score;
        private int _coins;

        public int Score
        {
            get => _score;
            set
            {
                _score = value;
                OnScoreChanged.SafeInvoke();
            }
        }

        public int Coins
        {
            get => _coins;
            set
            {
                _coins = value;
                OnCoinsChanged.SafeInvoke();
            }
        }

        public PlayerCarController(CarView view) : base(view)
        {

        }
        
        protected override void CalculateMoveDirection()
        {
            var horizontal = Input.GetAxis("Horizontal");

            _steeringInput = horizontal;
            _accelerationInput = 1;
        }
    }

    public sealed class EnemyCarController : CarController
    {
        private CarView _target;

        private Vector3 _directionToTarget;
        private Vector3 _smoothDirection;

        public EnemyCarController(CarView view) : base(view)
        {

        }

        protected override void CalculateMoveDirection()
        {
            if (_target != null)
            {
                _directionToTarget = _target.transform.position - View.transform.position;
                _directionToTarget = View.transform.InverseTransformDirection(_directionToTarget);

                //test - bullshit
                _smoothDirection = Vector3.Slerp(_smoothDirection, _directionToTarget, 0.02f);

                _steeringInput = _directionToTarget.x;
                _accelerationInput = 1;
            }
            else
            {
                _steeringInput = 0;
                _accelerationInput = 0;
            }
        }

        public void SetTarget(CarView target)
        {
            _target = target;
        }
    }
}
