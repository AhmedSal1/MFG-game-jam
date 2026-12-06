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
        voiceProcessor.StopRecording();
        yield return null;
        yield return new WaitForSeconds(0.1f);

        voiceProcessor.ChangeDevice(index);
        voiceProcessor.StartRecording(16000, 256, false);
    }
}