using UnityEngine;
using UnityEngine.UI;

public class ShootSpeed : MonoBehaviour
{
    [SerializeField] private PlayerDataSO playerData;
    [SerializeField] private Image[] speedBars;

    private void Awake()
    {
        if (speedBars == null || speedBars.Length == 0)
        {
            speedBars = GetComponentsInChildren<Image>(true);
        }
    }

    private void OnEnable()
    {
        playerData.OnShotDelayChanged += UpdateBar;
    }

    private void Start()
    {
        UpdateBar(playerData.getShotDelay());
    }

    private void OnDisable()
    {
        playerData.OnShotDelayChanged -= UpdateBar;
    }

    private void UpdateBar(float currentDelay)
    {
        if (speedBars == null || speedBars.Length == 0) return;

        float normalized = playerData.GetNormalizedAttackSpeed();
        int activeBars = Mathf.RoundToInt(normalized * (speedBars.Length - 1)) + 1;

        for (int i = 0; i < speedBars.Length; i++)
        {
            speedBars[i].enabled = i < activeBars;
        }
    }
}
