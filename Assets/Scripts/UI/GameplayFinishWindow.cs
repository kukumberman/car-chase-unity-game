using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameplayFinishWindow : MonoBehaviour
{
	[SerializeField] private GameObject m_Content = null;

    private PlayerCar m_Player = null;

	private void Awake()
	{
        m_Player = FindObjectOfType<PlayerCar>();
	}

	private void Start()
	{
		m_Content.SetActive(false);
	}

	private void OnEnable()
	{
		m_Player.CurrentHealth.OnValueChanged += CurrentHealth_OnValueChanged;
	}

	private void OnDisable()
	{
		m_Player.CurrentHealth.OnValueChanged -= CurrentHealth_OnValueChanged;
	}

	private void CurrentHealth_OnValueChanged()
	{
		if (m_Player.CurrentHealth.Value == 0)
		{
			float delay = 1;
			this.InvokeDelayed(delay, ShowContent);
		}
	}

	private void ShowContent()
	{
		m_Content.SetActive(true);
	}
}
