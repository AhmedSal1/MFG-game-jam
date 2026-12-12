using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class UpgradePanel : MonoBehaviour
{
    [SerializeField] private RectTransform panel;
    [SerializeField] private List<UpgradeButton> upgradeButtons;
    [SerializeField] private LevelingManger level;
    [SerializeField] private GameObject lvlUpParticle;
    [SerializeField] private AudioClip sfx_LevelUp;

    void Awake()
    {
        for (int i = 0; i < upgradeButtons.Count; i++)
        {
            int id = i;
            upgradeButtons[i].Button.onClick.RemoveAllListeners();
            upgradeButtons[i].Button.onClick.AddListener(() => Upgrade(id));
        }
    }

    void Start()
    {
        hideButtons();
        panel.gameObject.SetActive(false);
    }

    public void OpenPanel(List<UpgradeData> upgradeDatas)
    {
        if (PauseMenu.Instance.IsPaused) return;
        lvlUpParticle.SetActive(true);
        clean();
        panel.gameObject.SetActive(true);
        PauseMenu.Instance.Pause(false);
        SoundFXManger.Instance.PlaySoundFXClip(sfx_LevelUp,transform.position,1,true);
        panel.localScale = Vector3.zero;
        panel.DOScale(1, 0.5f).SetUpdate(true);

        for (int i = 0; i < upgradeDatas.Count && i < upgradeButtons.Count; i++)
        {
            upgradeButtons[i].gameObject.SetActive(true);
            upgradeButtons[i].Set(upgradeDatas[i]);
        }
    }

    public void Upgrade(int pressedButtonID)
    {
        closePanel();
        level.Upgrade(pressedButtonID);
    }

    public void clean()
    {
        for (int i = 0; i < upgradeButtons.Count; i++)
        {
            upgradeButtons[i].Clean();
        }
    }

    public void closePanel()
    {
        hideButtons();
        panel.gameObject.SetActive(false);
        lvlUpParticle.SetActive(false);
        PauseMenu.Instance.Resume();
    }

    public void hideButtons()
    {
        for (int i = 0; i < upgradeButtons.Count; i++)
        {
            upgradeButtons[i].gameObject.SetActive(false);
        }
    }
}