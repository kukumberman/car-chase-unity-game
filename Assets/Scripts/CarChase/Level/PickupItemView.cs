using CarChase.Enums;
using UnityEngine;

namespace CarChase.Level
{
    public sealed class PickableItemController
    {
        public readonly PickupItemView View;

        public float ElapsedTimeOutsideScreen;

        public PickableItemController(PickupItemView view)
        {
            View = view;
        }

        public void Dispose()
        {
            Object.Destroy(View.gameObject);
        }
    }
    
    public sealed class PickupItemView : MonoBehaviour
    {
        [SerializeField]
        public PickupItemType ItemType;
    }
}
