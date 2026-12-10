using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [SerializeField] private int health = 1;
    [SerializeField] private int damage = 1;
    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("BottomLimit"))
        {
            Destroy(gameObject);
        }

        if (collision.CompareTag("PlayerBullet"))
        {
            health--;
            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }

    public int getDamage()
    {
        return damage;
    }
}
