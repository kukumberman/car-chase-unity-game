using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopBuyButton : MonoBehaviour
{
	[SerializeField] private GameObject m_PriceContainer = null;
    [SerializeField] private Text m_PriceLabel = null;

	[SerializeField] private Image m_BackgroundImage = null;
	[SerializeField] private Text m_Label = null;

	[Header("Colors")]
	[SerializeField] private Color m_LockedColor = Color.black;
	[SerializeField] private Color m_OpenedColor = Color.blue;
	[SerializeField] private Color m_SelectedColor = Color.green;

	public void UpdateVisual(CarItem car, bool isSelected, bool isOpened)
	{
		m_BackgroundImage.color = isSelected ? m_SelectedColor : (isOpened ? m_OpenedColor : m_LockedColor);

		if (isOpened)
		{
			m_PriceContainer.SetActive(false);
			m_Label.gameObject.SetActive(true);
		}
		else
		{
			m_PriceContainer.SetActive(true);
			m_Label.gameObject.SetActive(false);
		}

		m_PriceLabel.text = $"{car.Price}";
		m_Label.text = isSelected ? "Выбрано" : "Куплено";
	}
}
