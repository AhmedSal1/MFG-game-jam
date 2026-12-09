using UnityEngine;

[System.Serializable]
public class EnemyModfierList
{
    public EnemyModifierBase modifire;
    public string name;
    public int stacks;

    public EnemyModfierList(EnemyModifierBase newModfier, string newName, int newStack)
    {
        modifire = newModfier;
        name = newName;
        stacks = newStack;
    }
}
