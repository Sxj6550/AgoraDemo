using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;

using Agora.Rtc;

using UnityEngine;

using static AgoraManager;

public class PlayAudioFile : MonoBehaviour
{

    string _appId = "06497aea22ec411abb74df85f6fe4c0a";

    Action Action;

    private void Start()
    {
        InitRtcEngine();
        Action += () =>
        {
            int res = RtcEngine.SetAudioMixingPlaybackSpeed(200);
            Debug.LogWarning("Action" + res);
        };
    }

    public IRtcEngine RtcEngine;
    private void InitRtcEngine()
    {
        RtcEngine = Agora.Rtc.RtcEngine.CreateAgoraRtcEngine();
        RtcEngineContext context = new RtcEngineContext();
        context.appId = _appId;
        context.channelProfile = CHANNEL_PROFILE_TYPE.CHANNEL_PROFILE_LIVE_BROADCASTING;
        context.audioScenario = AUDIO_SCENARIO_TYPE.AUDIO_SCENARIO_DEFAULT;
        context.areaCode = AREA_CODE.AREA_CODE_CN;
        RtcEngine.Initialize(context);

        AudioPlayerHandle handler = new AudioPlayerHandle(this);
        RtcEngine.InitEventHandler(handler);

        RtcEngine.EnableAudio();
        Debug.LogWarning("AgoraManager.InitRtcEngine");
    }

    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.Q))
        {
            StartAudioMixing();
        }
        if (Input.GetKeyUp(KeyCode.W))
        {
            PauseAudioMixing();
        }
        if (Input.GetKeyUp(KeyCode.E))
        {
            ResumeAudioMixing();
        }
        if (Input.GetKeyUp(KeyCode.R))
        {
            StopAudioMixing();

        }
    }

    private void StartAudioMixing()
    {
        int res = RtcEngine.StartAudioMixing("G:/Download/FDMDownload/vad_example.wav", true, 1, 5000);
    }

    private void PauseAudioMixing()
    {
        RtcEngine.PauseAudioMixing();
    }

    private void ResumeAudioMixing()
    {
        RtcEngine.ResumeAudioMixing();
    }

    private void StopAudioMixing()
    {
        int res = RtcEngine.StopAudioMixing();
    }

    internal class AudioPlayerHandle : IRtcEngineEventHandler
    {
        PlayAudioFile _playAudioFile;
        public AudioPlayerHandle(PlayAudioFile playAudioFile)
        {
            _playAudioFile = playAudioFile;
        }
        public override void OnAudioMixingStateChanged(AUDIO_MIXING_STATE_TYPE state, AUDIO_MIXING_REASON_TYPE reason)
        {
            Debug.LogWarning($"OnRemoteAudioStateChanged--state={state},reason={reason}");
            switch (state)
            {
                case AUDIO_MIXING_STATE_TYPE.AUDIO_MIXING_STATE_PLAYING:
                    _playAudioFile?.Action?.Invoke();
                    break;
                case AUDIO_MIXING_STATE_TYPE.AUDIO_MIXING_STATE_PAUSED:
                    break;
                case AUDIO_MIXING_STATE_TYPE.AUDIO_MIXING_STATE_STOPPED:
                    break;
                case AUDIO_MIXING_STATE_TYPE.AUDIO_MIXING_STATE_FAILED:
                    break;
                default:
                    break;
            }
        }
    }
}
