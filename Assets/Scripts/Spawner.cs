using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject Prefab;
    [SerializeField] float _interwal = 10f;
    [SerializeField] Vector2 _radius = new Vector2 ( 12, 0);
  
    
  
   
   
    private void Start()
    {
        InvokeRepeating(nameof(Spawn), _interwal, _interwal);
    }

    void Spawn()
    {
        Instantiate(Prefab, _radius ,Quaternion.identity);
    }
}
