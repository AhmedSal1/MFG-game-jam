using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeData")]
public class UpgradeData : ScriptableObject
{
    public UpgradeType upgradeType;
    public string Name;
    public string Description;
    public Sprite Icon;
    public SpellAbstract spell;

    [Header("used if the upgrade tyep is upgrad :D")]
    public float powerMultiplier = 1f;
    public float cooldownMultiplier = 1f;
}

public enum UpgradeType
{
    upgrade,
    unlock
}