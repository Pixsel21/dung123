using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GoButon : MonoBehaviour
{
    [SerializeField] Button button;
   
    void Start()
    {
        button.onClick.AddListener(Go);
    }

  void  Go()
    {
        Time.timeScale = 1f;
    }
    
}
