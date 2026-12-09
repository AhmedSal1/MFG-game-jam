using UnityEngine;

[System.Serializable]
public abstract class EnemyModifierBase
{
    public abstract string GetName();
    public abstract float CoolDown(int stacks);
    public abstract float TimeToDestroy(int stacks);
    public virtual void Update(GameObject target, int stacks){}
    public virtual void Start(GameObject target){}
    public virtual void Remove(GameObject target){}
}

public class PoisonDamage : EnemyModifierBase
{
    public override string GetName()
    {
        return "Poison Damage";
    }
    public override float CoolDown(int stacks)
    {
        //Reduces 10% per level
        return 0.75f * (1 - 0.1f * (stacks - 1));
    }
    public override float TimeToDestroy(int stacks)
    {
        return 2 * stacks;
    }
    public override void Update(GameObject target, int stacks)
    {
        if(target.TryGetComponent<Enemy>(out Enemy enemy))
        {
            enemy.TakeDamage(2 * stacks);
        }
    }
}
public class FreezeModifier : EnemyModifierBase
{
    public override string GetName()
    {
        return "Freeze";
    }
    public override float CoolDown(int stacks)
    {
        //wont matter
        ///fih fasdfasdasqaegjkfao[i]
        return 10;
    }
    public override float TimeToDestroy(int stacks)
    {
        return 5 * stacks;
    }
    public override void Start(GameObject target)
    {
        if(target.TryGetComponent<Enemy>(out Enemy enemy))
        {
            enemy.freezed = true;
        }
    }
    public override void Remove(GameObject target)
    {
        if(target.TryGetComponent<Enemy>(out Enemy enemy))
        {
            enemy.freezed = false;
        }
    }
}
