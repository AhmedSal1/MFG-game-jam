using TMPro;
using UnityEngine;

public class UIStatsDisplayer : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI killText;
    public TextMeshProUGUI difficultyText;
    public TextMeshProUGUI shrineText;
    private void Update()
    {
        DataManager data = DataManager.Instance;

        coinText.text = data.coin.ToString();
        killText.text = "Kills : " + data.Kills.ToString();
        difficultyText.text = "Diff : " + data.difficulty;
        shrineText.text = "Shrines : " + data.key.ToString();
    }
}