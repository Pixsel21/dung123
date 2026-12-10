using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sword : MonoBehaviour
{
    Transform player;
    [SerializeField] public int  hp = 3;
    [SerializeField] float sped = 3;
    [SerializeField] float silaotk = 0.0001f;
   

    [SerializeField] GameObject coinPrefab;

    void Start()
    {
        GameObject Player = GameObject.FindGameObjectWithTag("Player");
        if (Player != null)
        {
            player = Player.transform;
        }
    }


    private void FixedUpdate()
    {
       

        Vector3 target = player.position;
      
       

        transform.position = Vector3.MoveTowards(
                transform.position,
                target,                              // вот это всё движение на игрока
                sped * Time.deltaTime);

        Vector2 direction = (player.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Cursor cursor = collision.gameObject.GetComponent<Cursor>(); // нанесение урона игроку

            cursor._hp -= 1;

            cursor.knockback = (collision.transform.position - transform.position).normalized * silaotk;


        }
    }
    void Hp()
    {
        if (hp <= 0)
        {
            Destroy(gameObject);
            Instantiate(coinPrefab ,transform.position, Quaternion.identity);
            return;

        }

    }
    private void Update()
    {
        Hp();
    }
}
