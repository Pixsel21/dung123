using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayBtn : MonoBehaviour
{
    [SerializeField] Button playbatton;
    
    void Start()
    {
        playbatton.onClick.AddListener(Play); 
    }

    
    void Play()
    {
        Time.timeScale = 1;
    }
}
