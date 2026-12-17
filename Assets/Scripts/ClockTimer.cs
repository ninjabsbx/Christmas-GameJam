using System;
using TMPro;
using UnityEngine;

public class ClockTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI hourText;
    [SerializeField] private TextMeshProUGUI minuteText;

    public int currentTime = 700;
    private decimal hours;
    private decimal minutes;

    private void OnEnable() => TimeEvents.OnAdvanceTime += UpdateTime;
    private void OnDisable() => TimeEvents.OnAdvanceTime -= UpdateTime;

    private void Start()
    {
        FindTime();
        DisplayTime();
    }

    private void FindTime()
    {
        hours = Math.Truncate((decimal)currentTime / 60);
        minutes = currentTime % 60;
    }

    private void DisplayTime()
    {
        hourText.text = hours.ToString("00");
        minuteText.text = minutes.ToString("00");
    }

    private void UpdateTime(int timeChange)
    {
        currentTime = (currentTime + timeChange) % 720;
        FindTime();
        DisplayTime();
    }
}
