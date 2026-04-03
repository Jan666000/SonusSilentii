using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    SaveManager saveManager;

    [SerializeField] private AudioSource line1;
    [SerializeField] private AudioSource line2;
    [SerializeField] private AudioSource line3;
    [SerializeField] private AudioSource line4;
    [SerializeField] private AudioSource line5;
    [SerializeField] private AudioSource line6;

    private int lineNumber = 0;

    private void Awake()
    {
        saveManager = GameObject.Find("SaveManager").GetComponent<SaveManager>();
    }
    private void Start()
    {
        if(saveManager.enemiesDefeated < 5) 
        {
            lineNumber = Random.Range(1, 6);

            switch (lineNumber)
            {
                case 1:
                    line1.Play(); break;
                case 2:
                    line2.Play(); break;
                case 3:
                    line3.Play(); break;
                case 4:
                    line4.Play(); break;
                case 5:
                    line5.Play(); break;
                case 6:
                    line6.Play(); break;
            }
        }
    }
    public void Retry() 
    {
        if (saveManager.enemiesDefeated < 5)
        {
            SceneManager.LoadScene("Level1");
        }
        else if (saveManager.enemiesDefeated >= 5 && saveManager.enemiesDefeated < 9)
        {
            SceneManager.LoadScene("Level2");
        }
        else if (saveManager.enemiesDefeated >= 9)
        {
            SceneManager.LoadScene("Level3");
        }
    }

    public void QuitToMenu() 
    {
        SceneManager.LoadScene("MainMenu");
    }
}
