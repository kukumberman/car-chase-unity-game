using CarChase.Enums;
using UnityEngine;

namespace CarChase
{
    public sealed class CarChaseStartBehaviour : MonoBehaviour
    {
        [SerializeField] public TextAsset Config;
        [SerializeField] public bool OverrideInitialState;
        [SerializeField] public StateType InitialState;
    }
}
