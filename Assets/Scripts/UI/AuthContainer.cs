using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AuthContainer : MonoBehaviour
{
	[Header("UI")]
	[SerializeField] private GameObject m_AuthContainer = null;
	[SerializeField] private Button m_AuthButton = null;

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

		m_AuthButton.onClick.AddListener(m_YandexSDK.AuthorizePlayer);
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
		m_AuthContainer.SetActive(false);
	}
}
