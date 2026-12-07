using UnityEngine;

public class hitSfx : MonoBehaviour
{
    [SerializeField] private AudioClip sfx_Hit;
    Enemy enemy;


    void Awake()
    {
        enemy = GetComponent<Enemy>();
    }
    void OnEnable()
    {
        enemy.onHit += hit;
    }
    void OnDisable()
    {
        enemy.onHit -= hit;
    }

    void hit()
    {
        SoundFXManger.Instance.PlaySoundFXClip(sfx_Hit,transform.position,1,true);
    }

}
