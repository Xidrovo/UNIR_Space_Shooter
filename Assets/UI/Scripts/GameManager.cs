using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerDataSO playerData;

    private void OnEnable()
    {
        playerData.ResetHealth();
        playerData.ResetScore();
        playerData.resetBombs();
        playerData.resetShotDelay();
        playerData.resetVictory();
        playerData.OnGameOver += HandleGameOver;
    }

    private void OnDisable()
    {
        playerData.OnGameOver -= HandleGameOver;
    }

    private void HandleGameOver()
    {
        SceneManager.LoadScene("GameOver");
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        playerData.ResetHealth();
        playerData.ResetScore();
        playerData.resetBombs();
        playerData.resetShotDelay();
        playerData.resetVictory();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}