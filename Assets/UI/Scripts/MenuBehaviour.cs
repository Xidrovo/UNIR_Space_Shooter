using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuBehaviour : MonoBehaviour
{
    public void onStartGame()
    {
        SceneManager.LoadScene("Level_1");
    }

    public void onOpenControls()
    {
        // Should show controls on UI
    }

    public void onCredits()
    {
        SceneManager.LoadScene("GameOver");
    }
}
