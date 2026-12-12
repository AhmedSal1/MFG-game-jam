using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI descriptionText;
    public Button Button;

    public void Set(UpgradeData upgradeData)
    {
        icon.sprite = upgradeData.Icon;
        if (nameText) nameText.text = upgradeData.Name;
        descriptionText.text = upgradeData.Description;
    }

    public void Clean()
    {
        icon.sprite = null;
        if (nameText) nameText.text = "";
    }
}