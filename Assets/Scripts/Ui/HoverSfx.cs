using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HoverSfx : MonoBehaviour , IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private AudioClip hoverClip;
    RectTransform rect;
    void OnEnable()
    {
        rect = GetComponent<RectTransform>();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        SoundFXManger.Instance.PlaySoundFXClip(hoverClip,transform.position,1,true);
        rect.DOScale(1.05f,0.1f).SetUpdate(true);
        rect.DORotate(new Vector3(0,0,5),0.1f).SetUpdate(true);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        rect.DOScale(1,0.1f).SetUpdate(true);
        rect.DORotate(Vector3.zero,0.1f).SetUpdate(true);
    }
}
