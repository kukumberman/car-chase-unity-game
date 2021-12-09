using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] private GameObject m_Prefab = null;
    [SerializeField] private bool m_WaitAtBeginning = false;
    [SerializeField] private float m_WaitDelay = 1;

    private PlayerCar m_Player = null;
    private Camera m_Camera = null;

	private void Awake()
	{
        m_Player = FindObjectOfType<PlayerCar>();
        m_Camera = Camera.main;
	}

	private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
	{
        var wait = new WaitForSeconds(m_WaitDelay);

        if (m_WaitAtBeginning)
		{
            yield return wait;
		}

        while (true)
		{
            Vector3 pos = RandomizedPosition();
            Instantiate(m_Prefab, pos, Quaternion.identity);

            yield return wait;
		}
	}

    private Vector3 RandomizedPosition()
	{
        Vector2 cameraSize = Vector2.zero;
        cameraSize.y = m_Camera.orthographicSize * 2;
        cameraSize.x = m_Camera.aspect * cameraSize.y;

        float radius = Mathf.Max(cameraSize.x * 0.5f, cameraSize.y * 0.5f);

        int segmentCount = 8;
        int sideIndex = Random.Range(0, segmentCount) + 1;
        float angle = 360f / segmentCount * sideIndex;
        
        Vector3 pos = Vector3.zero;
        pos.x = Mathf.Sin(angle * Mathf.Deg2Rad) * radius;
        pos.y = Mathf.Cos(angle * Mathf.Deg2Rad) * radius;

        pos += m_Player.transform.position;

        return pos;
    }
}
