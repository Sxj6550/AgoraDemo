using System;

using Newtonsoft.Json;

using UnityEngine;

using UnityWebSocket;

using Utils;

public class AgoraTokenUtils : Singleton<AgoraTokenUtils>
{
    WebSocket _client;
    string _url = "ws://127.0.0.1:23575";

    public Action<string> UpdateToken;
    public Action<string> EchoTest;

    protected override void OnInit()
    {
        _client = new WebSocket(_url);
        _client.OnOpen += OnOpen;
        _client.OnClose += OnClose;
        _client.OnError += OnError;
        _client.OnMessage += OnMessage;
        _client.ConnectAsync();
    }

    public void Close()
    {
        _client.CloseAsync();
    }


    private void OnMessage(object sender, MessageEventArgs e)
    {
        Debug.Log(e.Data);
        var rsp = JsonConvert.DeserializeObject<AgoraTokenRsp>(e.Data);

        switch (rsp.cmd)
        {
            case AgoraCmd.BuildToken2Uid:
                UpdateToken?.Invoke(rsp.token);
                break;
            case AgoraCmd.BuildToken2Account:
                UpdateToken?.Invoke(rsp.token);
                break;
            case AgoraCmd.EchoTest:
                EchoTest?.Invoke(rsp.token);
                return;
        }
    }


    private void OnOpen(object sender, OpenEventArgs e)
    {
        WebSocket socket = (WebSocket)sender;
        Debug.Log("OnOpen");
        Debug.Log(sender);

    }

    private void OnClose(object sender, CloseEventArgs e)
    {
        Debug.Log($"OnClose,{e.StatusCode},{e.WasClean},{e.Reason}");
        //if (e.StatusCode != CloseStatusCode.Normal || e.StatusCode != CloseStatusCode.Away)
        //{
        //    Reconnection();

        //    Debug.Log("OnClose,Reconnection");
        //}
    }

    private void OnError(object sender, ErrorEventArgs e)
    {

        Debug.Log($"OnError,{e.Message}");

    }

    private void Reconnection()
    {
        _client.ConnectAsync();
    }

    public void SendAgoraTokenRequest(uint uid)
    {
        AgoraTokenReq req = new AgoraTokenReq();
        req.cmd = AgoraCmd.BuildToken2Uid;
        req.uid = uid;
        if (_client.ReadyState != WebSocketState.Open)
        {
            Reconnection();
        }
        string json = JsonConvert.SerializeObject(req);
        _client.SendAsync(json);
    }

    public void SendAgoraEchoTest()
    {
        AgoraTokenReq req = new AgoraTokenReq();
        req.cmd = AgoraCmd.EchoTest;
        string json = JsonConvert.SerializeObject(req);
        _client.SendAsync(json);
    }
}
