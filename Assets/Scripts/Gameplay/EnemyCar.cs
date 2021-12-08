using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCar : CarController
{
    private Transform m_Target = null;

    private void Start()
    {
        m_Target = FindObjectOfType<PlayerCar>().transform;
    }

	protected override void Move()
	{
        Vector3 dir = m_Target.position - transform.position;
        dir = transform.InverseTransformDirection(dir);

        m_SteeringInput = dir.x;
    }

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.gameObject.TryGetComponent<PlayerCar>(out var player))
		{
            player.DoBullshit();
		}
	}
}
