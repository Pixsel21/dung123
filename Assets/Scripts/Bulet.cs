using UnityEngine;

public class Bulet : MonoBehaviour
{
    [SerializeField] float sped = 10;
    [SerializeField] float taimer = 2f;
    [SerializeField] LineRenderer line;

    Transform target;
    Vector3 lineStart;

   
    private SpriteRenderer sr;

    public void SetTarget(Transform newTarget, Vector3 start)
    {
        target = newTarget;
        lineStart = start;
    }

    void Start()
    {
       
        sr = GetComponent<SpriteRenderer>();

        Destroy(gameObject, taimer);
    }

    void Update()
    {
        if (target == null)
        {
            FindNearestEnemy();
            lineStart = transform.position;
        }

        if (target != null && line != null)
        {
            line.SetPosition(0, lineStart);
            line.SetPosition(1, target.position);
        }
    }

    void FixedUpdate()
    {
        if (target != null)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target.position,
                sped * Time.deltaTime
            );

           
            if (target.position.x > transform.position.x)
                sr.flipX = true;  
            else
                sr.flipX = false;  
        }
    }

    void FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform nearest = null;
        float minDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = enemy.transform;
            }
        }
        target = nearest;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Brag brag = collision.gameObject.GetComponent<Brag>();
            if (brag != null) brag.hp -= 1;

            Sword sword = collision.gameObject.GetComponent<Sword>();
            if (sword != null) sword.hp -= 1;

            Mirni mirni = collision.gameObject.GetComponent<Mirni>();
            if (mirni != null) mirni.hp -= 1;

            Destroy(gameObject);
        }
    }
}