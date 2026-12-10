using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseGameObject;
    bool paused = false;
    void Update()
    {
        if(InputManger.pauseWasPressed)
        {
            pause();
        }
    }

    void pause()
    {
        if(paused)
        {
            paused = false;
            pauseGameObject.SetActive(false);
            Time.timeScale = 1;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            paused = true;
            pauseGameObject.SetActive(true);
            Time.timeScale = 0;
            
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
