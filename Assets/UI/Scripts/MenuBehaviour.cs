using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuBehaviour : MonoBehaviour
{
    public GameObject controlsPanel;

    private void Start()
    {
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
        }
    }

    public void onStartGame()
    {
        SceneManager.LoadScene("Level_1");
    }

    public void onMainMenu() {
        SceneManager.LoadScene("MainMenu");
    }

    public void onOpenControls()
    {
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(true);
        }
    }

    public void onCloseControls()
    {
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
        }
    }

    public void onCredits()
    {
        SceneManager.LoadScene("GameOver");
    }
}
