using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Exit_menu : MonoBehaviour
{
    [SerializeField] Button exitButton;
   
    void Start()
    {
        exitButton.onClick.AddListener(exit_menu);
    }

 void exit_menu()
    {
        SceneManager.LoadScene("Menu");
    }
   
}
