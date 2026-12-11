using UnityEngine;

public class ViictoryCondition : MonoBehaviour
{
    [SerializeField] private PlayerDataSO playerData;
    [SerializeField] private TMPro.TextMeshProUGUI congratulationsText;    

    private void Start()
    {
        updateCongratulations();
    }

    private void updateCongratulations()
    {
        if (playerData.isVictoryAchieved())
        {
            congratulationsText.text = "Congratulations! You won!";
        }
        else
        {
            congratulationsText.text = "Game Over";
        }
    }
}
