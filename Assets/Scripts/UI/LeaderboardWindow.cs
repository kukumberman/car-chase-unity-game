using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeaderboardWindow : MonoBehaviour
{
	[SerializeField] private GameObject m_Content = null;
    [SerializeField] private LeaderboardEntry m_ElementPrefab = null;
    [SerializeField] private Transform m_ElementsParent = null;

    private LeaderboardEntry[] m_Elements = null;

    private YandexSDK m_SDK = null;

	private YandexSDK.LeaderboardData m_LeaderboardData = null;

	private string m_TableName = "todo";

	private void Awake()
	{
        m_SDK = FindObjectOfType<YandexSDK>();
	}

	private void Start()
	{
		m_Content.SetActive(false);

		m_SDK.PopulateLeaderboardEntries(m_TableName);
	}

	private void OnEnable()
	{
		m_SDK.OnLeaderboardEntriesFetched += M_SDK_OnLeaderboardEntriesFetched;
	}

	private void OnDisable()
	{
		m_SDK.OnLeaderboardEntriesFetched -= M_SDK_OnLeaderboardEntriesFetched;
	}

	private void M_SDK_OnLeaderboardEntriesFetched(YandexSDK.OnLeaderboardEntriesFetchedEventArgs args)
	{
		m_LeaderboardData = args.LeaderboardData;

		SpawnElements();
		UpdateElements();
	}

	private void SpawnElements()
	{
		m_ElementsParent.DestoryChilds();

		m_Elements = new LeaderboardEntry[m_LeaderboardData.entries.Count];

		for (int i = 0; i < m_Elements.Length; i++)
		{
			m_Elements[i] = Instantiate(m_ElementPrefab, m_ElementsParent);
		}
	}

	private void UpdateElements()
	{
		for (int i = 0; i < m_Elements.Length; i++)
		{
			m_Elements[i].UpdateVisual(i, m_LeaderboardData.entries[i]);
		}
	}

}
