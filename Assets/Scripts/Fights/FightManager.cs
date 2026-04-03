using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Runtime.CompilerServices;

public class FightManager : MonoBehaviour
{

    SaveManager saveManager;
    AudioManager audioManager;

    [SerializeField] private GameObject temistoPortrait;
    [SerializeField] private GameObject elaraPortrait;
    [SerializeField] private GameObject dionePortrait;
    [SerializeField] private GameObject koraPortrait;
    [SerializeField] private GameObject jowiszPortrait;
    [SerializeField] private GameObject proteusPortrait;
    [SerializeField] private GameObject thalassaPortrait;
    [SerializeField] private GameObject despinaPortrait;
    [SerializeField] private GameObject helenaPortrait;
    [SerializeField] private GameObject karaPortrait;
    [SerializeField] private GameObject solPortrait;
    [SerializeField] private GameObject anthePortrait;
    [SerializeField] private GameObject minervaPortrait;

    [SerializeField] private GameObject temistoAttacks;
    [SerializeField] private GameObject elaraAttacks;
    [SerializeField] private GameObject dioneAttacks;
    [SerializeField] private GameObject koraAttacks;
    [SerializeField] private GameObject jowiszAttacks;
    [SerializeField] private GameObject proteusAttacks;
    [SerializeField] private GameObject thalassaAttacks;
    [SerializeField] private GameObject despinaAttacks;
    [SerializeField] private GameObject helenaAttacks;
    [SerializeField] private GameObject karaAttacks;
    [SerializeField] private GameObject solAttacks;
    [SerializeField] private GameObject antheAttacks;
    [SerializeField] private GameObject minervaAttacks;

    public float enemyMaxHealth;
    public float enemyCurrentHealth;
    private float enemyAttackStrength = 5f;
    [SerializeField] private float playerAttackStrength = 10f; 

    [SerializeField] private TMP_Text enemyName;
    [SerializeField] private TMP_Text enemyDesc;
    [SerializeField] private Slider enemyHealthbar;
    [SerializeField] private TMP_Text enemyHealthCounter;

    private float playerMaxHealth = 100f;
    private float playerCurrentHealth;

    [SerializeField] private Slider playerHealthbar;
    [SerializeField] private TMP_Text playerHealthCounter;

    [SerializeField] private AudioClip enemyHitSFX;

    private string currentEnemy;
    private bool isBoss = false;
    private float damageTimer = 0f;
    //Attack Patterns
    private void Awake()
    {
        saveManager = GameObject.Find("SaveManager")?.GetComponent<SaveManager>();
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }
    private void Start()
    {
        playerCurrentHealth = playerMaxHealth;

        switch (saveManager.currentFight) 
        {
            case 1:
                currentEnemy = "Temisto";
                enemyDesc.text = "Memories Long Forgotten";
                enemyMaxHealth = 130f;
                enemyAttackStrength = 5f;
                HidePortraits();
                temistoPortrait.SetActive(true);
                temistoAttacks.SetActive(true);
                break;
            case 2:
                currentEnemy = "Elara";
                enemyDesc.text = "The Writer full of Guilt";
                enemyMaxHealth = 100f;
                enemyAttackStrength = 6f;
                HidePortraits();
                elaraPortrait.SetActive(true);
                elaraAttacks.SetActive(true);
                break;
            case 3:
                currentEnemy = "Dione";
                enemyDesc.text = "The Hollow Wanderer";
                enemyMaxHealth = 130f;
                enemyAttackStrength = 6f;
                HidePortraits();
                dionePortrait.SetActive(true);
                dioneAttacks.SetActive(true);
                break;
            case 4:
                currentEnemy = "Kora";
                enemyDesc.text = "The Shattered";
                enemyMaxHealth = 150f;
                enemyAttackStrength = 7f;
                HidePortraits();
                koraPortrait.SetActive(true);
                koraAttacks.SetActive(true);
                break;
            case 5:
                currentEnemy = "Jowisz";
                enemyDesc.text = "The Initiator";
                enemyMaxHealth = 150f;
                enemyAttackStrength = 7f;
                HidePortraits();
                jowiszPortrait.SetActive(true);
                jowiszAttacks.SetActive(true);
                isBoss = true;
                break;
            case 6:
                currentEnemy = "Proteus";
                enemyDesc.text = "The one that fell";
                enemyMaxHealth = 180f;
                enemyAttackStrength = 8f;
                HidePortraits();
                proteusPortrait.SetActive(true);
                proteusAttacks.SetActive(true);
                isBoss = false;
                break;
            case 7:
                currentEnemy = "Thalassa";
                enemyDesc.text = "Flamboyantly Lethal";
                enemyMaxHealth = 190f;
                enemyAttackStrength = 8f;
                HidePortraits();
                thalassaPortrait.SetActive(true);
                thalassaAttacks.SetActive(true);
                break;
            case 8:
                currentEnemy = "Despina";
                enemyDesc.text = "The Imagined Love";
                enemyMaxHealth = 200f;
                enemyAttackStrength = 9f;
                HidePortraits();
                despinaPortrait.SetActive(true);
                despinaAttacks.SetActive(true);
                break;
            case 9:
                currentEnemy = "Helena";
                enemyDesc.text = "The Reality";
                enemyMaxHealth = 150f;
                enemyAttackStrength = 9f;
                HidePortraits();
                helenaPortrait.SetActive(true);
                helenaAttacks.SetActive(true);
                isBoss = true;
                break;
            case 10:
                currentEnemy = "Kara";
                enemyDesc.text = "The Immutable Sentinel";
                enemyMaxHealth = 240f;
                enemyAttackStrength = 10f;
                HidePortraits();
                karaPortrait.SetActive(true);
                karaAttacks.SetActive(true);
                isBoss = false;
                break;
            case 11:
                currentEnemy = "Sol";
                enemyDesc.text = "A Spark Amidst the Eternal Void";
                enemyMaxHealth = 300f;
                enemyAttackStrength = 10f;
                HidePortraits();
                solPortrait.SetActive(true);
                solAttacks.SetActive(true);
                break;
            case 12:
                currentEnemy = "Anthe";
                enemyDesc.text = "Holder of Freedom";
                enemyMaxHealth = 200f;
                enemyAttackStrength = 10f;
                HidePortraits();
                anthePortrait.SetActive(true);
                antheAttacks.SetActive(true);
                break;
            case 13:
                currentEnemy = "Minerva";
                enemyDesc.text = "Thwarter of Love";
                enemyMaxHealth = 234f;
                enemyAttackStrength = 10f;
                HidePortraits();
                minervaPortrait.SetActive(true);
                minervaAttacks.SetActive(true);
                isBoss = true;
                break;

        }

        enemyCurrentHealth = enemyMaxHealth;
        enemyHealthbar.maxValue = enemyMaxHealth;
        enemyName.text = currentEnemy;
        UpdateHealthbars();
    }

    private void Update()
    {
        
        if (isBoss) 
        {
            damageTimer += Time.deltaTime;

            if(damageTimer >= 1f) 
            {
                enemyCurrentHealth -= 1;
                UpdateHealthbars();
                damageTimer = 0f;
                
            }
            if (enemyCurrentHealth == 0)
            {
                DefeatEnemy();
            }
        }
    }
    private void HidePortraits() 
    {
        temistoPortrait.SetActive(false);
        elaraPortrait.SetActive(false);
        dionePortrait.SetActive(false);
        koraPortrait.SetActive(false);
        jowiszPortrait.SetActive(false);
        proteusPortrait.SetActive(false);
        thalassaPortrait.SetActive(false);
        despinaPortrait.SetActive(false);
        helenaPortrait.SetActive(false);
        karaPortrait.SetActive(false);
        solPortrait.SetActive(false);
        anthePortrait.SetActive(false);
        minervaPortrait.SetActive(false);
        temistoAttacks.SetActive(false);
        elaraAttacks.SetActive(false);
        dioneAttacks.SetActive(false);
        koraAttacks.SetActive(false);
        jowiszAttacks.SetActive(false);
        proteusAttacks.SetActive(false);
        thalassaAttacks.SetActive(false);
        despinaAttacks.SetActive(false);
        helenaAttacks.SetActive(false);
        karaAttacks.SetActive(false);
        solAttacks.SetActive(false);
        antheAttacks.SetActive(false);
        minervaAttacks.SetActive(false);
    }
    public void DamagePlayer() 
    {
        if(playerCurrentHealth >= enemyAttackStrength) 
        {
            playerCurrentHealth -= enemyAttackStrength;
        }
        else 
        {
            playerCurrentHealth = 0f;
        }

        if(playerCurrentHealth == 0f) 
        {
            GameOver();
        }
        
        UpdateHealthbars();
    }

    public void DamageEnemy() 
    {
        audioManager.PlaySFX(enemyHitSFX);
        if (enemyCurrentHealth >= playerAttackStrength)
        {
            enemyCurrentHealth -= playerAttackStrength;
        }
        else
        {
            enemyCurrentHealth = 0f;
        }

        UpdateHealthbars();

        if (enemyCurrentHealth <= 0f) 
        {
            DefeatEnemy();
        }
    }
    private void UpdateHealthbars() 
    {
        playerHealthbar.value = playerCurrentHealth;
        playerHealthCounter.text = playerCurrentHealth + "/" + playerMaxHealth;

        enemyHealthbar.value = enemyCurrentHealth;
        enemyHealthCounter.text = enemyCurrentHealth + "/" + enemyMaxHealth;
    }

    private void GameOver() 
    {
        SceneManager.LoadScene("GameOver");
    }

    private void DefeatEnemy() 
    {
        saveManager.enemiesDefeated += 1;
        saveManager.MarkCurrentFightAsDefeated();
        saveManager.SaveGameData();

        if(saveManager.enemiesDefeated > 0) 
        {
            saveManager.tutorialDone = true;
        }

        if(saveManager.enemiesDefeated < 5) 
        {
            SceneManager.LoadScene("Level1");
        }
        else if(saveManager.enemiesDefeated == 5) 
        {
            if(!saveManager.meetLilySceneDone) 
            {
                SceneManager.LoadScene("SecondCutscene");
            }
            else 
            {
                SceneManager.LoadScene("Level2");
            }
            
        }
        else if(saveManager.enemiesDefeated > 5 && saveManager.enemiesDefeated < 9) 
        {
            SceneManager.LoadScene("Level2");
        }
        else if(saveManager.enemiesDefeated == 9) 
        {
            if (!saveManager.deadMomSceneDone)
            {
                SceneManager.LoadScene("ThirdCutscene");
            }
            else
            {
                SceneManager.LoadScene("Level3");
            }
        }
        else if(saveManager.enemiesDefeated >= 9 && saveManager.enemiesDefeated < 13) 
        {
            SceneManager.LoadScene("Level3");
        }
        else 
        {
            saveManager.playerPos = new Vector3(-65f, 1.15f, 0f);
            SceneManager.LoadScene("Level3");
        }
    }
}
