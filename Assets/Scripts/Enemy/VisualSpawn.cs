using DG.Tweening;
using UnityEngine;

public class VisualSpawn : MonoBehaviour
{
    [SerializeField] float startY;
    void OnEnable()
    {
        transform.position = Vector3.zero;
        transform.DOMoveY(startY,1f);
    }
}
