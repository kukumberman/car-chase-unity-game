using Legacy;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarVFX : MonoBehaviour
{
    [SerializeField] private float m_DestroyDelay = 1f;
    [SerializeField] private GameObject m_ExplosionPrefab = null;
    [SerializeField] private ParticleSystem m_FireParticle = null;

    private CarController m_Car = null;

    private void Awake()
    {
        m_Car = GetComponent<CarController>();

        m_FireParticle.Stop();
    }

    private void OnEnable()
    {
        m_Car.CurrentHealth.OnValueChanged += Car_CurrentHealth_OnValueChanged;
    }

    private void OnDisable()
    {
        m_Car.CurrentHealth.OnValueChanged -= Car_CurrentHealth_OnValueChanged;
    }

    private void Car_CurrentHealth_OnValueChanged()
    {
        int hp = m_Car.CurrentHealth.Value;

        if (hp == 0)
        {
            OnDeath();
        }
        else if (hp == 1)
        {
            m_FireParticle.Play();
        }
    }

    private void OnDeath()
    {
        // randomize angle?
        // if player then bigger size?

        if (m_ExplosionPrefab)
        {
            GameObject explosion = Instantiate(m_ExplosionPrefab, transform.position, Quaternion.identity);
            Destroy(explosion, m_DestroyDelay);
        }
        else
        {
            Debug.LogWarning("m_ExplosionPrefab is not assigned!");
        }
    }
}
