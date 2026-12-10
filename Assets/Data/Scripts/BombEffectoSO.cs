using UnityEngine;

[CreateAssetMenu(menuName = "Items/Effects/Bomb")]
public class BombEffectoSO : ItemEffectSO
{
    [SerializeField] private PlayerDataSO playerData;
    [SerializeField] private int bombAmount = 1;

    [SerializeField] private float lootPorcentageValue = 0.4f;

    public override float lootPorcentage()
    {        
        return lootPorcentageValue;
    }

    public override void Apply(GameObject player)
    {
        playerData.AddBombs(bombAmount);
    }
}
