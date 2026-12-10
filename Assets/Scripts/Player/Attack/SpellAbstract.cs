using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class SpellAbstract : MonoBehaviour
{
    [Header("Assignables")]
    [SerializeField] protected VoiceCommand voiceCommand;
    [SerializeField] protected GameObject playerCam;
    [SerializeField] private Transform groupImage;
    [SerializeField] private Image imagePrefab;
    [SerializeField] private string spellName;
    [SerializeField] private TextMeshProUGUI spellText;

    bool canAttack;
    Image image;

    protected abstract void Subscribe();
    protected abstract void Unsubscribe();
    protected abstract float Cast(float power); 

    protected virtual void Awake()
    {
        image = Instantiate(imagePrefab, groupImage);
        canAttack = true;
    }

    protected virtual void OnEnable()
    {
        image.rectTransform.localScale = Vector3.one;
        image.rectTransform.DOScale(2, 0.2f);
        spellText.text = spellName;
        Subscribe();
    }

    protected virtual void OnDisable()
    {
        image.rectTransform.localScale = new Vector2(2, 2);
        image.rectTransform.DOScale(1, 0.2f);

        Unsubscribe();
    }

    protected void Fire(float power)
    {
        if (!canAttack) return;

        float cooldown = Cast(power);

        canAttack = false;
        image.fillAmount = 0;
        image.DOFillAmount(1, cooldown);
        Invoke(nameof(ResetAttack), cooldown);
    }

    void ResetAttack()
    {
        canAttack = true;
    }
}