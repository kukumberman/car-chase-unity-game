using UnityEngine;

public sealed class MonoBehaviourDelayedSelfDestroy : MonoBehaviour
{
    [SerializeField] private float _delayInSeconds = 1;
    
    private void Start()
    {
        Destroy(gameObject, _delayInSeconds);
    }
}
