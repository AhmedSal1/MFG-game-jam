using UnityEngine;
using TMPro;
using UnityEngine.Events;

public class Timer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text timerText;

    [Header("Settings")]
    [SerializeField, Min(0)] private float startTime = 60f;
    [SerializeField] private bool startOnAwake = true;

    [Header("Event")]
    public UnityEvent onTimerEnd;

    private float currentTime;
    private bool isRunning;

    public float curentTime => currentTime;
    public bool IsRunning => isRunning;

    private void Awake()
    {
        if (timerText == null)
        {
            timerText = GetComponent<TMP_Text>();
        }

        ResetTimer();
        isRunning = startOnAwake;
    }

    private void Update()
    {
        if (!isRunning) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            isRunning = false;
            UpdateText();
            onTimerEnd.Invoke();
            return;
        }

        UpdateText();
    }

    private void UpdateText()
    {
        if (timerText == null) return;

        timerText.text = FormatTime(currentTime);
    }

    private string FormatTime(float time)
    {
        time = Mathf.Max(0f, time);

        int minutes = (int)((time % 3600f) / 60f);
        int seconds = (int)(time % 60f);

        return $"{minutes:00}:{seconds:00}";
    }

    public void StartTimer() => isRunning = true;

    public void PauseTimer() => isRunning = false;

    public void ResetTimer()
    {
        currentTime = startTime;
        UpdateText();
    }

    public void AddTime(float seconds)
    {
        currentTime = Mathf.Max(0f, currentTime + seconds);
        UpdateText();
    }
}