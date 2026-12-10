using UnityEngine;
using System.Collections;

public class Fire : MonoBehaviour
{
    [SerializeField] GameObject BulletPrefab;
    [SerializeField] PlayerDataSO playerData;
    private bool canShoot = true;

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
        yield return new WaitForSeconds(playerData.getShotDelay());
        canShoot = true;
    }
}
