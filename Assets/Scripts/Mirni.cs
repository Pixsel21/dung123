using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Mirni : MonoBehaviour
{
    [SerializeField] public int hp = 1;
    [SerializeField] float speed = 2f;
    [SerializeField] GameObject coinPrefab;
    Vector3 target;
   
    

    private void FixedUpdate()
    {
        transform.position = Vector3.MoveTowards(
                transform.position,
                   target,                        
                speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.1f)
        {
            PickNewTarget();
        }
    }
    void PickNewTarget()
    {
        // Случайная точка на экране (от 0 до 1 по X и Y)
        float randomX = Random.value;
        float randomY = Random.value;

        // Переводим в мировые координаты (глубина 10, как в Cursor)
        target = Camera.main.ViewportToWorldPoint(new Vector3(randomX, randomY, 10));
    }

    void Update()
    {
        Hp();
    }
    void Hp()
    {
        if (hp <= 0)
        {
            Destroy(gameObject);
            Instantiate(coinPrefab , transform.position, Quaternion.identity);
            return;

        }
    }
    }
