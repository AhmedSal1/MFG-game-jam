using UnityEngine;
using UnityEngine.UI;

public class MicSensitivity : MonoBehaviour
{
    [SerializeField] private VoiceProcessor voiceProcessor;
    [SerializeField] private Slider slider;

    private const string PrefKey = "MicSensitivity";
    private float _baseThreshold;
    public float Gain = 1f;

    void Start()
    {
        _baseThreshold = voiceProcessor.Threshold;

        float saved = PlayerPrefs.GetFloat(PrefKey, 0.5f);
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.SetValueWithoutNotify(saved);
        slider.onValueChanged.AddListener(SetSensitivity);
        SetSensitivity(saved);
    }

    void OnDestroy()
    {
        slider.onValueChanged.RemoveListener(SetSensitivity);
    }

    public void SetSensitivity(float value)
    {
        Gain = Mathf.Pow(8f, value * 2f - 1f);
        voiceProcessor.Threshold = _baseThreshold / Gain;
        PlayerPrefs.SetFloat(PrefKey, value);
    }
}