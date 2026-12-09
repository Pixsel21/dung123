
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Brag : MonoBehaviour

{

    public Transform player; // получаем координаты игрока
    [SerializeField] public int hp = 1;
    [SerializeField] GameObject Vrag;
    [SerializeField] float distant = 5f;
    [SerializeField] GameObject coinPrefab;



    [SerializeField] float speed = 2f; // скорость

    
    void Start()
    {
        GameObject Player = GameObject.FindWithTag("Player"); // поиск игрокаа по тегу
        if (Player != null) 
        {
            player = Player.transform; // передаём трансформ
        }
    }

    private void FixedUpdate()
    {
        float distanci = Vector2.Distance(transform.position, player.position);
        if (distanci> distant)
        {
            Vector3 target = player.position; //  создание переменной 

            transform.position = Vector3.MoveTowards(
                transform.position,
                target,                              // вот это всё движение на игрока
                speed * Time.deltaTime);
        }
    }
        
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Cursor cursor = collision.gameObject.GetComponent<Cursor>(); // нанесение урона игроку

            cursor._hp -= 1;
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
