using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerBRP : MonoBehaviour
{
    [SerializeField] GameObject buletPrefab;
    [SerializeField] float interval = 5f;
    [SerializeField] float rasius = 7;

    void Start()
    {
        InvokeRepeating(nameof(Spawn), 1f, interval);
    }


    void Spawn()
    {
        Collider2D[] Players = Physics2D.OverlapCircleAll(transform.position, rasius);
        foreach (Collider2D player in Players )
        {
            if (player.CompareTag("Player"))
            {
                Instantiate(buletPrefab, transform.position, Quaternion.identity);
                return;
            }
        }
       
    }
}
