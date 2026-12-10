using UnityEngine;

[CreateAssetMenu(menuName = "Items/Effects/Heal")]
public class HealEffectoSO : ItemEffectSO
{
    [SerializeField] private PlayerDataSO playerData;
    [SerializeField] private float healAmount = 25f;

    [SerializeField] private float lootPorcentageValue = 0.4f;

    public override float lootPorcentage()
    {
        if (playerData.currentHealth >= 90f) return 0f;

        if (playerData.currentHealth <= 10f) return 1f;
        
        return lootPorcentageValue;
    }

    public override void Apply(GameObject player)
    {
        playerData.UpdateHealth(playerData.currentHealth + healAmount);
    }
}
