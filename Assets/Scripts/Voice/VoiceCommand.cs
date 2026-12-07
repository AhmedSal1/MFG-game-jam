using System;
using UnityEngine;

public class VoiceCommand : MonoBehaviour
{
    [SerializeField] private VoskSpeechToText vosk;
    [SerializeField] private MicrophoneVolumeLevel micLevel;

    public event Action<float> fireBall;

    private string _prevPartial = "";
    private float _maxLevel;

    private void Start()
    {
        vosk.OnTranscriptionResult += OnResult;
    }

    

    void Update()
    {
        _maxLevel = Mathf.Max(_maxLevel, micLevel.Level);
    }

    private void OnResult(string json)
    {
        Debug.Log(json);

        var node = JSON.Parse(json);

        string partial = node["partial"];
        if (!string.IsNullOrEmpty(partial))
        {
            string p = partial.ToLowerInvariant().Trim();

            if (p.Contains("fireball") && !_prevPartial.Contains("fireball"))
                Fire();
            else if (p.Contains("star") && !_prevPartial.Contains("star"))
                Star();

            _prevPartial = p;
            return;
        }

        _prevPartial = "";
    }

    
    private void Fire()
    {
        float loudness = micLevel.Level;
        float power = Mathf.InverseLerp(0.02f, 1f, loudness);
        Debug.LogWarning("Fire " + loudness);
        fireBall?.Invoke(power);
        _maxLevel = 0f; 
    }

    private void Star()
    {
        Debug.LogWarning("Star");
        _maxLevel = 0f; 
    }
}