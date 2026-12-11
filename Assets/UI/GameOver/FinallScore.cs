using UnityEngine;

public class FinallScore : MonoBehaviour
{
    [SerializeField] private PlayerDataSO playerData;
    [SerializeField] private TMPro.TextMeshProUGUI scoreText;    
    private void OnEnable()
    {
        playerData.OnScoreChanged += UpdateScore;
    }

    private void Start()
    {
        UpdateScore(playerData.GetScore());
    }

    private void OnDisable()
    {
        playerData.OnScoreChanged -= UpdateScore;
    }

    private void UpdateScore(int currentScore)
    {
        scoreText.text = currentScore.ToString();
    }
}
