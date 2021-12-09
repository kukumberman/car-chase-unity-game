using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MoneyLabel : MonoBehaviour
{
    [SerializeField] private Text m_Label = null;

	private void OnEnable()
	{
		GameManager.Instance.Money.OnValueChanged += Money_OnValueChanged;
	}

	private void OnDisable()
	{
		GameManager.Instance.Money.OnValueChanged -= Money_OnValueChanged;
	}

	private void Money_OnValueChanged()
	{
		m_Label.text = $"{GameManager.Instance.Money.Value}";
	}
}
