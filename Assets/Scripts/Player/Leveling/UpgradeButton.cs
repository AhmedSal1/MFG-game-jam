using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TextMeshProUGUI nameText;
    public Button Button;

    public void Set(UpgradeData upgradeData)
    {
        icon.sprite = upgradeData.Icon;
        if (nameText) nameText.text = upgradeData.Name;
    }

    public void Clean()
    {
        icon.sprite = null;
        if (nameText) nameText.text = "";
    }
}