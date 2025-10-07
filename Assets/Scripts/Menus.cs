using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Menus : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    [SerializeField] GameObject gameMenu;
    [SerializeField] GameObject perkMenu;

    private void Awake()
    {
        Cursor.visible = false;
    }

    // Start is called before the first frame update
    void Start()
    {
        pauseMenu.SetActive(false);
        gameMenu.SetActive(true);
        Cursor.lockState = CursorLockMode.Confined;
    }

    // Update is called once per frame
    void Update()
    {
        if ((!pauseMenu.activeInHierarchy) && Input.GetButtonDown("Cancel"))
        {
            pauseMenu.SetActive(true);
            gameMenu.SetActive(false);
            Time.timeScale = 0;
        }
        else if (pauseMenu.activeInHierarchy && Input.GetButtonDown("Cancel"))
        {
            DisablePauseMenu();
        }

        if (pauseMenu.activeInHierarchy || perkMenu.activeInHierarchy)
        {
            Cursor.visible = true;
        }
        else
        {
            Cursor.visible = false;
        }

    }

    public void DisablePauseMenu()
    {
        pauseMenu.SetActive(false);
        gameMenu.SetActive(true);
        Time.timeScale = 1;
    }
}
