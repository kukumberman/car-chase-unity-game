using System.Collections;
using System.Collections.Generic;
using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class YandexSDK : MonoBehaviour
{
    public class OnPlayerScoreFetchedEventArgs
	{
        public string TableName { get; }
        public int Score { get; }

        public OnPlayerScoreFetchedEventArgs(string tableName, int score)
		{
            TableName = tableName;
            Score = score;
		}
	}

	public class OnLeaderboardEntriesFetchedEventArgs
	{
        public LeaderboardData LeaderboardData { get; }

        public OnLeaderboardEntriesFetchedEventArgs(LeaderboardData data)
		{
            LeaderboardData = data;
		}
	}

	[Serializable]
	public class LeaderboardData
	{
        public string tableName;
        public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
    }


	[Serializable]
    public class LeaderboardEntry
    {
        public string name;
        public int score;

        public LeaderboardEntry(string _name, int _score)
		{
            name = _name;
            score = _score;
		}
    }

	#region External

	[DllImport("__Internal")]
    private static extern void ShowInterstitialAdvEx();

    [DllImport("__Internal")]
    private static extern void ShowRewardedAdvEx(string id);

    [DllImport("__Internal")]
    private static extern void GetLeaderboardEntriesEx(string tableName);

    [DllImport("__Internal")]
    private static extern void GetPlayerScoreEx(string tableName);

    [DllImport("__Internal")]
    private static extern void SetLeaderboardScoreEx(string tableName, int score);

	#endregion

	#region Events

	public event Action<string> OnRewardedAdvWatched = null;
	public event Action<string> OnRewardedAdvOpen = null;
	public event Action<string> OnRewardedAdvClosed = null;
	public event Action<string> OnRewardedAdvError = null;

    public event Action OnInterstitialAdvClosed = null;
    public event Action OnInterstitialAdvOpen = null;
    public event Action OnInterstitialAdvError = null;

    public event Action<OnPlayerScoreFetchedEventArgs> OnPlayerScoreFetched = null;
    public event Action<OnLeaderboardEntriesFetchedEventArgs> OnLeaderboardEntriesFetched = null;

    #endregion

    private Dictionary<string, int> m_DebugScoreTables = new Dictionary<string, int>();

	#region Public

	public void ShowFullscreenAd()
    {
#if UNITY_EDITOR
        Debug.Log("Initiator: ShowFullscreenAd");
#elif UNITY_WEBGL
        ShowInterstitialAdvEx();
#endif
    }

    public void ShowRewardedAd(string id)
    {
#if UNITY_EDITOR
        OnRewardedAdWatched(id);
#elif UNITY_WEBGL
        ShowRewardedAdvEx(id);
#endif
    }

    public void PopulateLeaderboardEntries(string tableName)
	{
#if UNITY_EDITOR
        LeaderboardData data = new LeaderboardData();
        data.tableName = tableName;

		for (int i = 0; i < 10; i++)
		{
            LeaderboardEntry e = new LeaderboardEntry($"Dummy ${i}", 100 - i);
            data.entries.Add(e);
		}

        string json = JsonUtility.ToJson(data);
        HandleLeaderboardEntriesFetch(json);
#elif UNITY_WEBGL
        GetLeaderboardEntriesEx(tableName);
#endif
    }

    public void PopulatePlayerScore(string tableName)
    {
#if UNITY_EDITOR
        if (!m_DebugScoreTables.ContainsKey(tableName))
        {
            m_DebugScoreTables[tableName] = 0;
        }

        int score = m_DebugScoreTables[tableName];

        HandlePlayerScoreFetch(tableName, score);
#elif UNITY_WEBGL
        GetPlayerScoreEx(tableName);
#endif
    }

    public void SetLeaderboardScore(string tableName, int score)
    {
#if UNITY_EDITOR
        if (!m_DebugScoreTables.ContainsKey(tableName))
		{
            m_DebugScoreTables[tableName] = 0;
        }
        m_DebugScoreTables[tableName] = score;
#elif UNITY_WEBGL
        SetLeaderboardScoreEx(tableName, score);
#endif
    }

    #endregion

    #region SendMessage.Adv

    private void OnInterstitialClosed()
    {
        OnInterstitialAdvClosed?.Invoke();
    }

    private void OnInterstitialOpen()
    {
        OnInterstitialAdvOpen?.Invoke();
    }

    private void OnInterstitialError()
    {
        OnInterstitialAdvError?.Invoke();
    }

    private void OnRewardedAdOpened(string id)
    {
        OnRewardedAdvOpen?.Invoke(id);
    }

    private void OnRewardedAdWatched(string id)
    {
        OnRewardedAdvWatched?.Invoke(id);
    }

    private void OnRewardedAdClosed(string id)
    {
        OnRewardedAdvClosed?.Invoke(id);
    }

    private void OnRewardedAdError(string id)
    {
        OnRewardedAdvError?.Invoke(id);
    }

	#endregion

	#region SendMessage.Leaderboard

    private void HandleLeaderboardEntriesFetch(string json)
	{
        LeaderboardData data = JsonUtility.FromJson<LeaderboardData>(json);
        HandleLeaderboardEntriesFetch(data);
    }

    private void HandleLeaderboardEntriesFetch(LeaderboardData data)
	{
        OnLeaderboardEntriesFetched?.Invoke(new OnLeaderboardEntriesFetchedEventArgs(data));
    }

    private void HandlePlayerScoreFetch(string tableName, int score)
	{
        OnPlayerScoreFetched?.Invoke(new OnPlayerScoreFetchedEventArgs(tableName, score));
    }

	#endregion
}
