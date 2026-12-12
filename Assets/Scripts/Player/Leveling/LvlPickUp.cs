using System.Collections;
using UnityEngine;

public class LvlPickUp : MonoBehaviour , IPickUp
{
    [SerializeField] float randMinEXP = 8;
    [SerializeField] float randMaxEXP = 15;
    bool scored = false;
    [SerializeField] LayerMask ignore;
    [SerializeField] AudioClip pickUpXp;
    private void OnEnable()
    {
        scored = false;
        StartCoroutine(wait());
    }
    IEnumerator wait()
    {
        yield return new WaitForSeconds(0.03f);
        Vector3 spawnLoc = new Vector3(transform.position.x, transform.position.y + 10, transform.position.z);
        if (Physics.Raycast(spawnLoc, Vector3.down, out RaycastHit spawnYRayCast, 100, ~ignore))
        {
            Vector3 spawn = spawnYRayCast.point;
            spawn.y += 0.6f;
            transform.position = spawn;
        }
    }

    public void pickUp()
    {
        if (!scored)
        {
            scored = true;
            LevelingManger.instance.addXp((int)(Random.Range(randMinEXP, randMaxEXP)));
            ObjectPoolingManger.ReturnObjectToPool(gameObject, ObjectPoolingManger.PoolType.GameObjects);
            SoundFXManger.Instance.PlaySoundFXClip(pickUpXp,transform.position,1,true);
        }
    }
}
