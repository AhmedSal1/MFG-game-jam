using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MicDropdown : MonoBehaviour
{
    public TMP_Dropdown dropdown;
    public VoiceProcessor voiceProcessor;

    void Start()
    {
        dropdown.ClearOptions();
        dropdown.AddOptions(voiceProcessor.Devices.ToList());
        dropdown.SetValueWithoutNotify(voiceProcessor.CurrentDeviceIndex);
        dropdown.onValueChanged.AddListener(i => StartCoroutine(SwitchMic(i)));
    }

    IEnumerator SwitchMic(int index)
    {
        dropdown.interactable = false;

        bool wasRecording = voiceProcessor.IsRecording;
        int sampleRate = voiceProcessor.SampleRate;
        int frameLength = voiceProcessor.FrameLength;

        voiceProcessor.StopRecording();
        yield return new WaitForSecondsRealtime(0.1f);

        voiceProcessor.ChangeDevice(index);

        if (wasRecording)
            voiceProcessor.StartRecording(sampleRate, frameLength);

        dropdown.interactable = true;
    }
}