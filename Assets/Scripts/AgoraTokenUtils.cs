using System;

using UnityEngine;

using UnityWebSocket;

using Utils;

public class AgoraTokenUtils : Singleton<AgoraTokenUtils>
{
    private const string TOKEN_TIPS = "token";

    WebSocket _client;
    string _url = "ws://127.0.0.1:23575";

    public Action<string> UpdateToken;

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
        string rsp = e.Data;
        string[] args = rsp.Split('@');
        if (args[0] == TOKEN_TIPS)
        {
            UpdateToken?.Invoke(args[1]);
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
        string req = $"{uid}=*";
        if (_client.ReadyState != WebSocketState.Open)
        {
            Reconnection();
        }
        _client.SendAsync(req);
    }
}
