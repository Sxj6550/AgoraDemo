using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Newtonsoft.Json;

using UnityEngine;

public static class AgoraCmd
{
    public const int BuildToken2Uid = 1;
    public const int BuildToken2Account = 2;
    public const int EchoTest = 3;
}

public class AgoraTokenReq
{
    public int cmd { get; set; }
    public uint uid { get; set; }
    public string account { get; set; } = "";
}

public class AgoraTokenRsp
{
    public int cmd { get; set; }
    public string token { get; set; } = "";
    public bool success { get; set; }
}
public static class AgoraConfig
{
    internal class AgoraConfigInfo
    {
        public string appId;
    }

    private static AgoraConfigInfo info;
    public static string _appId { get { return info.appId; } }

    public static void LoadConfig()
    {
        string json = File.ReadAllText(Application.streamingAssetsPath + "/config.json");
        info = JsonConvert.DeserializeObject<AgoraConfigInfo>(json);
    }
}
