using CarChase.Enums;
using CarChase.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace CarChase.UI
{
    //test Dima
    //im lazy to add method call to play sound in each mediator
    public sealed class ButtonWithClickSound : MonoBehaviour
    {
        private Button _btn;
        private AudioManager _audioManager;

        private void Awake()
        {
            _btn = GetComponent<Button>();
            _audioManager = FindObjectOfType<AudioManager>();
        }

        private void OnEnable()
        {
            _btn.onClick.AddListener(ButtonClickHandler);
        }

        private void OnDisable()
        {
            _btn.onClick.RemoveListener(ButtonClickHandler);
        }

        private void ButtonClickHandler()
        {
            _audioManager.PlayOneShot(AudioSoundType.ButtonClickGeneric);
        }
    }
}
