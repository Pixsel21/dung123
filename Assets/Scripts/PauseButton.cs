using UnityEngine;
using UnityEngine.UI;

public class PauseButton : MonoBehaviour  // ✅ Переименовали
{
    [SerializeField] Button button;  // Теперь Unity понимает, что это UI.Button

    void Start()
    {
        button.onClick.AddListener(StopTheTime);
    }

    private void StopTheTime()
    {
        Time.timeScale = 0f;  // Останавливаем время
    }
}