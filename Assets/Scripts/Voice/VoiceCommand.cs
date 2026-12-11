using System;
using UnityEngine;

public class VoiceCommand : MonoBehaviour
{
    [SerializeField] private VoskSpeechToText vosk;
    [SerializeField] private MicrophoneVolumeLevel micLevel;

    public event Action<float> fireBall;
    public event Action<float> thunder;
    public event Action<float> bee;
    public event Action<float> freeze;
    public event Action<float> blackHole;
    public event Action<float> shockWave;
    public event Action<float> tornado;
    public event Action<float> Aegis;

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
        if(Time.timeScale == 0) return;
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
            else if (p.Contains("thunder") && !_prevPartial.Contains("thunder"))
                Thunder();
            else if (p.Contains("bee") && !_prevPartial.Contains("bee"))
                Bee();
            else if (p.Contains("freeze") && !_prevPartial.Contains("freeze"))
                Freeze();
            else if (p.Contains("black hole") && !_prevPartial.Contains("black hole"))
                BlackHole();
            else if (p.Contains("shock wave") && !_prevPartial.Contains("shock wave"))
                ShockWave();            
            else if (p.Contains("tornado") && !_prevPartial.Contains("tornado"))
                Tornado();
            else if (p.Contains("aegis") && !_prevPartial.Contains("aegis"))
                aegis();

            _prevPartial = p;
            return;
        }

        _prevPartial = "";
    }

    
    private void Fire()
    {
        float loudness = micLevel.Level;
        float power = Mathf.InverseLerp(0.02f, 1f, loudness);
        fireBall?.Invoke(power);
        _maxLevel = 0f; 
    }       
    private void aegis()
    {
        float loudness = micLevel.Level;
        float power = Mathf.InverseLerp(0.02f, 1f, loudness);
        Aegis?.Invoke(power);
        _maxLevel = 0f; 
    }    
    private void Tornado()
    {
        float loudness = micLevel.Level;
        float power = Mathf.InverseLerp(0.02f, 1f, loudness);
        tornado?.Invoke(power);
        _maxLevel = 0f; 
    }
    private void Thunder()
    {
        float loudness = micLevel.Level;
        float power = Mathf.InverseLerp(0.02f, 1f, loudness);
        thunder?.Invoke(power);
        _maxLevel = 0f; 
    }
    private void ShockWave()
    {
        float loudness = micLevel.Level;
        float power = Mathf.InverseLerp(0.02f, 1f, loudness);
        shockWave?.Invoke(power);
        _maxLevel = 0f; 
    }
    private void BlackHole()
    {
        float loudness = micLevel.Level;
        float power = Mathf.InverseLerp(0.02f, 1f, loudness);
        blackHole?.Invoke(power);
        _maxLevel = 0f; 
    }
    private void Bee()
    {
        float loudness = micLevel.Level;
        float power = Mathf.InverseLerp(0.02f, 1f, loudness);
        bee?.Invoke(power);
        _maxLevel = 0f; 
    }
    private void Freeze()
    {
        float loudness = micLevel.Level;
        float power = Mathf.InverseLerp(0.02f, 1f, loudness);
        freeze?.Invoke(power);
        _maxLevel = 0f; 
    }

    private void Star()
    {
        Debug.LogWarning("Star");
        _maxLevel = 0f; 
    }
}