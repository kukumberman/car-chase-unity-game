using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class BootSceneHandler : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern bool IntegrityCheckEx();

    [SerializeField] private int m_SceneIndex = 1;

    private void Start()
    {
        if (IntegrityCheck())
        {
            SceneNavigator.Load(m_SceneIndex);
        }
        else
        {
            // do smth to unfair player
            Application.OpenURL("https://www.youtube.com/watch?v=dQw4w9WgXcQ");
        }
    }

    private bool IntegrityCheck()
    {
#if UNITY_EDITOR
        return true;
#elif UNITY_WEBGL
        return IntegrityCheckEx();
#else
        return true;
#endif
    }
}
