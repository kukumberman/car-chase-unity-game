using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImageSpriteSwitcher : MonoBehaviour
{
    [SerializeField] private Image m_Image = null;
    [SerializeField] private int m_FramesPerSecond = 10;
    [SerializeField] private Sprite[] m_Sprites = null;

    private int m_CurrentIndex = 0;

    private IEnumerator Start()
    {
        var wait = new WaitForSeconds(1f / m_FramesPerSecond);

        while (true)
        {
            m_Image.sprite = m_Sprites[(m_CurrentIndex++) % m_Sprites.Length];

            yield return wait;
        }
    }
}
