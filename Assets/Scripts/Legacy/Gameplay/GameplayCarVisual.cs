using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameplayCarVisual : MonoBehaviour
{
    [SerializeField] private GameObject m_CurrentCar = null;

	private void Start()
	{
		if (GameManager.Instance.IsLoaded)
		{
			UpdateCar();
		}
	}

	private void OnEnable()
	{
		GameManager.Instance.OnSaveLoaded += Instance_OnSaveLoaded;
	}

	private void OnDisable()
	{
		GameManager.Instance.OnSaveLoaded -= Instance_OnSaveLoaded;
	}

	private void Instance_OnSaveLoaded()
	{
		UpdateCar();
	}

	private void UpdateCar()
	{
		CarItem car = GameManager.Instance.SelectedCar;

		if (m_CurrentCar)
		{
			Destroy(m_CurrentCar);
		}

		m_CurrentCar = Instantiate(car.Prefab, transform);
	}
}
