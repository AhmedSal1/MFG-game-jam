using TMPro;
using UnityEngine;

public class UIStatsDisplayer : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI killText;
    public TextMeshProUGUI difficultyText;

    [Header("Format")]
    [SerializeField] private string coinFormat = "Coin: {0}";
    [SerializeField] private string killFormat = "Kills: {0}";
    [SerializeField] private string difficultyFormat = "Difficulty: {0}";

    private int shownCoin;
    private int shownKills;
    private int shownDifficulty;

    private void OnEnable()
    {
        shownCoin = int.MinValue;
        shownKills = int.MinValue;
        shownDifficulty = int.MinValue;
    }

    private void Update()
    {
        DataManager data = DataManager.Instance;
        if (data == null) return;

        if (coinText != null && shownCoin != data.coin)
        {
            shownCoin = data.coin;
            coinText.text = string.Format(coinFormat, shownCoin);
        }

        if (killText != null && shownKills != data.Kills)
        {
            shownKills = data.Kills;
            killText.text = string.Format(killFormat, shownKills);
        }

        if(difficultyText != null && shownDifficulty != data.difficulty)
        {
            shownDifficulty = data.difficulty;
            difficultyText.text = string.Format(difficultyFormat, shownDifficulty);
        }
    }
}