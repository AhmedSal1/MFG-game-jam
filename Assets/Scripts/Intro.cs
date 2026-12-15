using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class Intro : MonoBehaviour
{
    [SerializeField] VideoPlayer videoPlayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(intro());
    }
    void Update()
    {
        bool keyboardPressed = Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame;
        // bool mousePressed = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        if(keyboardPressed)
        {
            ScreenFader.instance.loadLevel(2);
        }
    }
    IEnumerator intro()
    {
        yield return new WaitForSeconds((float)videoPlayer.length);
        ScreenFader.instance.loadLevel(2);
    }
}
