using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu Instance;

    [SerializeField] private GameObject pauseGameObject;

    public bool IsPaused;
    private bool menuVisible;
    [SerializeField] AudioReverbFilter filter;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        pauseGameObject.SetActive(false);
    }

    void Update()
    {
        if (!InputManger.pauseWasPressed) return;

        if (IsPaused && !menuVisible) return;

        if (IsPaused) Resume();
        else Pause(true);
    }

    public void Pause(bool showMenu = true)
    {
        if (IsPaused) return;

        IsPaused = true;
        menuVisible = showMenu;
        pauseGameObject.SetActive(showMenu);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        filter.enabled = true;
    }

    public void Resume()
    {
        if (!IsPaused) return;

        IsPaused = false;
        menuVisible = false;
        pauseGameObject.SetActive(false);

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        filter.enabled = false;
    }
}