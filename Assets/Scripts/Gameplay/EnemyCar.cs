using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCar : CarController
{
    [Header("Enemy Car")]
    [SerializeField] private int m_StartHealth = 2;

    private Transform m_Target = null;

    private Vector3 m_ChasePoint = Vector3.zero;

    private float m_LastTimeDamaged = 0;

    private void Start()
    {
        CurrentHealth.Value = m_StartHealth;

        m_Target = FindObjectOfType<PlayerCar>().transform;

        StartCoroutine(ChasePointRoutine());
    }

    private IEnumerator ChasePointRoutine()
	{
        var wait = new WaitForSeconds(0.5f);

        while (true)
		{
            Vector3 offset = m_Target.right * Random.Range(-1f, 1f);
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

	public override void OnCollision()
	{
        base.OnCollision();

        if (CurrentHealth.Value == 0)
		{
            m_Rigidbody.bodyType = RigidbodyType2D.Static;
		}
    }

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.gameObject.TryGetComponent<CarController>(out var car))
		{
            float velocity = collision.relativeVelocity.magnitude;

            if (velocity < 10) return;

            car.OnCollision();
		}
	}
}
