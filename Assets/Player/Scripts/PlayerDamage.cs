using System.Collections;
using UnityEngine;

public class PlayerDamage : MonoBehaviour
{
    [SerializeField] private PlayerDataSO playerData;
    [SerializeField] private PlayerAudio audioShot;
    [SerializeField] private float deathAnimationDuration = 2f;
    [SerializeField] private Color invulnerableColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private bool isInvulnerable = false;
    private bool isDying = false;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    private void OnEnable()
    {
        playerData.OnPlayerDied += HandlePlayerDied;
    }

    private void Start()
    {
        playerData.ResetHealth();
    }

    private void OnDisable()
    {
        playerData.OnPlayerDied -= HandlePlayerDied;
        isInvulnerable = false;
        RestoreColor();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDying || isInvulnerable) return;

        float damage;
        if (collision.CompareTag("EnemyBullet"))
        {
            damage = collision.GetComponent<BulletMovement>().getDamage();
        }
        else if (collision.CompareTag("Enemy"))
        {
            damage = 25f;
        }
        else
        {
            return;
        }

        StartCoroutine(InvulnerabilityRoutine());
        playHitSound();
        playerData.UpdateHealth(playerData.currentHealth - damage);
        playerData.LoseShotBoost();
    }

    private void HandlePlayerDied()
    {
        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        isDying = true;
        RestoreColor();
        GetComponent<Movement>().enabled = false;
        GetComponent<Fire>().enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

        animator.SetBool("isDead", true);
        yield return new WaitForSeconds(deathAnimationDuration);

        playerData.TriggerGameOver();
    }

    private IEnumerator InvulnerabilityRoutine()
    {
        isInvulnerable = true;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = invulnerableColor;
        }

        yield return new WaitForSeconds(playerData.GetInvulnerabilityTime());

        RestoreColor();
        isInvulnerable = false;
    }

    private void RestoreColor()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    private void playHitSound()
    {
        if (audioShot != null)
        {
            audioShot.PlayHit();
        }
    }
}
