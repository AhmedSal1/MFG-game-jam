using UnityEngine;
using UnityEngine.Events;

public class VoiceCommand : MonoBehaviour
{
    [SerializeField] private VoskSpeechToText vosk;

    [SerializeField] private UnityEvent fire;

    [SerializeField] private MicrophoneVolumeLevel micLevel;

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
            
            if (p != _prevPartial)
            {
                if (p == "fireball")
                    Fire();
                else if (p == "star")
                    Star();
            }

            _prevPartial = p;
            return;
        }
        _prevPartial = "";
    }

    private void Fire()
    {
        float loudness = micLevel.Level;
        Debug.LogWarning("Fire " + loudness);
        fire.Invoke();
        _maxLevel = 0f; 
    }

    private void Star()
    {
        Debug.LogWarning("Star");
        _maxLevel = 0f; 
    }
}