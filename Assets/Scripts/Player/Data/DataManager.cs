using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance { get; private set; }

    [Header("Player config")]
    public float moveSpeed = 5;
    public float accel = 30f;
    public float rollSpeed = 15;
    public float rollDuration = 0.3f;
    public float RollCooldown = 0.5f;
    public float Attack = 1f;
    public float AttackSpeed = 1f;
    public float Health = 100f;

    [Header("Rarity Weight")]
    public float commonWeight = 50f;
    public float uncommonWeight = 30f;
    public float rareWeight = 15f;
    public float epicWeight = 4f;
    public float legendaryWeight = 1f;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }

    public void ResetData()
    {
        moveSpeed = 5;
        accel = 30f;
        rollSpeed = 15;
        rollDuration = 0.3f;
        RollCooldown = 0.5f;
        Attack = 1f;
        AttackSpeed = 1f;
        Health = 100f;
    }

    public void AddToData(string statName, float value)
    {
        switch (statName)
        {
            case "attack":
                Attack += value;
                break;
            case "attackSpeed":
                AttackSpeed += value;
                break;
            case "health":
                Health += value;
                break;
            case "moveSpeed":
                moveSpeed += value;
                break;
            case "accel":
                accel += value;
                break;
        }
    }
}
