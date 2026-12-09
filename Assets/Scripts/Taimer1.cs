using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Taimer : MonoBehaviour
{
    [SerializeField] float gameTime = 10; 
   [SerializeField] TMPro.TextMeshProUGUI textpanel;
   
    void Start()
    {
 
    }

    
    void Update()
    {
        gameTime -= Time.deltaTime;  
        if (gameTime <= 0)
        {
            Time.timeScale = 0;
           
        }
        UpdateText();

    }

    void UpdateText()
    {
        int minutes = Mathf.FloorToInt(gameTime / 60);  
        int seconds = Mathf.FloorToInt(gameTime % 60);  
        textpanel.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
