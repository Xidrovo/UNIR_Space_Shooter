using UnityEngine;

public class Fire : MonoBehaviour
{
    [SerializeField] GameObject BulletPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void shoot(Vector2 spawnPosition)
    {
        GameObject bullet = Instantiate(BulletPrefab, spawnPosition, Quaternion.identity);
        BulletMovement bulletMovement = bullet.GetComponent<BulletMovement>();
        bulletMovement.Init(1f);
    }
}
