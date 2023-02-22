using CarChase.Gameplay;
using UnityEngine;

namespace CarChase.Level
{
    public sealed class LevelView : MonoBehaviour
    {
        [Header("Menu")]

        [SerializeField]
        public GameObject CarsContainer;

        [SerializeField]
        private SpriteRenderer[] _cars;

        [Header("Gameplay")]

        [SerializeField]
        public Transform StartPoint;

        [Header("Prefabs")]
        
        [SerializeField]
        public CarView PlayerCarPrefab;

        [SerializeField]
        public CarView EnemyCarPrefab;

        [SerializeField]
        public GameObject ExplosionPrefab;

        [SerializeField]
        public PickupItemView PickableCoin;

        [Header("Camera")]
        [SerializeField]
        public CameraController CameraController;

        [SerializeField]
        public CameraShake CameraShake;

        [Header("Audio")]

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
