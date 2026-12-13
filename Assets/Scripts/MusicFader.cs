using DG.Tweening;
using UnityEngine;

public class MusicFader : MonoBehaviour
{
    public static MusicFader instance;
    void Awake()
    {
        instance = this;
    }

    public AudioSource audioSource;
    public AudioClip gameMusic;
    public AudioClip intenceMusic;
    public AudioClip bossMusic;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    public void changeMusic(AudioClip musicGRAPITFORMTHISSCRIPT)
    {
        audioSource.DOFade(0,0.5f).OnComplete(()=> {audioSource.clip = musicGRAPITFORMTHISSCRIPT; audioSource.Stop(); audioSource.Play(); audioSource.DOFade(1,0.5f);});
    }
}
