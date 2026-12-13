using System.Collections.Generic;
using UnityEngine;

public class WeaponManger : MonoBehaviour
{
    [SerializeField] Transform weaponObjectContainer;
    [SerializeField] SpellAbstract startingWeapon;
    [SerializeField] int maxWeapons = 4;

    public bool IsFull => ownedWeapons.Count >= maxWeapons;
    readonly Dictionary<SpellAbstract, SpellAbstract> ownedWeapons = new Dictionary<SpellAbstract, SpellAbstract>();

    void Start()
    {
        AddWeapon(startingWeapon , true);
    }

    public bool HasWeapon(SpellAbstract prefab) => ownedWeapons.ContainsKey(prefab);

    public void AddWeapon(SpellAbstract weapon, bool firstWeapon = false)
    {
        if (HasWeapon(weapon) || IsFull) return;

        SpellAbstract instance = Instantiate(weapon, weaponObjectContainer);
        if(!firstWeapon)
        {
            instance.gameObject.SetActive(true);
            instance.gameObject.SetActive(false);
        }
        ownedWeapons.Add(weapon, instance);
    }

    public void UpgradeWeapon(SpellAbstract weapon, UpgradeData data)
    {
        if (ownedWeapons.TryGetValue(weapon, out SpellAbstract instance))
            instance.ApplyUpgrade(data);
    }
}