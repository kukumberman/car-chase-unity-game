using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Legacy
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Transform m_Target = null;

        private void LateUpdate()
        {
            transform.position = m_Target.position;
        }
    }
}