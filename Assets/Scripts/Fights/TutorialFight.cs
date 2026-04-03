using UnityEngine;

public class TutorialFight : MonoBehaviour
{
    SaveManager saveManager;
    FightManager fightManager;

    [SerializeField] private GameObject attack1;
    [SerializeField] private GameObject attack2;
    [SerializeField] private GameObject attack3;
    [SerializeField] private GameObject attack4;
    [SerializeField] DialogueActivator dialogueActivator;

    private float timer = 0f;
    private bool continueTiming;
    private bool inTutorial;
    private bool voicelineDone = false;
    private bool lastAttack = false;

    private void Awake()
    {
        saveManager = GameObject.Find("SaveManager").GetComponent<SaveManager>();
        fightManager = GameObject.Find("LocalManager").GetComponent<FightManager>();
        inTutorial = false;
        continueTiming = true;
        lastAttack = false;
        attack1.SetActive(false);
        attack2.SetActive(false);
        attack3.SetActive(false);
        attack4.SetActive(false);
    }

    private void Start()
    {
        if(saveManager.currentFight == 1) 
        {
            inTutorial = true;
        }
    }

    private void Update()
    {
        if (inTutorial) 
        {
            timer += Time.deltaTime;
            if(timer >= 23f && !voicelineDone) 
            {
                dialogueActivator.StartDialogue();
                voicelineDone = true;
            }
            if (continueTiming) 
            {
                if(timer< 10f) 
                {
                    attack1.SetActive(true);
                }
                if (timer >= 10f && timer < 15f)
                {
                    attack1.SetActive(false);
                    attack2.SetActive(true);
                }
                else if (timer >= 15f)
                {
                    attack2.SetActive(false);
                    attack3.SetActive(true);
                    continueTiming = false;
                }
            }

            if(fightManager.enemyCurrentHealth == 100f && !lastAttack) 
            {
                attack3.SetActive(false);
                attack4.SetActive(true);
                lastAttack = true;
            }
        }
    }
}
