using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class AppMain : MonoBehaviour
{
    private void Awake()
    {
        AgoraManager.Instance.Init();
    }

    private void OnApplicationQuit()
    {
        AgoraManager.Instance.Dispose();
    }
}
