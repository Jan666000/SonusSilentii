using UnityEngine;
using UnityEngine.SceneManagement;
public class Cutscene : MonoBehaviour
{
    SaveManager saveManager;

    [SerializeField] private int cutsceneNum;
    [SerializeField] private float cutsceneDuration;
    [SerializeField] private string targetScene;

    public bool isPlaying;
    private float timer = 0f;

    private void Awake()
    {
        saveManager = GameObject.Find("SaveManager").GetComponent<SaveManager>();
        isPlaying = false;
    }
    private void Update()
    {
        if (isPlaying) 
        {
            timer += Time.deltaTime;

            if (timer >= cutsceneDuration)
            {
                if (cutsceneNum == 1)
                {
                    saveManager.graveyardSceneDone = true;
                    saveManager.SaveGameData();
                }
                if(cutsceneNum == 2) 
                {

                }
                SceneManager.LoadScene(targetScene);
            }
        }
    }
}
