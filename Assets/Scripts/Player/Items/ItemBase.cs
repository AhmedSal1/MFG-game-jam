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