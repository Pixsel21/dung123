using UnityEngine;

public class SpawnerBulet : MonoBehaviour
{
    [SerializeField] GameObject buletPrefab;
    [SerializeField] float interval = 5f;
    [SerializeField] float radius = 5f;

    void Start()
    {
        
        float bonus = 0f;
        if (CurrencyManager.Instance != null)
        {
            bonus = CurrencyManager.Instance.bonusAttackSpeed;
        }

        
        float finalInterval = Mathf.Max(0.5f, interval - bonus);

        InvokeRepeating(nameof(Spawn), 1f, finalInterval);
    }

    void Spawn()
    {
        // Находим ближайшего врага в радиусе
        Transform nearest = FindNearestEnemy();

        if (nearest != null)
        {
            // Создаём пулю
            GameObject bullet = Instantiate(buletPrefab, transform.position, Quaternion.identity);

            // Передаём пуле цель и позицию начала луча
            Bulet bulletScript = bullet.GetComponent<Bulet>();
            if (bulletScript != null)
            {
                bulletScript.SetTarget(nearest, transform.position);
            }
        }
    }

    Transform FindNearestEnemy()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, radius);
        Transform nearest = null;
        float minDist = Mathf.Infinity;

        foreach (Collider2D enemy in enemies)
        {
            if (enemy.CompareTag("Enemy"))
            {
                float dist = Vector2.Distance(transform.position, enemy.transform.position);
                if (dist < minDist)
                {
                    minDist = dist;
                    nearest = enemy.transform;
                }
            }
        }
        return nearest;
    }
}