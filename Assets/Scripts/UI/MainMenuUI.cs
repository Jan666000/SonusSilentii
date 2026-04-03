using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    SaveManager saveManager;

    [SerializeField] private GameObject mainMenuUI;
    [SerializeField] private GameObject settingsUI;

    private void Awake()
    {
        saveManager = GameObject.Find("SaveManager").GetComponent<SaveManager>();
        mainMenuUI.SetActive(true);
        settingsUI.SetActive(false);
    }
    public void StartGame() 
    {
        if(saveManager.graveyardSceneDone) 
        {
            if(saveManager.enemiesDefeated <= 4) 
            {
                SceneManager.LoadScene("Level1");
            }
            else if(saveManager.enemiesDefeated >= 5 && saveManager .enemiesDefeated <= 8) 
            {
                SceneManager.LoadScene("Level2");
            }
            else if (saveManager.enemiesDefeated >= 9)
            {
                SceneManager.LoadScene("Level3");
            }
        }
        else 
        {
            SceneManager.LoadScene("IntroCutscene");
        }
    }

    public void OpenSettings() 
    {
        mainMenuUI.SetActive(false);
        settingsUI.SetActive(true);
    }

    public void BackToMenu() 
    {
        mainMenuUI.SetActive(true);
        settingsUI.SetActive(false);
    }
    public void QuitGame() 
    {
        Application.Quit();
    }
}
