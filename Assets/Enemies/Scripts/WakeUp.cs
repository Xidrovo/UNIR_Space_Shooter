using UnityEngine;

public class WakeUp : MonoBehaviour
{
    [SerializeField] private MonoBehaviour[] scriptsToActivate;
    private EnemyStats enemyStats;
    private bool isBoss;
    private bool isAwake;

    private void Awake()
    {
        enemyStats = GetComponent<EnemyStats>();
        isBoss = enemyStats != null && enemyStats.IsEnemyBoss;

        // Asegura que empiecen dormidos por si se olvidó desmarcarlos en el Inspector
        SetScriptsActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isAwake) return;

        if (other.CompareTag("MainCamera") && !isBoss)
        {
            isAwake = true;
            SetScriptsActive(true);
        }

        if (other.CompareTag("BossWaker") && isBoss)
        {
            isAwake = true;
            SetScriptsActive(true);
        }
    }

    private void SetScriptsActive(bool state)
    {
        foreach (var script in scriptsToActivate)
        {
            if (script != null) script.enabled = state;
        }
    }
}
