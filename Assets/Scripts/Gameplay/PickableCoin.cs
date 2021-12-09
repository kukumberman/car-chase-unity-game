using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickableCoin : MonoBehaviour
{
	[SerializeField] private int m_MoneyAmount = 10;

	private void OnTriggerEnter2D(Collider2D collision)
	{
		// todo: animate

		if (collision.gameObject.GetComponentInParent<PlayerCar>())
		{
			GameManager.Instance.Money.Value += m_MoneyAmount;
			GameManager.Instance.Save();
		}

		Destroy(gameObject);
	}
}
