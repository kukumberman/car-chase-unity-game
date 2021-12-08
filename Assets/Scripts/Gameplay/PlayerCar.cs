using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCar : CarController
{
	private float bullshitTimer = 0;

	private float bullshitHorizontal = 0;

	protected override void Move()
	{
		float horizontal = Input.GetAxis("Horizontal");
		m_SteeringInput = Mathf.Lerp(horizontal, bullshitHorizontal, bullshitTimer);
		
		m_AccelerationInput = Mathf.Lerp(1, 1.5f, bullshitTimer);

		bullshitTimer = Mathf.Max(0, bullshitTimer - Time.deltaTime);
    }

	public void DoBullshit()
	{
		bullshitTimer = 1;
		bullshitHorizontal = Random.Range(0, 2) == 0 ? -1 : 1;
	}
}
