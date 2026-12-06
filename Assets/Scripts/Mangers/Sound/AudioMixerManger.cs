using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioMixerManger : MonoBehaviour
{
    [SerializeField] AudioMixer AudioMixer;
    [SerializeField] Slider music;
    [SerializeField] Slider Sfx;
    [SerializeField] Slider master;

    public void SetMasterVolume()
    {
        float volume = master.value;
        AudioMixer.SetFloat("masterVolume" , Mathf.Log10(volume) * 20);
    }    
    public void SetSFXVolume()
    {
        float volume = Sfx.value;
        AudioMixer.SetFloat("soundEffectVolume", Mathf.Log10(volume) * 20);
    }    
    public void SetMusicVolume()
    {
        float volume = music.value;
        AudioMixer.SetFloat("musicVolume", Mathf.Log10(volume) * 20);
    }

    void Start()
    {
        SyncSlider(master, "masterVolume");
        SyncSlider(Sfx, "soundEffectVolume");
        SyncSlider(music, "musicVolume");
    }

    void SyncSlider(Slider slider, string param)
    {
        if (AudioMixer.GetFloat(param, out float dB))
        {
            slider.SetValueWithoutNotify(Mathf.Pow(10f, dB / 20f));
        }
    }

}
