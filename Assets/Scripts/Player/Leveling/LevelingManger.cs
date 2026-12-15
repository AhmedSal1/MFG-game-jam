using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelingManger : MonoBehaviour
{
    int currLevel = 1;
    int currXp = 0;
    bool isChoosing;

    [SerializeField] Image XpBar;

    [SerializeField] UpgradePanel panel;
    [SerializeField] WeaponManger weaponManger;

    [SerializeField] List<UpgradeData> upgrades;
    [SerializeField] List<UpgradeData> accuriedUpgrades;
    List<UpgradeData> selectedUpgrade = new List<UpgradeData>();

    [SerializeField] int choicesPerLevel = 4;
    [SerializeField] TextMeshProUGUI lvl;
    int toGetToLevel => currLevel * 70;

    public static LevelingManger instance;
    void Awake()
    {
        instance = this;
        lvl.text = "Lvl " + currLevel;
    }

    public void addXp(int amount)
    {
        currXp += amount;
        UpdateXpBar(false);
        checkLevelUp();
    }

    void UpdateXpBar(bool instant)
    {
        XpBar.DOKill();
        float target = Mathf.Clamp01((float)currXp / toGetToLevel);

        if (instant) XpBar.fillAmount = target;
        else XpBar.DOFillAmount(target, 0.2f);
    }

    void checkLevelUp()
    {
        if (isChoosing || currXp < toGetToLevel) return;
        LevelUp();
    }

    void LevelUp()
    {
        currXp -= toGetToLevel;
        currLevel++;
        UpdateXpBar(true);
        lvl.text = "Lvl " + currLevel;
        selectedUpgrade = GetUpgrade(choicesPerLevel);

        if (selectedUpgrade.Count == 0) return;

        isChoosing = true;
        panel.OpenPanel(selectedUpgrade);
    }

    public void Upgrade(int selectedButtonId)
    {
        if (selectedButtonId < 0 || selectedButtonId >= selectedUpgrade.Count) return;

        UpgradeData upgradeData = selectedUpgrade[selectedButtonId];

        switch (upgradeData.upgradeType)
        {
            case UpgradeType.unlock:
                weaponManger.AddWeapon(upgradeData.spell);
                break;
            case UpgradeType.upgrade:
                weaponManger.UpgradeWeapon(upgradeData.spell, upgradeData);
                break;
        }

        accuriedUpgrades.Add(upgradeData);
        //upgrades.Remove(upgradeData);

        isChoosing = false;
        checkLevelUp();
    }

    bool IsAvailable(UpgradeData data)
    {
        bool owned = weaponManger.HasWeapon(data.spell);

        if (data.upgradeType == UpgradeType.unlock)
            return !owned && !weaponManger.IsFull;

        return owned;
    }

    public List<UpgradeData> GetUpgrade(int count)
    {
        List<UpgradeData> pool = upgrades.FindAll(IsAvailable);
        List<UpgradeData> result = new List<UpgradeData>();

        count = Mathf.Min(count, pool.Count);

        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, pool.Count);
            result.Add(pool[index]);
            pool.RemoveAt(index);
        }

        return result;
    }
}