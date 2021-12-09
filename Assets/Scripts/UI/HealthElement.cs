using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthElement : MonoBehaviour
{
	[SerializeField] private Image m_HeartImage = null;

    public void UpdateVisual(bool active)
	{
		m_HeartImage.color = active ? Color.white : Color.black;
	}
}
