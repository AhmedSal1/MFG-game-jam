using System.Collections.Generic;
using UnityEngine;

public class PlayerPickUpLevel : MonoBehaviour
{
    public float radius;
    [SerializeField] LayerMask orbLayer;
    [SerializeField] float moveToPlayerSpeed = 10;
    private readonly Collider[] _results = new Collider[32];
    private readonly HashSet<IPickUp> _attractedOrbs = new HashSet<IPickUp>();

    private void Update()
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, radius, _results, orbLayer);
        for (int i = 0; i < count; i++)
        {
            IPickUp orb = _results[i].GetComponent<IPickUp>();
            if (orb != null)
                _attractedOrbs.Add(orb);
        }


        _attractedOrbs.RemoveWhere(orb =>
        {
            if (orb == null) return true;

            Component orbComponent = orb as Component;
            if (orbComponent == null) return true;

            orbComponent.transform.position = Vector3.MoveTowards(
                orbComponent.transform.position,
                transform.position,
                moveToPlayerSpeed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, orbComponent.transform.position) < 2f)
            {
                orb.pickUp();
                return true;
            }

            return false;
        });
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
