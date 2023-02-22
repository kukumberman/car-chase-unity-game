using UnityEngine;

/*
 * Reference https://roystan.net/articles/camera-shake.html
 */

namespace CarChase.Gameplay
{
    public sealed class CameraShake : MonoBehaviour
    {
        [SerializeField] private float m_ShakeDuration = 1;
        [SerializeField] private AnimationCurve m_SmoothCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        [SerializeField] private float m_Frequency = 1;
        [SerializeField] private Vector3 m_Amplitude = Vector3.zero;
        [SerializeField] private KeyCode m_DebugKey = KeyCode.S;

        private float m_Percentage01 = 0;

        private Vector3 m_Noise = Vector3.zero;

        private bool m_IsShaking = false;

        private float _duration;
        private float _frequency;
        private Vector3 _amplitude;

        private void Update()
        {
            if (m_IsShaking)
            {
                HandleShake();
            }

            if (Input.GetKeyDown(m_DebugKey) && Debug.isDebugBuild)
            {
                MakeShake();
            }
        }

        private void HandleShake()
        {
            float recoverySpeed = 1f / _duration;
            m_Percentage01 = Mathf.Clamp01(m_Percentage01 - recoverySpeed * Time.deltaTime);

            if (m_Percentage01 <= 0)
            {
                m_IsShaking = false;
            }

            float value = m_SmoothCurve.Evaluate(m_Percentage01);

            m_Noise.x = Mathf.PerlinNoise(1, Time.time * _frequency) * 2 - 1;
            m_Noise.y = Mathf.PerlinNoise(4, Time.time * _frequency) * 2 - 1;
            m_Noise.z = Mathf.PerlinNoise(6, Time.time * _frequency) * 2 - 1;

            m_Noise = Vector3.Scale(m_Noise, _amplitude) * value;

            Vector2 position = m_Noise;
            Quaternion rotation = Quaternion.AngleAxis(m_Noise.z, Vector3.forward);

            transform.localPosition = position;
            transform.rotation = rotation;
        }

        public void MakeShake()
        {
            MakeShake(m_ShakeDuration, m_Frequency, m_Amplitude);
        }

        public void MakeShake(float duration, float frequency, Vector3 amplitude)
        {
            _duration = duration;
            _frequency = frequency;
            _amplitude = amplitude;

            m_IsShaking = true;

            m_Percentage01 = 1;
        }
    }
}
