using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopWindow : MonoBehaviour
{
	[SerializeField] private GameObject m_Content = null;
    [SerializeField] private Image m_CarImage = null;
	[SerializeField] private ShopBuyButton m_BuyButton = null;

	private int m_Index = 0;

	private void Awake()
	{
		if (GameManager.Instance.IsLoaded)
		{
			UpdateInitial();
		}
	}

	private void Start()
	{
		m_Content.SetActive(false);
	}

	private void OnEnable()
	{
		GameManager.Instance.OnSaveLoaded += Instance_OnSaveLoaded;
	}

	private void OnDisable()
	{
		GameManager.Instance.OnSaveLoaded -= Instance_OnSaveLoaded;
	}

	private void Instance_OnSaveLoaded()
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
		CarItem car = GameManager.Instance.CarDatabase.Items[m_Index];

		if (GameManager.Instance.IsCarOpened(car.Id))
		{
			GameManager.Instance.SelectCar(car);
			UpdateVisual();
			GameManager.Instance.Save();
		}
		else if (car.Price <= GameManager.Instance.Money.Value)
		{
			GameManager.Instance.Money.Value -= car.Price;
			GameManager.Instance.SelectCar(car);
			GameManager.Instance.SaveData.OpenedCarsIds.Add(car.Id);
			UpdateVisual();
			GameManager.Instance.Save();
		}
	}

	private void UpdateInitial()
	{
		CarItem car = GameManager.Instance.SelectedCar;
		m_CarImage.sprite = car.Sprite;
		m_BuyButton.UpdateVisual(car, true, true);

		m_Index = GameManager.Instance.CarDatabase.Items.IndexOf(car);
	}

	private void UpdateVisual()
	{
		CarItem car = GameManager.Instance.CarDatabase.Items[m_Index];
		m_CarImage.sprite = car.Sprite;

		bool isSelected = car.Id == GameManager.Instance.SelectedCar.Id;
		bool isOpened = GameManager.Instance.IsCarOpened(car.Id);

		m_BuyButton.UpdateVisual(car, isSelected, isOpened);
	}
}
