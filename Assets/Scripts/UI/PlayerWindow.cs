using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerWindow : MonoBehaviour
{
	// todo: avatar

	[SerializeField] private Text m_NameLabel = null;

    private YandexSDK m_YandexSDK = null;

	private void Awake()
	{
		m_YandexSDK = FindObjectOfType<YandexSDK>();
	}

	private void Start()
	{
		if (m_YandexSDK.IsPlayerAuthorized)
		{
			M_YandexSDK_OnPlayerAuthorized();
		}
	}

	private void OnEnable()
	{
		m_YandexSDK.OnPlayerAuthorized += M_YandexSDK_OnPlayerAuthorized;
	}

	private void OnDisable()
	{
		m_YandexSDK.OnPlayerAuthorized -= M_YandexSDK_OnPlayerAuthorized;
	}

	private void M_YandexSDK_OnPlayerAuthorized()
	{
		m_NameLabel.text = m_YandexSDK.Player.name;
	}
}
