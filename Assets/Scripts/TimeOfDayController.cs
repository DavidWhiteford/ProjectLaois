using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
public class TimeOfDayController : MonoBehaviour
{
    public enum TimeSpan
    {
        none,
        slow,
        medium,
        fast
    }
    public TimeSpan timeSpan;

    public enum Days
    {
        Sunday,
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
    };
    public Days Day = Days.Sunday;
    public float _seconds = 0;
    public int _minutes = 0;
    public float _hours = 0.0f;
    public int _dayspassed = 0;
    public int _timePassSpeed = 100;
    public float _tick;
    public float _darknessIncreaseVal;
    public List<GameObject> _levelLights;

    //public GameObject _playerLineOfSight;
    public Text _timeMinsText;
    public Text _timeHrsText;

    int _maxSecsMins;
    public bool _pauseTime;
    public Volume _postProccessingVolume;
    // Start is called before the first frame update
    void Start()
    {
        _maxSecsMins = 60;
        _dayspassed = 0;
        _pauseTime = false;
        //Temp for testing
        _hours = 19;
        _darknessIncreaseVal = 0.001f;
        _postProccessingVolume = gameObject.GetComponent<Volume>();
    }

    // Update is called once per frame
    void Update()
    {
        if(timeSpan != TimeSpan.none)
        {
            TimeCalculation();
        }
        CheckDay();
    }
    void CheckDay()
    {
        switch (_dayspassed)
        {
            case 0:
                Day = Days.Sunday;
                break;
            case 1:
                Day = Days.Monday;
                break;  
            case 2:
                Day = Days.Tuesday;
                break;
            case 3:
                Day = Days.Wednesday;
                break;
            case 4:
                Day = Days.Thursday;
                break;
            case 5:
                Day = Days.Saturday;
                break;
            case 6:
                Day = Days.Sunday;
                break;
        }
    }

    public Days GetCurrentDay()
    {
        return Day;
    }

    void TimeCalculation()
    {
        _seconds += _timePassSpeed * Time.deltaTime;
        if(_seconds >= _maxSecsMins)
        {
            _seconds = 0;
            _minutes++;
        }
        else if(_minutes >= _maxSecsMins)
        {
            _minutes = 0;
            _hours++;
        }
        else if(_hours >= 24)
        {
            _hours = 0;
            _dayspassed++;
        }
        else if(_dayspassed >= 6)
        {
            _dayspassed = 0;
        }
        _timeMinsText.text = _minutes.ToString();
        _timeHrsText.text = _hours.ToString();
        DayNightControl();
    }
    void DayNightControl()
    {
        if(_hours >= 21 )
        {
            if (_postProccessingVolume.weight < 1)
            {
                _postProccessingVolume.weight = _postProccessingVolume.weight + _darknessIncreaseVal;
            }
            else if (_postProccessingVolume.weight > 0.7000f)
            {
                foreach(GameObject lights in _levelLights)
                {
                    lights.SetActive(true);
                }
                //_playerLineOfSight.SetActive(true);
            }
            
        }
        else if(_hours >= 6)
        {
            if (_postProccessingVolume.weight > 0)
            {
                _postProccessingVolume.weight = _postProccessingVolume.weight - _darknessIncreaseVal;
            }
            else if(_postProccessingVolume.weight < 0.7000f)
            {
                foreach (GameObject lights in _levelLights)
                {
                    lights.SetActive(false);
                }
                //_playerLineOfSight.SetActive(false);
            }
        }
    }
    public void SetPauseTime(bool t_pauseTime)
    {
        _pauseTime = t_pauseTime;
    }
    public void SetTimeToAdd(int t_timeToAddHrs, int t_timeToAddMins, int t_timeToAddSecs)
    {
        _hours += t_timeToAddHrs;
        _minutes += t_timeToAddMins;
        _seconds += t_timeToAddSecs;
    }
    public float GetCurrentHour()
    {
        return _hours;
    }
}
