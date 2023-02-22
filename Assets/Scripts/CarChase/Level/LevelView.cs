using CarChase.Gameplay;
using UnityEngine;

namespace CarChase.Level
{
    public sealed class LevelView : MonoBehaviour
    {
        [SerializeField]
        public GameObject CarsContainer;

        [SerializeField]
        private SpriteRenderer[] _cars;

        [Header("Gameplay")]

        [SerializeField]
        public Transform StartPoint;

        [SerializeField]
        public CarView PlayerCarPrefab;

        [SerializeField]
        public CarView EnemyCarPrefab;

        [SerializeField]
        public CameraController CameraController;

        [SerializeField]
        public CameraShake CameraShake;

        [SerializeField]
        public AudioSource AudioPoliceSiren;

        public void UpdateCars(Sprite[] sprites)
        {
            for (int i = 0; i < _cars.Length; i++)
            {
                _cars[i].sprite = sprites[i];
            }
        }
    }
}
