using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ScoreHandler : MonoBehaviour
{
	public event Action<int> OnScoreChanged = null;

    private int m_CurrentScore = 0;

	private float m_Timer = 0;

	private bool m_IsScoreAllowed = true;

	private PlayerCar m_Player = null;

	[SerializeField] private string m_TableName = "ScoreTable";

	private void Awake()
	{
		m_Player = FindObjectOfType<PlayerCar>();
	}

	private void OnEnable()
	{
		m_Player.CurrentHealth.OnValueChanged += CurrentHealth_OnValueChanged;
	}

	private void OnDisable()
	{
		m_Player.CurrentHealth.OnValueChanged -= CurrentHealth_OnValueChanged;
	}

	private void Start()
	{
		SyncScore();
	}

	private void CurrentHealth_OnValueChanged()
	{
		if (m_Player.CurrentHealth.Value == 0)
		{
			m_IsScoreAllowed = false;
			Debug.Log(m_CurrentScore);

			// todo: score
			FindObjectOfType<YandexSDK>()?.SetLeaderboardScore(m_TableName, m_CurrentScore);
		}
	}

	private void Update()
	{
		if (!m_IsScoreAllowed) return;

		m_Timer += Time.deltaTime;

		if (m_Timer > 1)
		{
			m_Timer = 0;

			m_CurrentScore += 1;

			SyncScore();
		}
	}

	private void SyncScore()
	{
		OnScoreChanged?.Invoke(m_CurrentScore);
	}
}
