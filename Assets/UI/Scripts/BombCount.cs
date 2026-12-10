using UnityEngine;
using UnityEngine.UI;

public class BombCount : MonoBehaviour
{
    [SerializeField] private PlayerDataSO playerData;
    [SerializeField] private Image[] BombImage;

    private void OnEnable()
    {
        playerData.OnBombsChanged += UpdateBombsUI;
    }

    private void Start()
    {
        UpdateBombsUI(playerData.GetBombs());
    }

    private void OnDisable()
    {
        playerData.OnBombsChanged -= UpdateBombsUI;
    }

    private void UpdateBombsUI(int currentBombs)
    {
        for (int i = 0; i < BombImage.Length; i++)
        {
            BombImage[i].enabled = i < currentBombs;
        }
    }
}
