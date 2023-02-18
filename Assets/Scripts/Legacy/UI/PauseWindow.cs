using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseWindow : MonoBehaviour
{
	[SerializeField] private GameObject m_Content = null;

    public void OnClickPause()
	{
		m_Content.SetActive(true);
		Time.timeScale = 0;
	}

	public void OnClickContinue()
	{
		m_Content.SetActive(false);
		Time.timeScale = 1;
	}

	public void OnClickGoToMenu()
	{
		Time.timeScale = 1;
		FindObjectOfType<SceneNavigator>().LoadScene("MenuScene");
	}
}
