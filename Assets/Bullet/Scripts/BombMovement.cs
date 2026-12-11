using System.Collections;
using UnityEngine;

public class BombMovement : MonoBehaviour
{
    [SerializeField] private float speed = 6f;
    [SerializeField] private float explosionScale = 10f;
    [SerializeField] private float explosionDuration = 0.4f;

    private Rigidbody2D rb;
    private Animator animator;
    private string ownerTag = "Player";
    private bool isExploding = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        GetComponent<Collider2D>().isTrigger = true;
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
            || other.CompareTag("Bomb")
            || other.CompareTag("BossWaker"))
        {
            return;
        }

        StartCoroutine(ExplodeRoutine());
    }

    private IEnumerator ExplodeRoutine()
    {
        isExploding = true;
        rb.linearVelocity = Vector2.zero;
        animator.SetBool("explodes", true);

        Vector3 initialScale = transform.localScale;
        Vector3 targetScale = initialScale * explosionScale;

        float elapsed = 0f;
        while (elapsed < explosionDuration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = Vector3.Lerp(initialScale, targetScale, elapsed / explosionDuration);
            yield return null;
        }

        Destroy(gameObject);
    }
}
