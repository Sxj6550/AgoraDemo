using System;
using System.Threading;

using Agora.Rtc;

using UnityEngine;

using UnityWebSocket;

using Utils;

public class AgoraManager : Singleton<AgoraManager>
{


    public IRtcEngine RtcEngine;
    public string _token = "";
    public string _channelName;

    public CONNECTION_STATE_TYPE _state = CONNECTION_STATE_TYPE.CONNECTION_STATE_DISCONNECTED;

    public uint _uid = 2;


    public Action<uint, bool> OnUserMute;

    protected override void OnInit()
    {
        AgoraTokenUtils.Instance.Init();
        AgoraTokenUtils.Instance.UpdateToken += RenewOrJoinToken;
        AgoraTokenUtils.Instance.EchoTest += OnEchoTest;
        InitRtcEngine();
    }


    private void InitRtcEngine()
    {
        RtcEngine = Agora.Rtc.RtcEngine.CreateAgoraRtcEngine();
        RtcEngineContext context = new RtcEngineContext();
        context.appId = AgoraConfig._appId;
        context.channelProfile = CHANNEL_PROFILE_TYPE.CHANNEL_PROFILE_LIVE_BROADCASTING;
        context.audioScenario = AUDIO_SCENARIO_TYPE.AUDIO_SCENARIO_DEFAULT;
        context.areaCode = AREA_CODE.AREA_CODE_CN;
        RtcEngine.Initialize(context);

        UserAudioEventHandler handler = new UserAudioEventHandler();
        RtcEngine.InitEventHandler(handler);

        RtcEngine.EnableAudio();
        RtcEngine.EnableLocalAudio(false);
        Debug.Log("AgoraManager.InitRtcEngine");
    }

    public void Dispose()
    {
        AgoraTokenUtils.Instance.Close();
        Debug.LogWarning("AgoraManager.Dispose");
        RtcEngine.DisableAudio();
        RtcEngine.Dispose();
    }

    public void RenewOrJoinToken(string token)
    {
        _token = token;
        if (_state == CONNECTION_STATE_TYPE.CONNECTION_STATE_DISCONNECTED || _state == CONNECTION_STATE_TYPE.CONNECTION_STATE_FAILED)
        {
            JoinChannel();
            return;
        }

        UpdateToken();
    }

    public void UpdateToken()
    {
        RtcEngine.RenewToken(_token);
    }

    public void JoinChannel(string channelName)
    {
        if (string.IsNullOrEmpty(channelName)) return;

        _channelName = channelName;
        if (_token.Length == 0)
        {
            AgoraTokenUtils.Instance.SendAgoraTokenRequest(_uid);
            return;
        }
        JoinChannel();
    }

    private void JoinChannel()
    {

        ChannelMediaOptions options = new ChannelMediaOptions();
        // 发布麦克风采集的音频流
        options.publishMicrophoneTrack.SetValue(true);
        // 自动订阅所有音频流
        options.autoSubscribeAudio.SetValue(true);
        // 将频道场景设为直播
        options.channelProfile.SetValue(CHANNEL_PROFILE_TYPE.CHANNEL_PROFILE_LIVE_BROADCASTING);
        // 将用户角色设为主播
        options.clientRoleType.SetValue(CLIENT_ROLE_TYPE.CLIENT_ROLE_BROADCASTER);
        RtcEngine.JoinChannel(_token, _channelName, _uid, options);
    }

    public void LeaveChannel()
    {
        //RtcEngine.DisableAudio();
        EnableLocalAudio(false);
        RtcEngine.LeaveChannel();
    }

    public void EnableLocalAudio(bool enable)
    {
        RtcEngine.EnableLocalAudio(enable);
    }

    /// <summary>
    /// 调节总音量（0-400，100是原始音量（默认））
    /// </summary>
    public void AdjustPlaybackSignalVolume(int volume)
    {
        RtcEngine.AdjustPlaybackSignalVolume(volume);
    }


    /// <summary>
    /// 调节单用户音量（0-400，100是原始音量（默认））
    /// </summary>
    public void AdjustUserPlaybackSignalVolume(uint uid, int volume)
    {
        RtcEngine.AdjustUserPlaybackSignalVolume(uid, volume);
    }

    public void StartEchoTest()
    {
        AgoraTokenUtils.Instance.SendAgoraEchoTest();
    }

    private void OnEchoTest(string token)
    {
        EchoTestConfiguration cfg = new EchoTestConfiguration()
        {
            token = token,
            channelId = "echo_test_channel",
            enableAudio = true,
            enableVideo = false,
            intervalInSeconds = 2,
        };
        int res = RtcEngine.StartEchoTest(cfg);
        Debug.Log(res);
    }

    public int StopEchoTest()
    {
        return RtcEngine.StopEchoTest();
    }

    internal class UserAudioEventHandler : IRtcEngineEventHandler
    {

        internal UserAudioEventHandler()
        {
            //_helloVideoTokenAgora = helloVideoTokenAgora;
        }

        public override void OnError(int err, string msg)
        {
            Debug.Log("OnError");
            //_helloVideoTokenAgora.Log.UpdateLog(string.Format("OnError err: {0}, msg: {1}", err, msg));
        }

        public override void OnJoinChannelSuccess(RtcConnection connection, int elapsed)
        {
            //int build = 0;
            //_helloVideoTokenAgora.Log.UpdateLog(string.Format("sdk version: ${0}",
            //    _helloVideoTokenAgora.RtcEngine.GetVersion(ref build)));
            //_helloVideoTokenAgora.Log.UpdateLog(
            //    string.Format("OnJoinChannelSuccess channelName: {0}, uid: {1}, elapsed: {2}",
            //        connection.channelId, connection.localUid, elapsed));
            //_helloVideoTokenAgora.Log.UpdateLog(string.Format("New Token: {0}",
            //    JoinChannelVideoToken._channelToken));
            //// HelperClass.FetchToken(tokenBase, channelName, 0, this.RenewOrJoinToken);
            //JoinChannelVideoToken.MakeVideoView(0);
            Debug.Log("OnJoinChannelSuccess");
        }

        public override void OnRejoinChannelSuccess(RtcConnection connection, int elapsed)
        {
            //_helloVideoTokenAgora.Log.UpdateLog("OnRejoinChannelSuccess");
            Debug.Log("OnRejoinChannelSuccess");
        }

        public override void OnLeaveChannel(RtcConnection connection, RtcStats stats)
        {
            //_helloVideoTokenAgora.Log.UpdateLog("OnLeaveChannel");
            //JoinChannelVideoToken.DestroyVideoView(0);
            Debug.Log("OnLeaveChannel");
        }

        public override void OnClientRoleChanged(RtcConnection connection, CLIENT_ROLE_TYPE oldRole,
            CLIENT_ROLE_TYPE newRole, ClientRoleOptions newRoleOptions)
        {
            //_helloVideoTokenAgora.Log.UpdateLog("OnClientRoleChanged");
            Debug.Log("OnClientRoleChanged");
        }

        public override void OnUserJoined(RtcConnection connection, uint uid, int elapsed)
        {
            //_helloVideoTokenAgora.Log.UpdateLog(string.Format("OnUserJoined uid: ${0} elapsed: ${1}", uid,
            //    elapsed));
            //JoinChannelVideoToken.MakeVideoView(uid, _helloVideoTokenAgora.GetChannelName());
            Debug.Log("OnUserJoined");
        }

        public override void OnUserOffline(RtcConnection connection, uint uid, USER_OFFLINE_REASON_TYPE reason)
        {
            //_helloVideoTokenAgora.Log.UpdateLog(string.Format("OnUserOffLine uid: ${0}, reason: ${1}", uid,
            //    (int)reason));
            //JoinChannelVideoToken.DestroyVideoView(uid);
            Debug.Log("OnUserOffline");
        }

        public override void OnTokenPrivilegeWillExpire(RtcConnection connection, string token)
        {
            //_helloVideoTokenAgora.StartCoroutine(HelperClass.FetchToken(JoinChannelVideoToken._tokenBase,
            //    _helloVideoTokenAgora.GetChannelName(), 0, _helloVideoTokenAgora.RenewOrJoinToken));
            Debug.Log("OnTokenPrivilegeWillExpire");
            AgoraTokenUtils.Instance.SendAgoraTokenRequest(AgoraManager.Instance._uid);
        }

        public override void OnConnectionStateChanged(RtcConnection connection, CONNECTION_STATE_TYPE state,
            CONNECTION_CHANGED_REASON_TYPE reason)
        {
            Debug.Log($"OnConnectionStateChanged state = {state}");
            AgoraManager.Instance._state = state;
            if (state == CONNECTION_STATE_TYPE.CONNECTION_STATE_FAILED && reason == CONNECTION_CHANGED_REASON_TYPE.CONNECTION_CHANGED_TOKEN_EXPIRED)
            {
                AgoraManager.Instance.LeaveChannel();
                AgoraTokenUtils.Instance.SendAgoraTokenRequest(AgoraManager.Instance._uid);
            }
        }

        public override void OnConnectionLost(RtcConnection connection)
        {
            //_helloVideoTokenAgora.Log.UpdateLog(string.Format("OnConnectionLost "));
            Debug.Log("OnConnectionLost");
        }

        public override void OnUserMuteAudio(RtcConnection connection, uint remoteUid, bool muted)
        {
            AgoraManager.Instance.OnUserMute?.Invoke(remoteUid, muted);
            Debug.LogWarning($"OnUserMuteAudio--uid={remoteUid},muted={muted}");
        }

        public override void OnLocalAudioStateChanged(RtcConnection connection, LOCAL_AUDIO_STREAM_STATE state, LOCAL_AUDIO_STREAM_REASON reason)
        {
            Debug.LogWarning($"OnLocalAudioStateChanged--state={state},reason={reason}");
        }
        public override void OnRemoteAudioStateChanged(RtcConnection connection, uint remoteUid, REMOTE_AUDIO_STATE state, REMOTE_AUDIO_STATE_REASON reason, int elapsed)
        {
            Debug.LogWarning($"OnRemoteAudioStateChanged--uid={remoteUid},state={state},reason={reason}");
        }

        public override void OnAudioMixingStateChanged(AUDIO_MIXING_STATE_TYPE state, AUDIO_MIXING_REASON_TYPE reason)
        {
            Debug.LogWarning($"OnRemoteAudioStateChanged--state={state},reason={reason}");
        }

        public override void OnRequestToken(RtcConnection connection)
        {
            AgoraManager.Instance.LeaveChannel();
            AgoraTokenUtils.Instance.SendAgoraTokenRequest(AgoraManager.Instance._uid);
        }
    }

}
