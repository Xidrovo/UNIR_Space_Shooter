using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerDataSO playerData;

    private void OnEnable()
    {
        playerData.OnPlayerDied += HandleGameOver;
    }

    private void OnDisable()
    {
        playerData.OnPlayerDied -= HandleGameOver;
    }

    private void HandleGameOver()
    {
        Debug.Log("gameover");
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}