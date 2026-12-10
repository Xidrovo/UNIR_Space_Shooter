using UnityEngine;
using System;

[CreateAssetMenu(fileName = "PlayerDataSO", menuName = "Player/PlayerDataSO")]
public class PlayerDataSO : ScriptableObject
{
    public float maxHealth = 100f;
    public float currentHealth = 100f;
    private bool isDead = false;

    private float shotDelay = 0.5f;
    private float baseShotDelay = 0.5f;

    public event Action<float> OnHealthChanged;
    public event Action OnPlayerDied;

    public void UpdateHealth(float newHealth)
    {
        if (isDead) return;
        
        currentHealth = Mathf.Clamp(newHealth, 0f, maxHealth);
        OnHealthChanged?.Invoke(currentHealth);

        if (currentHealth <= 0f)
        {
            isDead = true;
            OnPlayerDied?.Invoke();
        }
    }

    public void ResetHealth()
    {
        isDead = false;
        UpdateHealth(maxHealth);
    }

    public void setShotDelay(float newDelay)
    {
        shotDelay = Mathf.Max(0.1f, newDelay);
    }

    public float getShotDelay()
    {
        return shotDelay;
    }

    public void resetShotDelay()
    {
        shotDelay = baseShotDelay;
    }
}
