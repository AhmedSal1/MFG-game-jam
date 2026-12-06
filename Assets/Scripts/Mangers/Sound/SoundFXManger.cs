using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class SoundFXManger : MonoBehaviour
{
    public static SoundFXManger Instance;

    [SerializeField] private AudioSource soundFxManger;


    private void Awake()
    {
        Instance = this;
    }

    public void PlaySoundFXClip(AudioClip clip, Transform spawnTransform, float volume, bool randPitch)
    {
        //spawn the audio source 
        AudioSource audioSource = ObjectPoolingManger.SpawnObject(soundFxManger, spawnTransform.position, Quaternion.identity);

        //assinging the audio clip
        audioSource.clip = clip;

        //adjusting the volume
        audioSource.volume = volume;

        //play sound
        audioSource.Play();

        //get length of the sound
        float clipLength = audioSource.clip.length;

        //randomPitch
        if (randPitch)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
        }

        //destroy the clip obj
        StartCoroutine(DestroyWait(audioSource.gameObject, clipLength));

        
    }
    public void PlaySoundFXClip(AudioClip clip, Vector3 spawnTransform, float volume, bool randPitch)
    {
        //spawn the audio source 
        AudioSource audioSource = ObjectPoolingManger.SpawnObject(soundFxManger, spawnTransform, Quaternion.identity);

        //assinging the audio clip
        audioSource.clip = clip;

        //adjusting the volume
        audioSource.volume = volume;

        //play sound
        audioSource.Play();

        //get length of the sound
        float clipLength = audioSource.clip.length;

        //randomPitch
        if (randPitch)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
        }

        //destroy the clip obj
        StartCoroutine(DestroyWait(audioSource.gameObject, clipLength));

        
    }
    public void PlaySoundFXClip(AudioResource clip, Transform spawnTransform, float volume)
    {
        //spawn the audio source 
        AudioSource audioSource = ObjectPoolingManger.SpawnObject(soundFxManger, spawnTransform.position, Quaternion.identity);

        //assinging the audio clip
        audioSource.resource = clip;

        //adjusting the volume
        audioSource.volume = volume;

        //play sound
        audioSource.Play();

        StartCoroutine(WaitForAudioToEnd(audioSource));
    }

    IEnumerator DestroyWait(GameObject obj,float time = 0)
    {
        yield return new WaitForSeconds(time);
        ObjectPoolingManger.ReturnObjectToPool(obj, ObjectPoolingManger.PoolType.GameObjects);
    }
    private IEnumerator WaitForAudioToEnd(AudioSource audioSource)
    {
        yield return new WaitWhile(() => audioSource.isPlaying);
        ObjectPoolingManger.ReturnObjectToPool(audioSource.gameObject , ObjectPoolingManger.PoolType.GameObjects);
    }
}
