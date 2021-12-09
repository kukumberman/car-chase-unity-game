using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="[Car Database]", menuName ="SO/Car Database")]
public class CarDatabase : ScriptableObject
{
	public List<CarItem> Items = new List<CarItem>();
}
