using UnityEngine;

public abstract class ItemEffectSO : ScriptableObject
{
    [SerializeField] private AudioClip pickupClip;
    public AudioClip PickupClip => pickupClip;

    public abstract void Apply(GameObject player);

    public abstract float lootPorcentage();
}