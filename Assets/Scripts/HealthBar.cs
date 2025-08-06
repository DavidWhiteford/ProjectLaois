using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider m_slider;

    public void SetMaxHealth(int t_maxHealth)
    {
        m_slider.maxValue = t_maxHealth;
    }

    public void SetHealth(int t_health)
    {
        m_slider.value = t_health;
    }
    
   
}
