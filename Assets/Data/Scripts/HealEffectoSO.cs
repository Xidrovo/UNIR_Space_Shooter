using UnityEngine;

[CreateAssetMenu(menuName = "Items/Effects/Heal")]
public class HealEffectoSO : ItemEffectSO
{
    [SerializeField] private PlayerDataSO playerData;
    [SerializeField] private float healAmount = 25f;

    public override void Apply(GameObject player)
    {
        playerData.UpdateHealth(playerData.currentHealth + healAmount);
    }
}
