using UnityEngine;
using UnityEngine.SceneManagement;

// Loads the game's scenes (used by buttons and by the win/lose logic)
public class SceneLoader : MonoBehaviour
{
    // Loads the game scene
    public void LoadGame()
    {
        LoadScene("Game");
    }

    // Loads the main menu
    public void LoadMainMenu()
    {
        LoadScene("MainMenu");
    }

    // Loads the win screen
    public void LoadWinMenu()
    {
        LoadScene("WinMenu");
    }

    // Loads the lose screen
    public void LoadLoseScene()
    {
        LoadScene("LoseMenu");
    }

    // Closes the game (does nothing inside the Unity Editor)
    public void QuitGame()
    {
        Application.Quit();
    }

    // Loads a scene at normal speed, in case it was loaded while paused (timeScale 0)
    private void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
