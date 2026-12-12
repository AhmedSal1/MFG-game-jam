using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI descriptionText;
    [SerializeField] TextMeshProUGUI status;
    public Button Button;

    public void Set(UpgradeData upgradeData)
    {
        icon.sprite = upgradeData.Icon;
        if (nameText) nameText.text = upgradeData.Name;
        descriptionText.text = upgradeData.Description;
        if(upgradeData.upgradeType == UpgradeType.upgrade)
        {
            status.text = "Upgrade !";
        }else if(upgradeData.upgradeType == UpgradeType.unlock)
        {
            status.text = "New Spell !";
        }
    }

    public void Clean()
    {
        icon.sprite = null;
        if (nameText) nameText.text = "";
    }
}