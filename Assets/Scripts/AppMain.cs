using System.Collections;
using System.Collections.Generic;

using Newtonsoft.Json;

using UnityEngine;


public class AppMain : MonoBehaviour
{
    private void Awake()
    {
        AgoraConfig.LoadConfig();
        AgoraManager.Instance.Init();
    }

    private void OnApplicationQuit()
    {
        AgoraManager.Instance.Dispose();
    }
}
