using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PausBtn : MonoBehaviour
{
    [SerializeField] Button button;
 
    void Start()
    {
        button.onClick.AddListener(Stop);
        
    }


    void Stop()
    {
        Time.timeScale = 0;
    }
}
