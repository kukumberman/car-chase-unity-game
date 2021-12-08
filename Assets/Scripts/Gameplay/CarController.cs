using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CarController : MonoBehaviour
{
    [SerializeField] protected float m_TurnSpeed = 5;
    [SerializeField] protected float m_Speed = 10;

    protected float m_AccelerationInput = 1;
    protected float m_SteeringInput = 0;

    private Rigidbody2D m_Rigidbody = null;

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody2D>();
    }

    protected abstract void Move();

    private void FixedUpdate()
    {
        Move();

        m_Rigidbody.rotation -= m_SteeringInput * m_TurnSpeed;

        Vector2 dir = transform.up * m_Speed * m_AccelerationInput;
        m_Rigidbody.MovePosition(m_Rigidbody.position + dir * Time.fixedDeltaTime);
    }
}
