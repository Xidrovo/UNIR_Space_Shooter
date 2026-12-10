using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDamage : MonoBehaviour
{
    [SerializeField] PlayerDataSO playerData;
    [SerializeField] private PlayerAudio audioShot;

    private bool isInvulnerable = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerData.ResetHealth();
    }

    private void OnDisable()
    {
        isInvulnerable = false;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyBullet") || collision.CompareTag("Enemy"))
        {
            if (isInvulnerable) return;

            StartCoroutine(InvulnerabilityRoutine());

            float damage = 0f;
            if (collision.CompareTag("EnemyBullet"))
            {
                BulletMovement bullet = collision.GetComponent<BulletMovement>();
                damage = bullet.getDamage();
            }
            else if (collision.CompareTag("Enemy"))
            {
                damage = 25f;
            }
            playHitSound();
            playerData.UpdateHealth(playerData.currentHealth - damage);
            playerData.resetShotDelay();
        }
    }

    private IEnumerator InvulnerabilityRoutine()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(playerData.GetInvulnerabilityTime());
        isInvulnerable = false;
    }

    void playHitSound()
    {
        if (audioShot != null)
        {
            audioShot.PlayHit();
        }
    }
}
