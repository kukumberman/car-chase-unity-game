using UnityEngine;

[CreateAssetMenu(fileName = "CarProperties", menuName = "SO/CarProperties")]
public sealed class CarProperties : ScriptableObject
{
    public float MoveSpeed;
    public float TurnSpeed;
}
