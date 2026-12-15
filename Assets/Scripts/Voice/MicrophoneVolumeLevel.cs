using UnityEngine;
using UnityEngine.UI;

public class MicrophoneVolumeLevel : MonoBehaviour
{
    [SerializeField] private VoiceProcessor voiceProcessor;
    [SerializeField] private MicSensitivity sens;

    public Image bar; 

    public float Level;
    public float PeakVol;

    private float _rmsRaw, _peakRaw;
    private float _smooth;

    void Start()
    {
        voiceProcessor.OnFrameCaptured += OnFrame;
    }

    void OnDestroy()
    {
        if (voiceProcessor != null)
            voiceProcessor.OnFrameCaptured -= OnFrame;
    }

    private void OnFrame(short[] samples)
    {
        double sum = 0;
        float peak = 0;

        for (int i = 0; i < samples.Length; i++)
        {
            float s = Mathf.Abs(samples[i] / 32768f);
            sum += s * s;
            if (s > peak) peak = s;
        }

        _rmsRaw = Mathf.Sqrt((float)(sum / samples.Length));
        _peakRaw = peak;
    }

    void Update()
    {
        _smooth = Mathf.Lerp(_smooth, _rmsRaw, 10f * Time.unscaledDeltaTime);
        Level = _smooth;
        PeakVol = _peakRaw;

        bar.fillAmount = Mathf.Clamp01(Level * sens.Gain);
    }
}
