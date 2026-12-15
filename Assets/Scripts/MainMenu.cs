using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void play()
    {
        ScreenFader.instance.loadLevel(1);
    }
    public void quit()
    {
        Application.Quit();
    }
}
