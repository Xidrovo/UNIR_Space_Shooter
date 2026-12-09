using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] private float horizontalSpeed = 5f;
    [SerializeField] private float fordwardSpeed = 5f;
    private Rigidbody2D rb;
    private Ability ability;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ability = GetComponent<Ability>();

        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void FixedUpdate()
    {
        if (Keyboard.current.aKey.isPressed)
        {
            rb.linearVelocityX = -horizontalSpeed;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            rb.linearVelocityX = horizontalSpeed;
        }
        else
        {
            rb.linearVelocityX = 0;
        }

        fordwardMovement();
    }

    void fordwardMovement()
    {
        rb.linearVelocityY = fordwardSpeed + ability.getAcceleration();
    }
    
}
