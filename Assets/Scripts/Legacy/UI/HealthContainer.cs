using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthContainer : MonoBehaviour
{
    [SerializeField] private HealthElement m_ElementPrefab = null;
	[SerializeField] private Transform m_ElementsParent = null;

	private HealthElement[] m_Elements = null;

	private PlayerCar m_Player = null;

	private void Awake()
	{
		m_Player = FindObjectOfType<PlayerCar>();
	}

	private void Start()
	{
		if (GameManager.Instance.IsLoaded)
		{
			SpawnElements();
		}
	}

	private void OnEnable()
	{
		GameManager.Instance.OnSaveLoaded += Instance_OnSaveLoaded;
		m_Player.CurrentHealth.OnValueChanged += CurrentHealth_OnValueChanged;
	}

	private void OnDisable()
	{
		GameManager.Instance.OnSaveLoaded -= Instance_OnSaveLoaded;
		m_Player.CurrentHealth.OnValueChanged -= CurrentHealth_OnValueChanged;
	}

	private void Instance_OnSaveLoaded()
	{
		SpawnElements();
	}

	private void CurrentHealth_OnValueChanged()
	{
		UpdateElements();
	}

	private void SpawnElements()
	{
		m_ElementsParent.DestoryChilds();

		int maxHp = GameManager.Instance.SelectedCar.Health;

		m_Elements = new HealthElement[maxHp];

		for (int i = 0; i < m_Elements.Length; i++)
		{
			m_Elements[i] = Instantiate(m_ElementPrefab, m_ElementsParent);
		}
	}

	private void UpdateElements()
	{
		int currentHp = m_Player.CurrentHealth.Value;

		for (int i = 0; i < m_Elements.Length; i++)
		{
			bool active = i < currentHp;
			m_Elements[i].UpdateVisual(active);
		}
	}
}
