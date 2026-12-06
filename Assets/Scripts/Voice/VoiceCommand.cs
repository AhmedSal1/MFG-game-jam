using UnityEngine;
using UnityEngine.Events;

public class VoiceCommand : MonoBehaviour
{
    [SerializeField] private VoskSpeechToText vosk;

    [SerializeField] private UnityEvent fire;

    private string _prevPartial = "";

    private void Start()
    {
        vosk.OnTranscriptionResult += OnResult;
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
        Debug.LogWarning("Fire");
        fire.Invoke();
    }

    private void Star()
    {
        Debug.LogWarning("Star");
    }
}