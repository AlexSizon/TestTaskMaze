using System;
using UnityEngine;
using TMPro;

public sealed class StopwatchUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text timerText;

    [Header("Format")]
    [SerializeField] private string timeFormat = "mm':'ss'.'ff"; 
    [SerializeField] private bool autoStart = false;

    private float _elapsed;
    private bool _isRunning;

    private void Awake()
    {
        if (timerText == null)
        {
            timerText = GetComponent<TextMeshProUGUI>();
        }
    }

    private void Start()
    {
        if (autoStart)
            StartTimer();
        else
            UpdateText(0f);
    }

    private void Update()
    {
        if (!_isRunning) return;

        _elapsed += Time.deltaTime;
        UpdateText(_elapsed);
    }
    
    public void StartTimer()
    {
        _isRunning = true;
        Debug.Log("[StopwatchUI] Timer started.");
    }
    
    public void StopTimer()
    {
        _isRunning = false;
        Debug.Log($"[StopwatchUI] Timer stopped at {_elapsed:F2} seconds.");
    }

   
    public void ResetTimer()
    {
        _elapsed = 0f;
        UpdateText(0f);
    }

    public string GetStopwatchData()
    {
        return System.TimeSpan.FromSeconds(_elapsed).ToString(timeFormat);
    }

    private void UpdateText(float time)
    {
        if (timerText != null)
            timerText.text = System.TimeSpan.FromSeconds(time).ToString(timeFormat);
    }
}