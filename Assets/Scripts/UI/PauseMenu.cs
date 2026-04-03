using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    SaveManager saveManager;
    InputSystem_Actions inputActions;
    [SerializeField] private GameObject pauseMenu;

    private bool isPaused = false;

    private void Awake()
    {
        saveManager = GameObject.Find("SaveManager").GetComponent<SaveManager>();
        inputActions = new InputSystem_Actions();
        inputActions.Enable();

        inputActions.UI.PauseGame.performed += ctx => ChangePauseStatus();

        pauseMenu.SetActive(false);
        isPaused = false;
        Time.timeScale = 1.0f;
    }
    public void ChangePauseStatus() 
    {
        if (isPaused) 
        {
            isPaused = false;
            pauseMenu.SetActive(false);
            Time.timeScale = 1.0f;
        }
        else 
        {
            saveManager.SaveGameData();
            isPaused = true;
            pauseMenu.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void ToMainMenu() 
    {
        SceneManager.LoadScene("MainMenu");
    }
}
