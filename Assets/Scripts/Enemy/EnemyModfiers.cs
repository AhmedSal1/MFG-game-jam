using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyModfiers : MonoBehaviour
{
    public List<EnemyModfierList> modfiers = new List<EnemyModfierList>();

    public void AddItemToUpdate(EnemyModfierList modifire)
    {
        if(gameObject.activeInHierarchy)
        {
            StartCoroutine(callUpdateItem(modifire));
            modifire.modifire.Start(gameObject);
        }
    }
    void OnDisable()
    {
        StopAllCoroutines();
        modfiers.Clear();
    }
    IEnumerator callUpdateItem(EnemyModfierList modifire)
    {
        float duration = modifire.modifire.TimeToDestroy(modifire.stacks);
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            modifire.modifire.Update(gameObject, modifire.stacks);

            float cd = Mathf.Max(0.05f, modifire.modifire.CoolDown(modifire.stacks));

            float waitTime = Mathf.Min(cd, duration - elapsedTime);
            
            yield return new WaitForSeconds(waitTime);
            
            elapsedTime += waitTime;
        }
        modifire.modifire.Remove(gameObject);
        modfiers.Remove(modifire);
    }
}