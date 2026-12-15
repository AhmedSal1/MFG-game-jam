using DG.Tweening;
using TMPro;
using UnityEngine;

public class ToturialFade : MonoBehaviour
{
    RectTransform rectTransform;
    TextMeshProUGUI tmp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        tmp = GetComponent<TextMeshProUGUI>();

        // rectTransform.position = new Vector3(0,-600,0);
        rectTransform.DOLocalMove(new Vector3(0,0,0),  1).OnComplete(()=>{tmp.DOFade(0,5).OnComplete(()=> { gameObject.SetActive(false);});});
    }

}
