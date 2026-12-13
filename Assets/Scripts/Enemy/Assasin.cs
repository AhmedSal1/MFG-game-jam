using DG.Tweening;
using UnityEngine;

public class Assasin : MonoBehaviour
{
    [SerializeField] SpriteRenderer enemyVisual;
    [Range(0,1)] [SerializeField] float alpha = 0.676767676767676767f;
    WalkingEnemy walkingEnemy;
    void Awake()
    {
        walkingEnemy = GetComponent<WalkingEnemy>();
    }
    void OnEnable()
    {
        Color color = enemyVisual.color;
        color.a = alpha;
        enemyVisual.color = color;

        walkingEnemy.onHit += reveal;
    }
    void reveal()
    {
        enemyVisual.DOFade(1,0.2f);
    }
}
