using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;

public class MicDropdown : MonoBehaviour
{
    public TMP_Dropdown dropdown;
    public VoiceProcessor voiceProcessor;

    void Start()
    {
        dropdown.ClearOptions();
        dropdown.AddOptions(voiceProcessor.Devices.ToList());

        int savedIndex = PlayerPrefs.GetInt("MicIndex", 0);
        savedIndex = Mathf.Clamp(savedIndex,0,voiceProcessor.Devices.Count - 1);
        dropdown.SetValueWithoutNotify(savedIndex);
        dropdown.onValueChanged.AddListener(i => StartCoroutine(SwitchMic(i)));
        StartCoroutine(SwitchMic(savedIndex));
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

        PlayerPrefs.SetInt("MicIndex", index);
        PlayerPrefs.Save();

        if (wasRecording)
            voiceProcessor.StartRecording(sampleRate, frameLength);

        dropdown.interactable = true;
    }
}
