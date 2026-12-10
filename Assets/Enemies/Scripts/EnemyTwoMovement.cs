using UnityEngine;

public class EnemyTwoMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private float fordwardSpeed = 5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        horizontalMovement();
    }

    void horizontalMovement()
    {
        rb.linearVelocityX = -fordwardSpeed;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("HorizontalBoundary"))
        {
            Debug.Log("HorizontalBoundary" + fordwardSpeed);
            fordwardSpeed = -fordwardSpeed;
        }
    }
}
