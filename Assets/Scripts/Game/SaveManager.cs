using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public bool firstPlaySession = true;

    [HideInInspector] public Vector3 playerPos = new Vector3(-4.5f, -0.75f, 0f);

    [HideInInspector] private int timesDied = 0;

    [HideInInspector] public string tokenSlot1 = "Empty";
    [HideInInspector] public string tokenSlot2 = "Empty";
    [HideInInspector] public string tokenSlot3 = "Empty";
    [HideInInspector] public string tokenSlot4 = "Empty";
    [HideInInspector] public string tokenSlot5 = "Empty";
    [HideInInspector] public string tokenSlot6 = "Empty";

    [HideInInspector] private int fight1Status = 0;
    [HideInInspector] private int fight2Status = 0;
    [HideInInspector] private int fight3Status = 0;
    [HideInInspector] private int fight4Status = 0;
    [HideInInspector] private int fight5Status = 0;
    [HideInInspector] private int fight6Status = 0;
    [HideInInspector] private int fight7Status = 0;
    [HideInInspector] private int fight8Status = 0;
    [HideInInspector] private int fight9Status = 0;
    [HideInInspector] private int fight10Status = 0;
    [HideInInspector] private int fight11Status = 0;
    [HideInInspector] private int fight12Status = 0;
    [HideInInspector] private int fight13Status = 0;
    [HideInInspector] public int enemiesDefeated = 0;

    [HideInInspector] public int currentFight = 1;

    [HideInInspector] public bool graveyardSceneDone = false;
    [HideInInspector] public bool tutorialDone = false;
    [HideInInspector] public bool meetLilySceneDone = false;
    [HideInInspector] public bool deadMomSceneDone = false;
    [HideInInspector] public bool burgerSceneDone = false;
    [HideInInspector] public bool trainSceneDone = false;

    private string savePath;

    void Awake()
    {
        savePath = Application.persistentDataPath + "/save.json";
        LoadData();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        SaveGameData(); // save AFTER loading
    }

    public void ResetProgress() 
    {
        firstPlaySession = true;

        playerPos = new Vector3(-4.5f, -0.75f, 0);

        timesDied = 0;

        tokenSlot1 = "Empty";
        tokenSlot2 = "Empty";
        tokenSlot3 = "Empty";
        tokenSlot4 = "Empty";
        tokenSlot5 = "Empty";
        tokenSlot6 = "Empty";

        fight1Status = 0;
        fight2Status = 0;
        fight3Status = 0;
        fight4Status = 0;
        fight5Status = 0;
        fight6Status = 0;
        fight7Status = 0;
        fight8Status = 0;
        fight9Status = 0;
        fight10Status = 0;
        fight11Status = 0;
        fight12Status = 0;
        fight13Status = 0;
        enemiesDefeated = 0;

        currentFight = 1;

        graveyardSceneDone = false;
        tutorialDone = false;
        meetLilySceneDone = false;
        deadMomSceneDone = false;

        SaveGameData();
    }
    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M)) 
        {
            ResetProgress();
        }
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
    }

    public void SaveGameData()
    {
        SaveData data = new SaveData();

        data.firstPlaySession = firstPlaySession;
        data.timesDied = timesDied;
        data.playerPos = playerPos;
        data.tokenSlot1 = tokenSlot1;
        data.tokenSlot2 = tokenSlot2;
        data.tokenSlot3 = tokenSlot3;
        data.tokenSlot4 = tokenSlot4;
        data.tokenSlot5 = tokenSlot5;
        data.tokenSlot6 = tokenSlot6;
        data.fight1Status = fight1Status;
        data.fight2Status = fight2Status;
        data.fight3Status = fight3Status;
        data.fight4Status = fight4Status;
        data.fight5Status = fight5Status;
        data.fight6Status = fight6Status;
        data.fight7Status = fight7Status;
        data.fight8Status = fight8Status;
        data.fight9Status = fight9Status;
        data.fight10Status = fight10Status;
        data.fight11Status = fight11Status;
        data.fight12Status = fight12Status;
        data.fight13Status = fight13Status;
        data.enemiesDefeated = enemiesDefeated;
        data.currentFight = currentFight;
        data.graveyardSceneDone = graveyardSceneDone;
        data.tutorialDone = tutorialDone;
        data.meetLilySceneDone = meetLilySceneDone;
        data.deadMomSceneDone = deadMomSceneDone;
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
    }

    void LoadData()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            firstPlaySession = data.firstPlaySession;
            playerPos = data.playerPos;
            timesDied = data.timesDied;
            tokenSlot1 = data.tokenSlot1;
            tokenSlot2 = data.tokenSlot2;
            tokenSlot3 = data.tokenSlot3;
            tokenSlot4 = data.tokenSlot4;
            tokenSlot5 = data.tokenSlot5;
            tokenSlot6 = data.tokenSlot6;
            fight1Status = data.fight1Status;
            fight2Status = data.fight2Status;
            fight3Status = data.fight3Status;
            fight4Status = data.fight4Status;
            fight5Status = data.fight5Status;
            fight6Status = data.fight6Status;
            fight7Status = data.fight7Status;
            fight8Status = data.fight8Status;
            fight9Status = data.fight9Status;
            fight10Status = data.fight10Status;
            fight11Status = data.fight11Status;
            fight12Status = data.fight11Status;
            fight13Status = data.fight13Status;
            enemiesDefeated = data.enemiesDefeated;
            currentFight = data.currentFight;
            graveyardSceneDone = data.graveyardSceneDone;
            tutorialDone = data.tutorialDone;
            meetLilySceneDone = data.meetLilySceneDone;
            deadMomSceneDone = data.deadMomSceneDone;
        }
        else
        {
            firstPlaySession = true;
        }
    }

    [System.Serializable]
    public class SaveData
    {
        public bool firstPlaySession;

        public Vector3 playerPos;

        public int timesDied;

        public string tokenSlot1;
        public string tokenSlot2;
        public string tokenSlot3;
        public string tokenSlot4;
        public string tokenSlot5;
        public string tokenSlot6;

        public int fight1Status;
        public int fight2Status;
        public int fight3Status;
        public int fight4Status;
        public int fight5Status;
        public int fight6Status;
        public int fight7Status;
        public int fight8Status;
        public int fight9Status;
        public int fight10Status;
        public int fight11Status;
        public int fight12Status;
        public int fight13Status;
        public int enemiesDefeated;

        public int currentFight;

        public bool graveyardSceneDone;
        public bool tutorialDone;
        public bool meetLilySceneDone;
        public bool deadMomSceneDone;
    }

    public int GetFightStatus(int id)
    {
        switch (id)
        {
            case 1: return fight1Status;
            case 2: return fight2Status;
            case 3: return fight3Status;
            case 4: return fight4Status;
            case 5: return fight5Status;
            case 6: return fight6Status;
            case 7: return fight7Status;
            case 8: return fight8Status;
            case 9: return fight9Status;
            case 10: return fight10Status;
            case 11: return fight11Status;
            case 12: return fight12Status;
            case 13: return fight13Status;
        }
        return 0;
    }

    public void MarkCurrentFightAsDefeated()
    {
        switch (currentFight)
        {
            case 1: fight1Status = 1; break;
            case 2: fight2Status = 1; break;
            case 3: fight3Status = 1; break;
            case 4: fight4Status = 1; break;
            case 5: fight5Status = 1; break;
            case 6: fight6Status = 1; break;
            case 7: fight7Status = 1; break;
            case 8: fight8Status = 1; break;
            case 9: fight9Status = 1; break;
            case 10: fight10Status = 1; break;
            case 11: fight11Status = 1; break;
            case 12: fight12Status = 1; break;
            case 13: fight13Status = 1; break;
        }
    }
}