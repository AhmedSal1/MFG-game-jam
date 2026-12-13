using UnityEngine;

[System.Serializable]
public abstract class ItemBase
{
    public abstract string GetName();
    public abstract float CoolDown(int stacks);
    public virtual void Update(GameObject target, int stacks){}
    public virtual void Start(GameObject target){}  
    public virtual void StartStack(GameObject target){}
    public virtual void Remove(GameObject target){}
}
public class test : ItemBase
{
    public override string GetName()
    {
        return "test";
    }
    public override float CoolDown(int stacks)
    {
        return 25;
    }
    public override void Update(GameObject target, int stacks)
    {
        Debug.Log("test");
    }
}

public class ExtraJump : ItemBase
{
    public override string GetName()
    {
        return "ExtraJump";
    }
    public override float CoolDown(int stacks)
    {
        return 1;
    }
    public override void Start(GameObject target)
    {
        target.GetComponent<PlayerMovement>().maxExtraJumps++;
    }
    public override void StartStack(GameObject target)
    {
        target.GetComponent<PlayerMovement>().maxExtraJumps++;
    }
}

public class SpeedUp : ItemBase
{
    public override string GetName()
    {
        return "SpeedUp";
    }
    public override float CoolDown(int stacks)
    {
        return 1;
    }
    public override void Start(GameObject target)
    {
        speed(target);
    }
    public override void StartStack(GameObject target)
    {
        speed(target);
    }
    void speed(GameObject target)
    {
        float maxSpeed = target.GetComponent<PlayerMovement>().maxSpeed;
        float addAmount = maxSpeed * 0.1f;
        target.GetComponent<PlayerMovement>().maxSpeed = maxSpeed + addAmount;
    }
}
public class ShockWaveSpawner : ItemBase
{
    public override string GetName()
    {
        return "Shock Wave Spawn";
    }
    public override float CoolDown(int stacks)
    {
        //gets down by 10% per stacks can go infintly 
        return 60 * Mathf.Pow(0.9f, stacks);
    }
    public override void Update(GameObject target, int stacks)
    {
        target.GetComponent<ShockWaveSpawn>().cast(stacks);
    }
}
public class HealthRegen : ItemBase
{
    public override string GetName()
    {
        return "Health Regein";
    }
    public override float CoolDown(int stacks)
    {
        return 100;
    }
    public override void Start(GameObject target)
    {
        addHpReagon(target);
    }
    public override void StartStack(GameObject target)
    {
        addHpReagon(target);
    }
    void addHpReagon(GameObject target)
    {
        target.GetComponent<PlayerHealth>().hpReagen += 25f;
    }
}
public class HpIncrease : ItemBase
{
    public override string GetName()
    {
        return "Hp Increase";
    }
    public override float CoolDown(int stacks)
    {
        return 100;
    }
    public override void Start(GameObject target)
    {
        addHpReagon(target);
    }
    public override void StartStack(GameObject target)
    {
        addHpReagon(target);
    }
    void addHpReagon(GameObject target)
    {
        target.GetComponent<PlayerHealth>().increaseHp(15);
    }
}