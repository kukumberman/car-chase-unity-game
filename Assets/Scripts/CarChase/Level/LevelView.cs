using UnityEngine;

namespace CarChase.Level
{
    public sealed class LevelView : MonoBehaviour
    {
        [SerializeField]
        public GameObject CarsContainer;

        [SerializeField]
        private SpriteRenderer[] _cars;

        public void UpdateCars(Sprite[] sprites)
        {
            for (int i = 0; i < _cars.Length; i++)
            {
                _cars[i].sprite = sprites[i];
            }
        }
    }
}
