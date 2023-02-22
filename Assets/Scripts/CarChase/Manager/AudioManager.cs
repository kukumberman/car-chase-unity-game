using System.Collections.Generic;
using CarChase.Enums;
using UnityEngine;
using UnityEngine.Audio;

namespace CarChase.Manager
{
    public sealed class AudioManager : MonoBehaviour
    {
        private const float kAudioMixerMutedValue = -80;
        private const float kAudioMixerDefaultValue = 0;

        private const string kAudioMasterVolumeName = "MasterVolume";

        [SerializeField] private AudioMixer _audioMixer;
        [SerializeField] private AudioSource _audioSource;

        [SerializeField] private List<AudioClip> _audioClips;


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
    }
}
