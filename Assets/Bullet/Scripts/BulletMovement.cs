using UnityEngine;

public class BulletMovement : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    // Direction is 1 for player and -1 for enemies.
    public void Init(float direction)
    {
        speed = direction * speed;
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocityY = speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Bullet hit: " + other.tag);
        Destroy(gameObject);
    }
}
