using System.Collections;
using UnityEngine;

public class ParticalManger : MonoBehaviour
{
    public static ParticalManger instance;

    private void Awake()
    {
        instance = this;
    }

    public void PlayPartical(ParticleSystem partical,Vector3 pos,Quaternion rot)
    {
        ParticleSystem thePartical = ObjectPoolingManger.SpawnObject(partical, pos, rot);
        StartCoroutine(killAfter(thePartical));
    }
    public void PlayPartical(ParticleSystem partical,Transform pos)
    {
        ParticleSystem thePartical = ObjectPoolingManger.SpawnObject(partical,pos, partical.transform.rotation);
        StartCoroutine(killAfter(thePartical));
    }
    public void PlayPartical(ParticleSystem partical,Vector3 pos)
    {
        ParticleSystem thePartical = ObjectPoolingManger.SpawnObject(partical,pos, partical.transform.rotation);
        StartCoroutine(killAfter(thePartical));
    }    
    
    public void PlayPartical(ParticleSystem partical,Transform pos, float scale)
    {
        ParticleSystem thePartical = ObjectPoolingManger.SpawnObject(partical,pos, partical.transform.rotation);
        var main = thePartical.main;
        main.startSize = scale;
        StartCoroutine(killAfter(thePartical));
    }    
    public void PlayPartical(ParticleSystem partical,Transform pos,float time, float scale)
    {
        ParticleSystem thePartical = ObjectPoolingManger.SpawnObject(partical,pos, partical.transform.rotation);
        var main = thePartical.main;
        main.startLifetime = time;
        StartCoroutine(killAfter(thePartical));
    }
    IEnumerator killAfter(ParticleSystem partical)
    {
        yield return new WaitForSeconds(partical.main.duration);
        ObjectPoolingManger.ReturnObjectToPool(partical.gameObject);
    }
}
