using System.Collections;
using System.Collections.Generic;
using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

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
    private static extern void AuthPlayerPopupEx();

    [DllImport("__Internal")]
    private static extern void AuthPlayerSilentEx();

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
    public event Action OnPlayerAvatarLoaded = null;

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

    private Texture2D m_PlayerAvatar = null;

    private bool m_IsPlayerAvatarLoaded = false;

    public bool IsPlayerAuthorized => m_IsPlayerAuthorized;
    
    public PlayerData Player => m_PlayerData;

    public Texture2D PlayerAvatar => m_PlayerAvatar;

    public bool IsPlayerAvatarLoaded => m_IsPlayerAvatarLoaded;

    private Dictionary<string, int> m_DebugScoreTables = new Dictionary<string, int>();

    private PlayerData m_DebugPlayer = new PlayerData()
    {
        uniqueId = "0",
        name = "Дима Огурец",
        avatar = "https://thumbs.dreamstime.com/b/супер-крутые-свежие-куски-огурца-на-плите-мультфильма-иллюстрации-142568936.jpg"
    };

    #region Public

    private void Start()
    {
        AuthorizePlayerSilently();
    }

    private void AuthorizePlayerSilently()
    {
#if !UNITY_EDITOR && UNITY_WEBGL
        AuthPlayerSilentEx();
#endif
    }

    public void AuthorizePlayer()
	{
#if UNITY_EDITOR
        string json = JsonUtility.ToJson(m_DebugPlayer);
        HandlePlayerAuth(json);
#elif UNITY_WEBGL
        AuthPlayerPopupEx();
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

        int playerScore = 146;

        m_DebugScoreTables[tableName] = playerScore;

        data.entries.Add(new LeaderboardEntry(m_DebugPlayer.name, playerScore, m_DebugPlayer.uniqueId));
        data.entries.Add(new LeaderboardEntry("Саша Ламба", 146, "1"));
        data.entries.Add(new LeaderboardEntry("Лерусик", 130, "2"));
        data.entries.Add(new LeaderboardEntry("Александр Хрюша", 128, "3"));
        data.entries.Add(new LeaderboardEntry("Виталя Репер", 100, "4"));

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
        player.name = m_DebugPlayer.name;
        player.score = score;
        player.uniqueId = m_DebugPlayer.uniqueId;

        HandlePlayerScoreFetch(tableName, JsonUtility.ToJson(player));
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
        OnLeaderboardEntriesFetched?.Invoke(new OnLeaderboardEntriesFetchedEventArgs(data));
    }

    private void HandlePlayerScoreFetch(string tableName, string json)
	{
        LeaderboardEntry player = JsonUtility.FromJson<LeaderboardEntry>(json);
        OnPlayerScoreFetched?.Invoke(new OnPlayerScoreFetchedEventArgs(tableName, player));
    }

	#endregion

    private void HandlePlayerAuth(string json)
	{
        m_PlayerData = JsonUtility.FromJson<PlayerData>(json);

        string avatarUrl = m_PlayerData.avatar;

		StartCoroutine(DownloadTexture(avatarUrl, (texture) =>
        {
            m_PlayerAvatar = texture;
            m_IsPlayerAvatarLoaded = true;
            OnPlayerAvatarLoaded?.Invoke();
        }));

		m_IsPlayerAuthorized = true;
        OnPlayerAuthorized?.Invoke();
	}

    private IEnumerator DownloadTexture(string url, Action<Texture2D> action)
	{
        UnityWebRequest www = UnityWebRequestTexture.GetTexture(url);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
		{
            Debug.Log(www.error);
            Debug.Log(www.responseCode);
        }
        else
		{
            Texture2D texture = DownloadHandlerTexture.GetContent(www);
            action(texture);
		}
    }
}
