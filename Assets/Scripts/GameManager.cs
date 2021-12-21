using System.Collections;
using System.Collections.Generic;
using System;
using System.IO;
using UnityEngine;

[Serializable]
public class SaveData
{
	public int Money = 0;
	public List<string> OpenedCarsIds = new List<string>();
	public string SelectedCarId = "";
	public long LastTimeRewardedVideoWatched = 0;
}

public class GameManager : Singleton<GameManager>
{
	public event Action OnSaveLoaded = null;

	[SerializeField] private int m_MoneyStartAmount = 50;

    public CarItem SelectedCar = null;
    public CarDatabase CarDatabase = null;

	public Var<int> Money = new Var<int>();

	private SaveData m_SaveData = new SaveData();

	private bool m_IsLoaded = false;

	public bool IsLoaded => m_IsLoaded;

	public SaveData SaveData => m_SaveData;

	private const string LOCAL_SAVE_KEY = "SAVE_DATA.json";

	private void Start()
	{
		if (LoadSave())
		{
			Money.Value = m_SaveData.Money;
		}
		else
		{
			Money.Value = m_MoneyStartAmount;
			m_SaveData.OpenedCarsIds.Add(SelectedCar.Id);
			m_SaveData.SelectedCarId = SelectedCar.Id;
		}

		SelectedCar = CarDatabase.Items.Find(c => c.Id == m_SaveData.SelectedCarId) ?? CarDatabase.Items[0];

		OnSaveLoaded?.Invoke();

		m_IsLoaded = true;
	}

	public bool IsCarOpened(string id)
	{
		return m_SaveData.OpenedCarsIds.Contains(id);
	}

	public void SelectCar(CarItem car)
	{
		SelectedCar = car;
		m_SaveData.SelectedCarId = car.Id;
	}

	public void Save()
	{
		m_SaveData.Money = Money.Value;

		string json = JsonUtility.ToJson(m_SaveData, true);

#if UNITY_EDITOR
		string path = Path.Combine(Application.persistentDataPath, LOCAL_SAVE_KEY);
		File.WriteAllText(path, json);
#else
		PlayerPrefs.SetString(LOCAL_SAVE_KEY, json);
#endif
	}

	private bool LoadSave()
	{
#if UNITY_EDITOR
		
		string path = Path.Combine(Application.persistentDataPath, LOCAL_SAVE_KEY);
		if (File.Exists(path))
		{
			string json = File.ReadAllText(path);
			m_SaveData = JsonUtility.FromJson<SaveData>(json);
			return true;
		}
#else
		if (PlayerPrefs.HasKey(LOCAL_SAVE_KEY))
		{
			string json = PlayerPrefs.GetString(LOCAL_SAVE_KEY);
			m_SaveData = JsonUtility.FromJson<SaveData>(json);
			return true;
		}
#endif
		return false;
	}
}
