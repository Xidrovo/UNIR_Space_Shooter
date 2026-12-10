using UnityEngine;

public class OnPickUp : MonoBehaviour
{
    [SerializeField] private ItemEffectSO itemEffect;
    public ItemEffectSO ItemEffect => itemEffect;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            itemEffect.Apply(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
