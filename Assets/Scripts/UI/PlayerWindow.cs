using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerWindow : MonoBehaviour
{
	[SerializeField] private Image m_AvatarImage = null;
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

		if (m_YandexSDK.IsPlayerAvatarLoaded)
		{
			M_YandexSDK_OnPlayerAvatarLoaded();
		}
	}

	private void OnEnable()
	{
		m_YandexSDK.OnPlayerAuthorized += M_YandexSDK_OnPlayerAuthorized;
		m_YandexSDK.OnPlayerAvatarLoaded += M_YandexSDK_OnPlayerAvatarLoaded;
	}

	private void OnDisable()
	{
		m_YandexSDK.OnPlayerAuthorized -= M_YandexSDK_OnPlayerAuthorized;
		m_YandexSDK.OnPlayerAvatarLoaded -= M_YandexSDK_OnPlayerAvatarLoaded;
	}

	private void M_YandexSDK_OnPlayerAuthorized()
	{
		m_NameLabel.text = m_YandexSDK.Player.name;
	}

	private void M_YandexSDK_OnPlayerAvatarLoaded()
	{
		Texture2D t = m_YandexSDK.PlayerAvatar;
		m_AvatarImage.sprite = Sprite.Create(t, new Rect(0, 0, t.width, t.height), Vector2.one * 0.5f);
	}
}
