using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameplayScoreLabel : MonoBehaviour
{
	[SerializeField] private Text m_Label = null;

    private ScoreHandler m_ScoreHandler = null;

	private void Awake()
	{
        m_ScoreHandler = FindObjectOfType<ScoreHandler>();
	}

	private void OnEnable()
	{
		m_ScoreHandler.OnScoreChanged += M_ScoreHandler_OnScoreChanged;
	}

	private void OnDisable()
	{
		m_ScoreHandler.OnScoreChanged -= M_ScoreHandler_OnScoreChanged;
	}

	private void M_ScoreHandler_OnScoreChanged(int currentScore)
	{
		m_Label.text = $"{currentScore}";
	}
}
