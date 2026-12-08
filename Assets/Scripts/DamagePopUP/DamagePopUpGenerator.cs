using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DamagePopUpGenerator : MonoBehaviour
{
    public static DamagePopUpGenerator instance;
    public GameObject popupPrefab;

    private void Awake()
    {
        instance = this;
    }
    public void CreatePopUp(Vector3 position, string text, Color color)
    {
        var popup = ObjectPoolingManger.SpawnObject(popupPrefab, position + new Vector3(Random.Range(-1,1), Random.Range(-1, 1), Random.Range(-1, 1)), Quaternion.identity, ObjectPoolingManger.PoolType.GameObjects);
        var temp = popup.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        temp.text = text;
        temp.faceColor = color;

        //Destroy Timer
        StartCoroutine(DestroyWait(popup, 1));
    }
    IEnumerator DestroyWait(GameObject obj, float time = 0)
    {
        yield return new WaitForSeconds(time);
        ObjectPoolingManger.ReturnObjectToPool(obj, ObjectPoolingManger.PoolType.GameObjects);
    }
}
