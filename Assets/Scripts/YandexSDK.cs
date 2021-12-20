using System.Collections;
using System.Collections.Generic;
using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class YandexSDK : Singleton<YandexSDK>
{
    public class OnPlayerScoreFetchedEventArgs
	{
        public string TableName { get; }
        public LeaderboardEntry Entry { get; }

        public OnPlayerScoreFetchedEventArgs(string tableName, LeaderboardEntry enry)
		{
            TableName = tableName;
            Entry = enry;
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
    public struct LeaderboardEntry
    {
        public string name;
        public int score;
        public string uniqueId;

        public LeaderboardEntry(string _name, int _score, string id)
		{
            name = _name;
            score = _score;
            uniqueId = id;
        }
    }

    [Serializable]
    public class PlayerData
	{
        public string name;
        public string uniqueId;
        public string avatar;
	}

    #region External

    [DllImport("__Internal")]
    private static extern void AuthPlayerEx();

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

    [DllImport("__Internal")]
    private static extern void OverridePlayerScoreEx(string tableName, int score);

    #endregion

    #region Events

    public event Action OnPlayerAuthorized = null;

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

    private bool m_IsPlayerAuthorized = false;

    private PlayerData m_PlayerData = null;

    public bool IsPlayerAuthorized => m_IsPlayerAuthorized;

    public PlayerData Player => m_PlayerData;

    private Dictionary<string, int> m_DebugScoreTables = new Dictionary<string, int>();

	#region Public

    public void AuthorizePlayer()
	{
#if UNITY_EDITOR
        PlayerData player = new PlayerData();
        player.uniqueId = "146";
        player.name = "Cucumber";
        player.avatar = "todo";
        string json = JsonUtility.ToJson(player);
        HandlePlayerAuth(json);
#elif UNITY_WEBGL
        AuthPlayerEx();
#endif
    }

    public void ShowInterstitialAdv()
    {
#if UNITY_EDITOR
        Debug.Log("Initiator: ShowFullscreenAd");
#elif UNITY_WEBGL
        ShowInterstitialAdvEx();
#endif
    }

    public void ShowRewardedAdv(string id)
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
            LeaderboardEntry e = new LeaderboardEntry($"Dummy ${i}", 100 - i, $"{i}");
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

        LeaderboardEntry player = new LeaderboardEntry();
        player.name = "Cucumber";
        player.score = score;
        player.uniqueId = "id_146";

        HandlePlayerScoreFetch(tableName, player);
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
        if (score > m_DebugScoreTables[tableName])
		{
            m_DebugScoreTables[tableName] = score;
		}
#elif UNITY_WEBGL
        SetLeaderboardScoreEx(tableName, score);
#endif
    }

    public void OverrideLeaderboardScore(string tableName, int score)
	{
#if UNITY_EDITOR
        if (!m_DebugScoreTables.ContainsKey(tableName))
        {
            m_DebugScoreTables[tableName] = 0;
        }
#elif UNITY_WEBGL
        OverridePlayerScoreEx(tableName, score);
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

    private void HandlePlayerScoreFetch(string tableName, LeaderboardEntry player)
	{
        OnPlayerScoreFetched?.Invoke(new OnPlayerScoreFetchedEventArgs(tableName, player));
    }

	#endregion

    private void HandlePlayerAuth(string json)
	{
        // todo: player texture
        m_PlayerData = JsonUtility.FromJson<PlayerData>(json);
        m_IsPlayerAuthorized = true;
        OnPlayerAuthorized?.Invoke();
	}
}
