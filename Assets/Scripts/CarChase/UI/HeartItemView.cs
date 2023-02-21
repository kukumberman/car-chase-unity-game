using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CarChase.UI
{
    public sealed class HeartItemView : MonoBehaviour
    {
        [SerializeField] private Image _imgHeart;

        public void UpdateVisual(bool active)
        {
            _imgHeart.color = active ? Color.white : Color.black;
        }
    }
}