using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class Cursor : MonoBehaviour
{
  
    [SerializeField] float _sped = 3f;
    [SerializeField] public int _hp = 5;
    public Vector3 knockback = Vector3.zero;
    Vector3 _pos;
    

    private SpriteRenderer sr;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        
        if (CurrencyManager.Instance != null)
        {
            _hp += CurrencyManager.Instance.bonusHp;
            _sped += CurrencyManager.Instance.bonusMoveSpeed;
        }
    }
    void Update()
    {

        _pos = Input.mousePosition;
        _pos.z = 10;
        Vector3 _worldpos = Camera.main.ScreenToWorldPoint(_pos);
        transform.position += knockback;
        knockback *= 0.1f;
        transform.position = Vector3.MoveTowards(transform.position, _worldpos, _sped * Time.deltaTime);
        if (_worldpos.x > transform.position.x)
            GetComponent<SpriteRenderer>().flipX = false; 
        else
            GetComponent<SpriteRenderer>().flipX = true;
        Hp();

    }
    void Hp()
    {
        if (_hp <=0)
        {
            Destroy(gameObject);
            SceneManager.LoadScene("Drevo");

            return;
        }
        

    }
}