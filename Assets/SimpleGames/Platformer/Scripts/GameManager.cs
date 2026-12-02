using System.Collections;
using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool IsMuted;
    public float volumn;
    public Slider slider;
    public TextMeshProUGUI text;

    

    
    void Awake()
    {
        //Register myself to the static variable
        Instance = this;
        slider.value = volumn;

    }

    void Update()
    {
        
    }

    public void togglemute(bool mute)
    {
        AudioListener.volume = mute ? 0 : volumn;
        IsMuted = mute;
    }

    public void setvolumn(float desiredvolumn)
    {
        volumn = desiredvolumn;
        text.text = $"Volumn:{(desiredvolumn*100).ToString("F0")}%";

        if(IsMuted) return;
        AudioListener.volume = desiredvolumn;
    }
}
