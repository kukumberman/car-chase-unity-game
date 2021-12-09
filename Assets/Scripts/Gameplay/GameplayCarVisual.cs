using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameplayCarVisual : MonoBehaviour
{
    [SerializeField] private Transform m_TrailLeft = null;
    [SerializeField] private Transform m_TrailRight = null;

    [SerializeField] private GameObject m_CurrentCar = null;

    private void Start()
    {
        CarItem car = GameManager.Instance.SelectedCar;

        if (m_CurrentCar)
		{
            Destroy(m_CurrentCar);

		}

        m_CurrentCar = Instantiate(car.Prefab, transform);

        m_TrailLeft.localPosition = new Vector2(-car.TrailPosition.x, car.TrailPosition.y);
        m_TrailRight.localPosition = car.TrailPosition;
    }
}
