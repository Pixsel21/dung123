using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class Cursor : MonoBehaviour
{
    [SerializeField] GameObject _Player;
    [SerializeField] float _sped = 3f;
    [SerializeField] public int _hp = 5;
    Vector3 _pos;

    void Update()
    {

        _pos = Input.mousePosition;
        _pos.z = 10;
        Vector3 _worldpos = Camera.main.ScreenToWorldPoint(_pos);
        transform.position = Vector3.MoveTowards(transform.position, _worldpos, _sped * Time.deltaTime);
        if (_worldpos.x > transform.position.x)
            GetComponent<SpriteRenderer>().flipX = false; 
        else
            GetComponent<SpriteRenderer>().flipX = true;
        Hp();

    }
    void Hp()
    {
        if (_hp <0)
        {
            Destroy(gameObject);
            Time.timeScale = 0f;
            return;
        }
        

    }
}