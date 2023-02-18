using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardEntry : MonoBehaviour
{
	[SerializeField] private Image m_MedalImage = null;
	[SerializeField] private Text m_NameLabel = null;
	[SerializeField] private Text m_ScoreLabel = null;
	[SerializeField] private Text m_PlaceLabel = null;

	[SerializeField] private Sprite[] m_MedalSprites = null;

    public void UpdateVisual(int index, YandexSDK.LeaderboardEntry entry)
	{
		bool hasMedal = index < 3;

		m_MedalImage.gameObject.SetActive(hasMedal);
		m_PlaceLabel.gameObject.SetActive(!hasMedal);

		if (hasMedal)
		{
			m_MedalImage.sprite = m_MedalSprites[index];
		}

		m_NameLabel.text = entry.name;
		m_ScoreLabel.text = $"{entry.score}";
		m_PlaceLabel.text = $"{index + 1}";
	}
}
