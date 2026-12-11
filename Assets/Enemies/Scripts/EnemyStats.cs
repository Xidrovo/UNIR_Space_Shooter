using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyStats : MonoBehaviour
{
    [SerializeField] private int health = 1;
    [SerializeField] private int damage = 1;
    [SerializeField] private int points = 10;
    [SerializeField] private bool isEnemyBoss = false;
    public bool IsEnemyBoss => isEnemyBoss;

    [SerializeField] private GameObject[] spawnItemPrefabs;
    [SerializeField] private PlayerDataSO playerData;
    private Rigidbody2D rb;
    private EnemyAudio enemyAudio;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyAudio = GetComponent<EnemyAudio>();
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

        if (collision.CompareTag("PlayerBullet") || collision.CompareTag("Bomb"))
        {
            health--;
            if (health <= 0)
            {
                if (enemyAudio != null)
                {
                    enemyAudio.PlayDeath();
                }

                spawnItem();
                playerData.AddScore(points);
                if (isEnemyBoss)
                {
                    playerData.AchieveVictory();
                    SceneManager.LoadScene("GameOver");
                }
                Destroy(gameObject);
            }
            else if (enemyAudio != null)
            {
                enemyAudio.PlayHit();
            }
        }
    }

    public int getDamage()
    {
        return damage;
    }

    void spawnItem()
    {
        if (spawnItemPrefabs.Length > 0)
        {
            foreach (GameObject item in spawnItemPrefabs)
            {
                OnPickUp pickup = item.GetComponent<OnPickUp>();
                if (pickup == null || pickup.ItemEffect == null) continue;

                int randomIndex = Random.Range(0, 100);
                float lootPercentage = pickup.ItemEffect.lootPorcentage();
                if (randomIndex < lootPercentage * 100)
                {
                    Instantiate(item, transform.position, Quaternion.identity);
                    break;
                }
            }
            
        }
    }
}
