using System.Collections;
using System.Collections.Generic;
using CarChase.Enums;
using UnityEngine;
using UnityEngine.Audio;

namespace CarChase.Manager
{
    public sealed class AudioManager : MonoBehaviour
    {
        private const float kCrossFadeDurationInSeconds = 1;

        private const float kAudioMixerMutedValue = -80;
        private const float kAudioMixerDefaultValue = 0;

        private const string kAudioMasterVolumeName = "MasterVolume";

        [SerializeField] private AudioMixer _audioMixer;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioSource _audioFirst;
        [SerializeField] private AudioSource _audioSecond;

        [SerializeField] private List<AudioClip> _audioClips;

        [SerializeField] private AudioClip _audioBackgroundInMenu;
        [SerializeField] private AudioClip _audioBackgroundInGameplay;

        private Coroutine[] _coroutines = new Coroutine[2];

        public void PlayOneShot(AudioClip clip)
        {
            _audioSource.PlayOneShot(clip);
        }

        public void PlayOneShot(AudioSoundType type)
        {
            var clip = _audioClips.Find(clip =>
            {
                var index = clip.name.IndexOf("_");
                
                if (index == -1)
                {
                    return false;
                }

                var typeFromName = clip.name.Substring(0, index);

                if (typeFromName == type.ToString())
                {
                    return true;
                }

                return false;
            });
            
            if (clip != null)
            {
                PlayOneShot(clip);
            }
            else
            {
                Debug.LogWarning($"{type} not found");
            }
        }

        public void ToggleVolume(bool active)
        {
            var value = active ? kAudioMixerDefaultValue : kAudioMixerMutedValue;
            _audioMixer.SetFloat(kAudioMasterVolumeName, value);
        }

        public void EnterMenu()
        {
            _audioFirst.clip = _audioBackgroundInMenu;
            _audioSecond.clip = _audioBackgroundInGameplay;

            TryDisposeCoroutines();

            _coroutines[0] = StartCoroutine(FadeIn(_audioFirst, kCrossFadeDurationInSeconds));
            _coroutines[1] = StartCoroutine(FadeOut(_audioSecond, kCrossFadeDurationInSeconds));
        }

        public void EnterGameplay()
        {
            _audioFirst.clip = _audioBackgroundInMenu;
            _audioSecond.clip = _audioBackgroundInGameplay;

            TryDisposeCoroutines();

            _coroutines[0] = StartCoroutine(FadeOut(_audioFirst, kCrossFadeDurationInSeconds));
            _coroutines[1] = StartCoroutine(FadeIn(_audioSecond, kCrossFadeDurationInSeconds));
        }

        private void TryDisposeCoroutines()
        {
            foreach (var c in _coroutines)
            {
                if (c != null)
                {
                    StopCoroutine(c);
                }
            }
        }

        private static IEnumerator FadeOut(AudioSource audioSource, float duration)
        {
            float startVolume = audioSource.volume;

            while (audioSource.volume > 0)
            {
                audioSource.volume -=  1f / duration * Time.deltaTime;

                yield return null;
            }

            audioSource.Stop();
            audioSource.volume = startVolume;
        }

        private static IEnumerator FadeIn(AudioSource audioSource, float duration)
        {
            audioSource.volume = 0;
            audioSource.Play();

            while (audioSource.volume < 1.0f)
            {
                audioSource.volume +=  1f / duration * Time.deltaTime;

                yield return null;
            }

            audioSource.volume = 1f;
        }
    }
}
