using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCar : CarController
{
	protected override void Move()
	{
        m_SteeringInput = Input.GetAxis("Horizontal");
    }
}
