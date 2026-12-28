using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Menus : MonoBehaviour
{
    // Pause menu panel, shown while the game is paused
    [SerializeField] GameObject pauseMenu;

    // In-game HUD, hidden while the game is paused
    [SerializeField] GameObject gameMenu;

    // The game starts unpaused
    void Start()
    {
        SetPaused(false);
    }

    // Escape (the "Cancel" button) opens or closes the pause menu
    void Update()
    {
        if (Input.GetButtonDown("Cancel"))
        {
            SetPaused(!pauseMenu.activeSelf);
        }
    }

    // Closes the pause menu (called by the Resume button)
    public void DisablePauseMenu()
    {
        SetPaused(false);
    }

    // Shows or hides the pause menu and freezes or resumes the game
    private void SetPaused(bool paused)
    {
        pauseMenu.SetActive(paused);
        gameMenu.SetActive(!paused);
        Time.timeScale = paused ? 0f : 1f;
    }
}
