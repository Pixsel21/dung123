using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Buletvrag : MonoBehaviour
{
    [SerializeField] float sped = 10;
    Transform target;
    private Vector3 targetPosition;
    [SerializeField] float taimer = 7f;
    void Start()
    {

        

        GameObject player = GameObject.FindGameObjectWithTag("Player"); // поск игрока по тегу
        if (player != null)
        {
            target = player.transform; // присваенивое координат
            targetPosition = target.position;
            Destroy(gameObject, taimer);
        }
        else
        {
            Destroy(gameObject);
        }


    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            {
                Cursor cursor = collision.gameObject.GetComponent<Cursor>(); // нанесение урона игроку

                Destroy(gameObject);
                cursor._hp -= 1;
                return;

            }
            
        }
        
    }
    private void FixedUpdate()
    {


        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,                        // вот это всё движение на игрока
            sped * Time.deltaTime);

    
    }

}
