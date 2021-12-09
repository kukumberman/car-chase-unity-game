using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "[Car Item]", menuName ="SO/Car Item")]

public class CarItem : ScriptableObject
{
    public string Id;
    public int Price;
    public int Health;
    public Sprite Sprite;
    public GameObject Prefab;
    public Vector3 TrailPosition;
}
