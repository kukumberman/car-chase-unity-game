using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public CarItem SelectedCar = null;

    public CarDatabase CarDatabase = null;

	private void Start()
	{
		// todo: selected from save
	}
}
