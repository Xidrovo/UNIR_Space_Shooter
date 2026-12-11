using UnityEngine;
using System;

[CreateAssetMenu(fileName = "PlayerDataSO", menuName = "Player/PlayerDataSO")]
public class PlayerDataSO : ScriptableObject
{
    [Header("Health Attributes")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;
    [SerializeField] private float invulnerabilityTime = 0.5f;
    private bool isDead = false;

    [Header("Shot Attributes")]
    [SerializeField] private float shotDelay = 0.5f;
    [SerializeField] private float baseShotDelay = 0.5f;
    [SerializeField] private float minShotDelay = 0.1f;
    [SerializeField] private float shotDelayStep = 0.1f;
    [SerializeField] private int bombs = 0;
    [SerializeField] public int initialBombs = 0;

    private bool isVictory = false;
    
    private int score = 0;
    
    public event Action<float> OnHealthChanged;
    public event Action<float> OnShotDelayChanged;
    public event Action<int> OnScoreChanged;
    public event Action<int> OnBombsChanged;
    public event Action OnPlayerDied;
    public event Action OnGameOver;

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

    public void TriggerGameOver()
    {
        OnGameOver?.Invoke();
    }

    public void setShotDelay(float newDelay)
    {
        shotDelay = Mathf.Clamp(newDelay, minShotDelay, baseShotDelay);
        OnShotDelayChanged?.Invoke(shotDelay);
    }

    public float getShotDelay()
    {
        return shotDelay;
    }

    public float GetNormalizedAttackSpeed()
    {
        return Mathf.InverseLerp(baseShotDelay, minShotDelay, shotDelay);
    }

    public void resetShotDelay()
    {
        shotDelay = baseShotDelay;
        OnShotDelayChanged?.Invoke(shotDelay);
    }

    public void LoseShotBoost()
    {
        setShotDelay(shotDelay + shotDelayStep);
    }

    public void AddScore(int points)
    {
        score += points;
        OnScoreChanged?.Invoke(score);
    }

    public void AddBombs(int amount)
    {
        bombs = Math.Clamp(bombs + amount, 0, 3);
        OnBombsChanged?.Invoke(bombs);
    }

    public int GetBombs()
    {
        return bombs;
    }

    public void resetBombs()
    {
        bombs = initialBombs;
        OnBombsChanged?.Invoke(bombs);
    }

    public int GetScore()
    {
        return score;
    }

    public void ResetScore()
    {
        score = 0;
        OnScoreChanged?.Invoke(score);
    }

    public float GetInvulnerabilityTime()
    {
        return invulnerabilityTime;
    }

    public bool isVictoryAchieved()
    {
        return isVictory;
    }

    public void AchieveVictory()
    {
        isVictory = true;
    }

    public void resetVictory()
    {
        isVictory = false;
    }
}
