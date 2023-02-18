using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class RewardedVideoHandler : MonoBehaviour
{
	[SerializeField] private float m_DelayInMinutes = 5;
	[SerializeField] private int m_MoneyReward = 250;
	[SerializeField] private GameObject m_Container = null;

	private YandexSDK m_SDK = null;

	private const string REWARDED_ID = "GIVE_ME_MONEY";

	private void Awake()
	{
		m_SDK = FindObjectOfType<YandexSDK>();
	}

	private void OnEnable()
	{
		GameManager.Instance.OnSaveLoaded += M_SaveManager_OnSaveLoaded;
		m_SDK.OnRewardedAdvWatched += M_SDK_OnRewardedAdvWatched;
	}

	private void OnDisable()
	{
		GameManager.Instance.OnSaveLoaded -= M_SaveManager_OnSaveLoaded;
		m_SDK.OnRewardedAdvWatched -= M_SDK_OnRewardedAdvWatched;
	}

	private void M_SaveManager_OnSaveLoaded()
	{
		long difference = GetElapsedTime() - GameManager.Instance.SaveData.LastTimeRewardedVideoWatched;
		bool active = difference > m_DelayInMinutes * 60;
		m_Container.SetActive(active);
	}

	private long GetElapsedTime()
	{
		return new DateTimeOffset(DateTime.Now).ToUnixTimeSeconds();
	}

	public void ClickHandler()
	{
		m_SDK.ShowRewardedAdv(REWARDED_ID);
	}

	private void M_SDK_OnRewardedAdvWatched(string id)
	{
		if (id != REWARDED_ID) return;

		m_Container.SetActive(false);

		GameManager.Instance.SaveData.LastTimeRewardedVideoWatched = GetElapsedTime();
		GameManager.Instance.Money.Value += m_MoneyReward;
		GameManager.Instance.Save();
	}
}
