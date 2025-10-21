using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SliderBar : MonoBehaviour
{
    public Slider m_slider;

    public void SetMaxSlider(int t_maxHealth)
    {
        m_slider.maxValue = t_maxHealth;
    }

    public void SetSlider(int t_health)
    {
        m_slider.value = t_health;
    }
    
   
}
