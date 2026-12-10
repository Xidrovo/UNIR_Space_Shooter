using UnityEngine;

[CreateAssetMenu(menuName = "Items/Effects/ShotBoost")]
public class ShotBoost : ItemEffectSO
{
    [SerializeField] private float boostAmount = 0.1f;
    [SerializeField] private PlayerDataSO playerData;

    public override void Apply(GameObject player)
    {
        playerData.setShotDelay(playerData.getShotDelay() - boostAmount);
    }
}
