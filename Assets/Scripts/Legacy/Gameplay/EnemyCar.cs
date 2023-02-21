using Legacy;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCar : CarController
{
    [Header("Enemy Car")]
    [SerializeField] private bool m_RandomizeDriving = false;
    [SerializeField] private int m_StartHealth = 2;

    private Transform m_Target = null;

    private Vector3 m_ChasePoint = Vector3.zero;

    private void Start()
    {
        CurrentHealth.Value = m_StartHealth;

        m_Target = FindObjectOfType<PlayerCar>().transform;

        StartCoroutine(ChasePointRoutine());
    }

    private IEnumerator ChasePointRoutine()
    {
        var wait = new WaitForSeconds(0.2f);

        float maxOffset = 0.5f;

        while (true)
        {
            Vector3 offset = m_RandomizeDriving ? m_Target.right * Random.Range(-maxOffset, maxOffset) : Vector3.zero;
            m_ChasePoint = m_Target.position + offset;

            yield return wait;
        }
    }

    protected override void Move()
    {
        Vector3 dir = m_ChasePoint - transform.position;
        dir = transform.InverseTransformDirection(dir);

        m_SteeringInput = dir.x;
    }

    private void OnDeath()
    {
        m_Rigidbody.bodyType = RigidbodyType2D.Static;
        Destroy(gameObject);
        // todo: spawn particle
    }

    public override void OnCollision()
    {
        base.OnCollision();

        if (CurrentHealth.Value == 0)
        {
            OnDeath();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<CarController>(out var car))
        {
            car.OnCollision();

            if (car is PlayerCar)
            {
                OnCollision();
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(m_ChasePoint, 0.1f);
    }
}
