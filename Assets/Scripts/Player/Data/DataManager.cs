using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance { get; private set; }

    [Header("Player config")]
    public float moveSpeed = 5;
    public float accel = 30f;
    public float Attack = 1f;
    public float AttackSpeed = 1f;
    public float Health = 100f;

    [Header("Main things")]
    public int difficulty = 0;
    public int key;
    public int coin;
    public int Kills = 0;
    public int playerLevel;
    public float statsBoost = 1.25f;
    public float exp;
    public float expNeeded;
    public float expGrowth;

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

    public void AddKey()
    {
        key += 1;
    }

    public void AddCoin(int amount)
    {
        coin += amount;
    }

    public void addExp(float amount)
    {
        exp += amount;

        CheckForLevelUp();
    }

    public void CheckForLevelUp()
    {
        if(exp >= expNeeded)
        {
            playerLevel += 1;

            if (exp > expNeeded)
            {
                exp = exp - expNeeded;
            }
            else
            {
                exp = 0;
            }

            BoostStats(statsBoost);
            MoreExpNeeded(expGrowth);
        }
    }

    public void MoreExpNeeded(float amount)
    {
        expNeeded *= amount;
    }

    public void BoostStats(float amount)
    {
        Attack *= amount;
        Health *= amount;
    }

    public bool TryRemoveCoin(int amount)
    {
        if(coin < 0) return false;

        if(coin < amount) return false;

        return true;
    }

    public void RemoveCoin(int amount)
    {
        if(coin < 0) coin = 0;

        if (TryRemoveCoin(amount))
        {
            coin -= amount;
        }
        else
        {
            Debug.Log("NotEnoughCoin");
        }
        
    }

    public void AddKill()
    {
        Kills += 1;
    }
}
