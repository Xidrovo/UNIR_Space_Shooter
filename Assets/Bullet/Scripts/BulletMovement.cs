using UnityEngine;

public class BulletMovement : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    private Rigidbody2D rb;

    private string ownerTag = "Player";
    private float damage = 1f;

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

    public void Init(float direction, float damage, string tag, string ownerTag)
    {
        speed = direction * speed;
        this.damage = damage;
        gameObject.tag = tag;
        this.ownerTag = ownerTag;
    }

    public float getDamage()
    {
        return damage;
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocityY = speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(ownerTag)
            || other.CompareTag("PlayerBullet")
            || other.CompareTag("EnemyBullet")
            || other.CompareTag("Bomb")
            || other.CompareTag("BossWaker"))
        {
            return;
        }

        Destroy(gameObject);
    }
}
