using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

public class AgoraAudioTest : MonoBehaviour
{
    Button btn_echoTest;
    Button btn_joinChannel;
    Button btn_leaveChannel;
    Button btn_mute;
    InputField ipf_channel;

    bool mute = false;
    bool echoTesting = false;

    void Start()
    {
        btn_echoTest = this.transform.Find("btn_echoTest").GetComponent<Button>();
        btn_joinChannel = this.transform.Find("btn_joinChannel").GetComponent<Button>();
        btn_leaveChannel = this.transform.Find("btn_leaveChannel").GetComponent<Button>();
        btn_mute = this.transform.Find("btn_mute").GetComponent<Button>();
        ipf_channel = this.transform.Find("ipf_channel").GetComponent<InputField>();

        btn_echoTest.onClick.AddListener(OnClickEchoTest);
        btn_joinChannel.onClick.AddListener(OnClickJoinChannel);
        btn_leaveChannel.onClick.AddListener(OnClickLeaveChannel);
        btn_mute.onClick.AddListener(OnClickMute);
    }

    private void OnClickMute()
    {
        mute = !mute;
        AgoraManager.Instance.EnableLocalAudio(mute);
    }

    private void OnClickLeaveChannel()
    {
        AgoraManager.Instance.LeaveChannel();
    }

    private void OnClickJoinChannel()
    {
        string channel = ipf_channel.text;
        if (string.IsNullOrEmpty(channel)) return;
        AgoraManager.Instance.JoinChannel(channel);
    }

    private void OnClickEchoTest()
    {
        echoTesting = !echoTesting;
        if (echoTesting) AgoraManager.Instance.StartEchoTest();
        else AgoraManager.Instance.StopEchoTest();
    }
}
