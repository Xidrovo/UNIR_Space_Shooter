using System.Collections;
using UnityEngine;

public class BombMovement : MonoBehaviour
{
    [SerializeField] private float speed = 6f;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float explosionDuration = 0.3f;
    [SerializeField] private float explosionHoldDuration = 0.1f;

    private Rigidbody2D rb;
    private CircleCollider2D circleCollider;
    private string ownerTag = "Player";
    private bool isExploding = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        circleCollider = GetComponent<CircleCollider2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        circleCollider.isTrigger = true;
    }

    public void Init(float direction)
    {
        speed = direction * speed;
    }

    private void Update()
    {
        if (isExploding) return;

        rb.linearVelocityY = speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isExploding
            || other.CompareTag(ownerTag)
            || other.CompareTag("PlayerBullet")
            || other.CompareTag("EnemyBullet")
            || other.CompareTag("Bomb"))
        {
            return;
        }

        StartCoroutine(ExplodeRoutine());
    }

    private IEnumerator ExplodeRoutine()
    {
        isExploding = true;
        rb.linearVelocity = Vector2.zero;

        float initialRadius = circleCollider.radius;

        if (explosionDuration > 0f)
        {
            float elapsed = 0f;
            while (elapsed < explosionDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / explosionDuration);
                circleCollider.radius = Mathf.Lerp(initialRadius, explosionRadius, t);
                yield return null;
            }
        }

        circleCollider.radius = explosionRadius;

        if (explosionHoldDuration > 0f)
        {
            yield return new WaitForSeconds(explosionHoldDuration);
        }
        else
        {
            yield return new WaitForFixedUpdate();
        }

        Destroy(gameObject);
    }
}
