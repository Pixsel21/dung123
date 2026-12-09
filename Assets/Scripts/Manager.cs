using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;  // Синглтон

    [SerializeField] TextMeshProUGUI text;  // ← сюда перетащишь текст (это на сцене!)
    private int score = 0;

    void Awake()
    {
        Instance = this;  // Запоминаем себя
    }

    public void AddScore()
    {
        score++;
        text.text = "Очки: " + score;
    }
}