using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopWindow : MonoBehaviour
{
    [SerializeField] private Image m_CarImage = null;
	[SerializeField] private ShopBuyButton m_BuyButton = null;

	private int m_Index = 0;

	private void Start()
	{
		UpdateInitial();
	}

	public void MoveNext()
	{
		if (m_Index + 1 == GameManager.Instance.CarDatabase.Items.Count)
		{
			m_Index = 0;
		}
		else
		{
			m_Index++;
		}

		UpdateVisual();
	}

	public void MovePrev()
	{
		if (m_Index - 1 < 0)
		{
			m_Index = GameManager.Instance.CarDatabase.Items.Count - 1;
		}
		else
		{
			m_Index--;
		}

		UpdateVisual();
	}

	public void HandleClickBuy()
	{
		// todo price
	}

	private void UpdateInitial()
	{
		CarItem car = GameManager.Instance.SelectedCar;
		m_CarImage.sprite = car.Sprite;

		m_BuyButton.UpdateVisual(car, true, true);
	}

	private void UpdateVisual()
	{
		CarItem car = GameManager.Instance.CarDatabase.Items[m_Index];
		m_CarImage.sprite = car.Sprite;
		m_BuyButton.UpdateVisual(car, false, false);
	}
}
