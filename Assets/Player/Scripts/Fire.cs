using UnityEngine;
using System.Collections;

public class Fire : MonoBehaviour
{
    [SerializeField] GameObject BulletPrefab;
    [SerializeField] GameObject BombPrefab;
    [SerializeField] PlayerDataSO playerData;
    private bool canShoot = true;
    private bool throwBombDelay = true;
    private bool hasBombs = false;

    private void OnEnable()
    {
        playerData.OnBombsChanged += UpdateCanThrowBomb;
    }

    private void OnDisable()
    {
        playerData.OnBombsChanged -= UpdateCanThrowBomb;
    }

    public void shoot(Vector2 spawnPosition, PlayerAudio audioShot)
    {
        if (!canShoot) return;


        GameObject bullet = Instantiate(BulletPrefab, spawnPosition, Quaternion.identity);
        BulletMovement bulletMovement = bullet.GetComponent<BulletMovement>();
        if (audioShot != null)
        {
            audioShot.PlayShoot();
        }
        bulletMovement.Init(1f);
        canShoot = false;
        StartCoroutine(FireRoutine());
    }

    public void throwBomb(Vector2 spawnPosition, PlayerAudio audioBomb)
    {
        if (!throwBombDelay || !hasBombs) return;

        GameObject bomb = Instantiate(BombPrefab, spawnPosition, Quaternion.identity);
        BombMovement bombMovement = bomb.GetComponent<BombMovement>();
        playerData.AddBombs(-1);
        if (audioBomb != null)
        {
            audioBomb.PlayBomb();
        }
        bombMovement.Init(1f);
        throwBombDelay = false;
        StartCoroutine(BombRoutine());
    }

    private IEnumerator FireRoutine()
    {
        yield return new WaitForSeconds(playerData.getShotDelay());
        canShoot = true;
    }

    private IEnumerator BombRoutine()
    {
        yield return new WaitForSeconds(playerData.getShotDelay());
        throwBombDelay = true;
    }
    
    private void UpdateCanThrowBomb(int bombs)
    {
        hasBombs = bombs > 0;
    }
}
