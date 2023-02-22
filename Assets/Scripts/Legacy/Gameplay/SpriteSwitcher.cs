using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteSwitcher : MonoBehaviour
{
    [SerializeField] private SpriteRenderer m_SpriteRenderer = null;
    [SerializeField] private int m_FramesPerSecond = 10;
    [SerializeField] private Sprite[] m_Sprites = null;

    private int m_CurrentIndex = 0;

    private Coroutine _coroutine;

    private void OnEnable()
    {
        _coroutine = StartCoroutine(Routine());
    }

    private void OnDisable()
    {
        StopCoroutine(_coroutine);
    }

    private IEnumerator Routine()
    {
        var wait = new WaitForSeconds(1f / m_FramesPerSecond);

        while(true)
		{
            m_SpriteRenderer.sprite = m_Sprites[(m_CurrentIndex++) % m_Sprites.Length];

            yield return wait;
		}
    }
}
