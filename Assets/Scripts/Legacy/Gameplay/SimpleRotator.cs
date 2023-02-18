using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleRotator : MonoBehaviour
{
    [SerializeField] private Transform m_Target = null;
    [SerializeField] private int m_Speed = 10;

    private float m_ElapsedTime = 0;

    private void Update()
    {
        m_ElapsedTime += m_Speed * Time.deltaTime;

        m_Target.rotation = Quaternion.AngleAxis(m_ElapsedTime % 360, Vector3.forward);
    }
}
