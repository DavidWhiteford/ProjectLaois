using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Timer
{
    public event Action OnTimerDone;

    float startTime;
    float duration;
    float targetTime;

    bool isTimerActive;

    public Timer(float duration)
    {
        this.duration = duration;
    }

    public void StartTimer()
    {
        startTime = Time.time;
        targetTime = startTime + duration;    
        isTimerActive = true;
    }

    public void StopTimer()
    {
        isTimerActive = false;
    }

    public void Tick()
    {
        if(!isTimerActive)
        {
            return;
        }

        if(Time.time >= targetTime)
        {
            OnTimerDone?.Invoke();
            StopTimer();
        }
    }
}

