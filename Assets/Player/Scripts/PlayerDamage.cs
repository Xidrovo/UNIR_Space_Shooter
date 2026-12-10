using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDamage : MonoBehaviour
{
    [SerializeField] PlayerDataSO playerData;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerData.ResetHealth();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyBullet"))
        {
            BulletMovement bullet = collision.GetComponent<BulletMovement>();
            playerData.UpdateHealth(playerData.currentHealth - bullet.getDamage());
            playerData.resetShotDelay();
        }
    }
}
