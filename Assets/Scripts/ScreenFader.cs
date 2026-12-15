using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader instance;

    void Awake()
    {
        instance = this;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    CanvasGroup canvasGroup;
    void Start()
    {
        Time.timeScale = 1;
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 1;
        canvasGroup.DOFade(0,0.8f);
    }
    public void loadLevel(int index)
    {
        Time.timeScale = 0;
        canvasGroup.alpha = 0;
        canvasGroup.DOFade(1,0.67f).SetUpdate(true).OnComplete(()=>{SceneManager.LoadScene(index);});
    }    
    public void loadLevel(int index,float duration)
    {
        Time.timeScale = 0;
        canvasGroup.alpha = 0;
        canvasGroup.DOFade(1,duration).SetUpdate(true).OnComplete(()=>{SceneManager.LoadScene(index);});
    }
}
