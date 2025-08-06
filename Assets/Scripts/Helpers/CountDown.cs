using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CountDown : MonoBehaviour
{
    public float _countDownLength;
    public float _currentCountDownTime;

    public CountDown(float countDownLength)
    {
        _countDownLength = countDownLength;
        _currentCountDownTime = countDownLength;
    }

    public float GetAttackTime()
    {
        return _currentCountDownTime;
    }

    public bool DoAttackCooldown(bool t_isCoolDownActive)
    {
        bool isCoolDownComplete = false;
        if (t_isCoolDownActive)
        {
            if (_currentCountDownTime >= 0)
            {
                _currentCountDownTime -= Time.deltaTime;
                isCoolDownComplete = false;
            }
            else if (_currentCountDownTime <= 0)
            {
                isCoolDownComplete = true;
                _currentCountDownTime = _countDownLength;

            }
        }
        return isCoolDownComplete;
    }
}
