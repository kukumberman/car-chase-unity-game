using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CarSpriteRandomizer : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] m_SpriteRenderers = null;

    private void Start()
    {
        int[] indexes = Enumerable.Range(0, GameManager.Instance.CarDatabase.Items.Count).ToArray();
        Shuffle(indexes);

		for (int i = 0; i < m_SpriteRenderers.Length; i++)
		{
            int index = indexes[i];
            m_SpriteRenderers[i].sprite = GameManager.Instance.CarDatabase.Items[index].Sprite;
		}
    }

    public static void Shuffle<T>(IList<T> array)
    {
        for (int i = array.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (array[i], array[j]) = (array[j], array[i]);
        }
        //return array;
    }
}
