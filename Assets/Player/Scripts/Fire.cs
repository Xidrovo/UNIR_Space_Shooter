using UnityEngine;
using System.Collections;

public class Fire : MonoBehaviour
{
    [SerializeField] GameObject BulletPrefab;
    private bool canShoot = true;
    [SerializeField] private float shootDelay = 0.5f;

    public void shoot(Vector2 spawnPosition)
    {
        if (!canShoot) return;

        GameObject bullet = Instantiate(BulletPrefab, spawnPosition, Quaternion.identity);
        BulletMovement bulletMovement = bullet.GetComponent<BulletMovement>();
        bulletMovement.Init(1f);
        canShoot = false;
        StartCoroutine(FireRoutine());
    }

    private IEnumerator FireRoutine()
    {
        yield return new WaitForSeconds(shootDelay);
        canShoot = true;
    }
}
