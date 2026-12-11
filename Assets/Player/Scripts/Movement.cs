using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [Header("Player Attributes")]
    [SerializeField] private float horizontalSpeed = 5f;
    [SerializeField] private float fordwardSpeed = 5f;
    [SerializeField] private Transform fireSpawnPosition;

    [Header("Player Sound Effects")]
    [SerializeField] private PlayerAudio playerAudio;

    [Header("Player Actions")]
    [SerializeField] InputActionReference Move;
    [SerializeField] InputActionReference Shot;
    [SerializeField] InputActionReference Bomb;
    [SerializeField] InputActionReference DashUp;
    [SerializeField] InputActionReference DashDown;
    private Rigidbody2D rb;
    private Ability ability;
    private Fire fire;
    private bool isShooting = false;
    private bool blockedLeft = false;
    private bool blockedRight = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ability = GetComponent<Ability>();
        fire = GetComponent<Fire>();

        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void OnEnable()
    {
        Move.action.Enable();
        Shot.action.Enable();
        DashUp.action.Enable();
        DashDown.action.Enable();
        Bomb.action.Enable();

        Move.action.started += OnMove;
        Move.action.performed += OnMove;
        Move.action.canceled += OnMove;

        Shot.action.started += OnShotStarted;
        Shot.action.canceled += OnShotCanceled;
        Bomb.action.started += OnBomb;
        DashUp.action.started += OnDashUp;
        DashDown.action.started += OnDashDown;
    }

    private void OnDashUp(InputAction.CallbackContext context)
    {
        ability.dashUp(playerAudio);
    }

    private void OnDashDown(InputAction.CallbackContext context)
    {
        ability.dashDown(playerAudio);
    }

    private void OnShotStarted(InputAction.CallbackContext context)
    {
        isShooting = true;
        fire.shoot(fireSpawnPosition.position, playerAudio);
    }

    private void OnShotCanceled(InputAction.CallbackContext context)
    {
        isShooting = false;
    }

    private void OnBomb(InputAction.CallbackContext context)
    {
        fire.throwBomb(fireSpawnPosition.position, playerAudio);
    }

    private void Update()
    {
        if (isShooting)
        {
            fire.shoot(fireSpawnPosition.position, playerAudio);
        }
    }

    private void FixedUpdate()
    {
        HorizontalMovement();
        fordwardMovement();
    }

    Vector2 rawMovement;
    private void OnMove(InputAction.CallbackContext context)
    {
        rawMovement = context.ReadValue<Vector2>();
    }

    private void HorizontalMovement()
    {
        float moveX = rawMovement.x;
        if ((moveX < 0f && blockedLeft) || (moveX > 0f && blockedRight))
        {
            moveX = 0f;
        }
        rb.linearVelocityX = moveX * horizontalSpeed;
    }

    void fordwardMovement()
    {
        rb.linearVelocityY = fordwardSpeed + ability.getAcceleration();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("HorizontalBoundary")) return;

        if (other.bounds.center.x < transform.position.x)
        {
            blockedLeft = true;
        }
        else
        {
            blockedRight = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("HorizontalBoundary")) return;

        if (other.bounds.center.x < transform.position.x)
        {
            blockedLeft = false;
        }
        else
        {
            blockedRight = false;
        }
    }
    
    void OnDisable()
    {
        Move.action.Disable();
        Shot.action.Disable();
        Bomb.action.Disable();
        DashUp.action.Disable();
        DashDown.action.Disable();

        Move.action.started -= OnMove;
        Move.action.performed -= OnMove;
        Move.action.canceled -= OnMove;

        isShooting = false;
        rawMovement = Vector2.zero;
        blockedLeft = false;
        blockedRight = false;

        Shot.action.started -= OnShotStarted;
        Shot.action.canceled -= OnShotCanceled;
        Bomb.action.started -= OnBomb;
        DashUp.action.started -= OnDashUp;
        DashDown.action.started -= OnDashDown;
    }
}
