using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private PlayerDataSO playerData;
    private Slider healthSlider;

    private void Awake()
    {
        healthSlider = GetComponent<Slider>();
    }

    private void OnEnable()
    {
        playerData.OnHealthChanged += UpdateBar;
    }

    private void OnDisable()
    {
        playerData.OnHealthChanged -= UpdateBar;
    }

    private void UpdateBar(float currentHealth)
    {
        healthSlider.value = currentHealth / playerData.maxHealth;
    }
}
