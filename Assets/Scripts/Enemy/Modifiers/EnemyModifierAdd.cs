using UnityEngine;

public class EnemyModifierAdd : MonoBehaviour
{
    public void AddModifier(EnemyModfiers enemy, EnemyModifierBase item)
    {
        foreach (EnemyModfierList i in enemy.modfiers)
        {
            if (i.name == item.GetName())
            {
                i.stacks += 1;
                return;
            }
        }
        EnemyModfierList modAdd = new EnemyModfierList(item, item.GetName(), 1);
        enemy.modfiers.Add(modAdd);
        enemy.AddItemToUpdate(modAdd);
    }
    public EnemyModifierBase AssignModifier(modifier modToAssign)
    {
        switch (modToAssign)
        {
            case modifier.Poison:
                return new PoisonDamage();
            default:
                return new PoisonDamage();
        }
    }
}
public enum modifier
{
    Poison
}