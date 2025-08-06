using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeToLive
{
    public bool isTimerAtZero = false;
    public bool isPaused = true;

    public float currentTime = 0.0f;
    public float timerTime = 0.0f;
    float timerChangeVal = 1.0f;
 
    public TimeToLive(float t_timerTime, float t_currentTime, bool t_isTimerAtZero)
    {
        timerTime = t_timerTime;
        currentTime = t_currentTime;
        isTimerAtZero = t_isTimerAtZero;
    }

    public void CountDownTimer()
    {
        if (!isPaused)
        {
            if (currentTime >= 0.0f)
            {
                currentTime = currentTime - timerChangeVal * Time.deltaTime;
            }
            else if(currentTime <= 0.0f)
            {
                currentTime = 0.0f;
                isTimerAtZero = true;
            }
        }
    }
    
    public void CountUpTimer()
    {

    }
}
