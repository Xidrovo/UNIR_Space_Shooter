using System.Collections;
using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    [SerializeField] GameObject BulletPrefab;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private string bulletTag = "EnemyBullet";
    [SerializeField] private float shootDelay = 0.5f;

    private EnemyStats stats;
    private EnemyAudio enemyAudio;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stats = GetComponent<EnemyStats>();
        enemyAudio = GetComponent<EnemyAudio>();
        StartCoroutine(ShootRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator ShootRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(shootDelay);
            shoot();
        }
    }

    private void shoot()
    {
        GameObject bullet = Instantiate(BulletPrefab, transform.position, Quaternion.identity);
        BulletMovement bulletMovement = bullet.GetComponent<BulletMovement>();
        bulletMovement.Init(-1f, stats.getDamage(), bulletTag, gameObject.tag);

        if (enemyAudio != null)
        {
            enemyAudio.PlayShoot();
        }
    }
}
