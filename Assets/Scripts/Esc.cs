using UnityEngine;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;  
    private bool isPaused = false;

    void Update()
    {
       
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame(); 
            }
            else
            {
                PauseGame();   
            }
        }
    }

    
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;  

     
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(true);
        }
    }

    
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;  

        
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
        }
    }
}