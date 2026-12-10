using UnityEngine;

public abstract class ItemEffectSO : ScriptableObject
{
    public abstract void Apply(GameObject player);

    public abstract float lootPorcentage();
}