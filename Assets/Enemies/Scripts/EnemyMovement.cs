using UnityEngine;

public class EnemyMovement : MonoBehaviour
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
        fordwardMovement();
    }

    void fordwardMovement()
    {
        rb.linearVelocityY = -fordwardSpeed;
    }
}
