using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoliceSpawner : MonoBehaviour
{
    [SerializeField] private bool m_IsSpawnEnabled = true;
    [SerializeField] private GameObject m_Prefab = null;
    [SerializeField] private bool m_WaitAtBeginning = false;
    [SerializeField] private float m_WaitDelay = 1;

    private PlayerCar m_Player = null;
    private Camera m_Camera = null;

    private int m_CarLimit = 3;

    private void Awake()
    {
        m_Player = FindObjectOfType<PlayerCar>();
        m_Camera = Camera.main;
    }

	private void OnEnable()
	{
		m_Player.CurrentHealth.OnValueChanged += CurrentHealth_OnValueChanged;
	}

	private void OnDisable()
	{
		m_Player.CurrentHealth.OnValueChanged -= CurrentHealth_OnValueChanged;
    }

    private void CurrentHealth_OnValueChanged()
	{
        if (m_Player.CurrentHealth.Value == 0)
		{
            m_IsSpawnEnabled = false;
        }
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
            if (m_IsSpawnEnabled)
			{
                SpawnCar();
			}
            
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

    private void SpawnCar()
	{
        bool shouldSpawn = FindObjectsOfType<EnemyCar>().Length < m_CarLimit;

        if (shouldSpawn)
        {
            Vector3 pos = RandomizedPosition();
            Instantiate(m_Prefab, pos, Quaternion.identity);
        }
    }
}
