using UnityEngine;

public class WakeUp : MonoBehaviour
{
    [SerializeField] private MonoBehaviour[] scriptsToActivate;
    private bool isAwake;

    private void Awake()
    {
        // Asegura que empiecen dormidos por si se olvidó desmarcarlos en el Inspector
        SetScriptsActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isAwake) return;

        if (other.CompareTag("MainCamera"))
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
