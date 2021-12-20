using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeaderboardWindow : MonoBehaviour
{
	[SerializeField] private string m_TableName = "ScoreTable";
	[SerializeField] private GameObject m_Content = null;
    [SerializeField] private LeaderboardEntry m_ElementPrefab = null;
    [SerializeField] private Transform m_ElementsParent = null;
	[Space]
	[SerializeField] private Transform m_PlayerElementParent = null;

    private LeaderboardEntry[] m_Elements = null;

	private LeaderboardEntry m_PlayerElement = null;

    private YandexSDK m_SDK = null;

	private YandexSDK.LeaderboardData m_LeaderboardData;

	private void Awake()
	{
        m_SDK = FindObjectOfType<YandexSDK>();
	}

	private void Start()
	{
		m_Content.SetActive(false);

		m_PlayerElementParent.gameObject.SetActive(false);

		m_SDK.PopulateLeaderboardEntries(m_TableName);
	}

	private void OnEnable()
	{
		m_SDK.OnLeaderboardEntriesFetched += M_SDK_OnLeaderboardEntriesFetched;
		m_SDK.OnPlayerScoreFetched += M_SDK_OnPlayerScoreFetched;
		m_SDK.OnPlayerAuthorized += M_SDK_OnPlayerAuthorized;
	}

	private void OnDisable()
	{
		m_SDK.OnLeaderboardEntriesFetched -= M_SDK_OnLeaderboardEntriesFetched;
		m_SDK.OnPlayerScoreFetched -= M_SDK_OnPlayerScoreFetched;
		m_SDK.OnPlayerAuthorized -= M_SDK_OnPlayerAuthorized;
	}

	private void M_SDK_OnPlayerAuthorized()
	{
		m_SDK.PopulatePlayerScore(m_TableName);
	}

	private void M_SDK_OnLeaderboardEntriesFetched(YandexSDK.OnLeaderboardEntriesFetchedEventArgs args)
	{
		m_LeaderboardData = args.LeaderboardData;

		SpawnElements();
		UpdateElements();

		if (m_SDK.IsPlayerAuthorized)
		{
			M_SDK_OnPlayerAuthorized();
		}
	}

	private void M_SDK_OnPlayerScoreFetched(YandexSDK.OnPlayerScoreFetchedEventArgs args)
	{
		if (args.TableName != m_TableName)
		{
			return;
		}

		m_PlayerElementParent.gameObject.SetActive(true);

		if (m_LeaderboardData.entries.Contains(args.Entry))
		{
			m_PlayerElement.UpdateVisual(m_LeaderboardData.entries.IndexOf(args.Entry), args.Entry);
		}
		else
		{
			m_PlayerElement.UpdateVisual(998, args.Entry);
		}
	}

	private void SpawnElements()
	{
		m_ElementsParent.DestoryChilds();

		m_Elements = new LeaderboardEntry[m_LeaderboardData.entries.Count];

		for (int i = 0; i < m_Elements.Length; i++)
		{
			m_Elements[i] = Instantiate(m_ElementPrefab, m_ElementsParent);
		}

		m_PlayerElement = Instantiate(m_ElementPrefab, m_PlayerElementParent);
	}

	private void UpdateElements()
	{
		for (int i = 0; i < m_Elements.Length; i++)
		{
			m_Elements[i].UpdateVisual(i, m_LeaderboardData.entries[i]);
		}
	}
}
