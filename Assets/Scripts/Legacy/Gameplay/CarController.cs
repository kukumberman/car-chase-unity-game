using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Legacy
{
    public abstract class CarController : MonoBehaviour
    {
        [Header("Car Controller")]
        [SerializeField] protected float m_TurnSpeed = 5;
        [SerializeField] protected float m_Speed = 10;

        public Var<int> CurrentHealth = new Var<int>();

        protected float m_AccelerationInput = 1;
        protected float m_SteeringInput = 0;

        protected Rigidbody2D m_Rigidbody = null;

        private void Awake()
        {
            m_Rigidbody = GetComponent<Rigidbody2D>();
        }

        protected abstract void Move();

        public virtual void OnCollision()
        {
            CurrentHealth.Value -= 1;
        }

        private void FixedUpdate()
        {
            if (CurrentHealth.Value == 0) return;

            Move();

            m_Rigidbody.rotation -= m_SteeringInput * m_TurnSpeed;

            Vector2 dir = transform.up * m_Speed * m_AccelerationInput;
            m_Rigidbody.MovePosition(m_Rigidbody.position + dir * Time.fixedDeltaTime);
        }
    }
}