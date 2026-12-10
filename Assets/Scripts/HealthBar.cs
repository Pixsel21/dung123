using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] Image fillImage; 
    [SerializeField] int maxHp = 10;   
    private int currentHp;

    void Start()
    {
        currentHp = maxHp;
        UpdateBar();
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;
        if (currentHp < 0) currentHp = 0;
        UpdateBar();
    }

    void UpdateBar()
    {
        
        fillImage.fillAmount = (float)currentHp / maxHp;
    }
}