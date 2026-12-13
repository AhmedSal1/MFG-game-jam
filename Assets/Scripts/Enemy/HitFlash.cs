using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [SerializeField] private Renderer[] rend;
    [SerializeField] private float resetColorTime = 0.1f;
    [ColorUsage(true, true)]  [SerializeField] private Color glowColor = Color.white;
    Enemy enemy;

    void Awake()
    {
        enemy = GetComponent<Enemy>();
    }
    void OnEnable()
    {
        enemy.onHit += hit;
        foreach (var rend in rend)
        {
            if(rend.material.HasColor("_EmissionColor"))
            {
                rend.material.SetColor("_EmissionColor", Color.black); 
            }else if(rend.material.HasFloat("_Flash_Opacity"))
            {
                rend.material.SetFloat("_Flash_Opacity", 0); 
            }
        }
    }

    void hit()
    {
        foreach (var rend in rend)
        {
            if(rend.material.HasColor("_EmissionColor"))
            {
                rend.material.SetColor("_EmissionColor", glowColor); 
            }
            else if(rend.material.HasFloat("_Flash_Opacity"))
            {
                rend.material.SetFloat("_Flash_Opacity", 1); 
            }
        }

        Invoke(nameof(resetColor),resetColorTime);
    }

    void resetColor()
    {
        foreach (var rend in rend)
        {
            if(rend.material.HasColor("_EmissionColor"))
            {
                rend.material.SetColor("_EmissionColor", Color.black); 
            }else if(rend.material.HasFloat("_Flash_Opacity"))
            {
                rend.material.SetFloat("_Flash_Opacity", 0); 
            }
        }
        
    }

    void OnDisable()
    {
        enemy.onHit -= hit;
    }
}
