using UnityEngine;

[System.Serializable]
public abstract class ItemBase
{
    public abstract string GetName();
    public abstract float CoolDown(int stacks);
    public virtual void Update(GameObject target, int stacks){}
    public virtual void Start(GameObject target){}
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