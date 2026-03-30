using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GUITimer : MonoBehaviour
{
    private const string TIME_FORMAT_D = "{0:00}d {1:00}h {2:00}m {3:00}s";
    private const string TIME_FORMAT_H = "{0:00}h {1:00}m {2:00}s";
    private const string TIME_FORMAT_M = "{0:00}m {1:00}s";

    private WaitForSeconds waitOneSec = new WaitForSeconds(1);

    private DateTime countdownTimeTarget;
    private string countdownMergeText;

    public Text CountdownTextTarget { get; private set; }
    public TimeSpan Countdown { get; private set; }

    private void OnEnable()
    {
        StartCoroutine(Timer());
    }

    private IEnumerator Timer()
    {
        while (true)
        {
            ProcessCountdown();
            yield return waitOneSec;
        }
    }

    private void ProcessCountdown()
    {
        var time = this.countdownTimeTarget - DateTime.UtcNow;
        if (time <= TimeSpan.Zero)
        {
            time = TimeSpan.Zero;
        }
        Countdown = time;
        if (CountdownTextTarget != null)
        {
            if (time.Days > 0)
            {
                CountdownTextTarget.text = string.Format(this.countdownMergeText, string.Format(TIME_FORMAT_D, time.Days, time.Hours, time.Minutes, time.Seconds));
            }
            else if (time.Hours > 0)
            {
                CountdownTextTarget.text = string.Format(this.countdownMergeText, string.Format(TIME_FORMAT_H, time.Hours, time.Minutes, time.Seconds));
            }
            else if (time.TotalSeconds <= 0)
            {
                string dateText = countdownTimeTarget.ToLocalTime().ToString("dd. MMM");
                string timeText = countdownTimeTarget.ToLocalTime().ToString("t");
                CountdownTextTarget.text = string.Format(string.Format("| <b>{0}</b> {1}", dateText, timeText));
            }
            else
            {
                CountdownTextTarget.text = string.Format(this.countdownMergeText, string.Format(TIME_FORMAT_M, time.Minutes, time.Seconds));
            }
        }
    }

    public void StartCountdown(string countdownMergeText, DateTime targetDateTime, Text targetTextComponent)
    {
        this.countdownMergeText = countdownMergeText;
        this.countdownTimeTarget = targetDateTime;
        CountdownTextTarget = targetTextComponent;
        ProcessCountdown();
    }

    public void StopCountdown()
    {
        CountdownTextTarget = null;
    }
}
