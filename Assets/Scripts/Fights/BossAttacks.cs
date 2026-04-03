using UnityEngine;

public class BossAttacks : MonoBehaviour
{
    FightManager fightManager;

    [SerializeField] private Animator anim;
    [SerializeField] private GameObject attack1;
    [SerializeField] private GameObject attack2;
    [SerializeField] private GameObject attack3;
    [SerializeField] private GameObject attack4;
    [SerializeField] private GameObject attack5;

    [SerializeField] private float phase2Health;
    [SerializeField] private float phase3Health;
    [SerializeField] private float phase4Health;
    [SerializeField] private float phase5Health;

    private int currentPhase = 1;

    private void Awake()
    {
        fightManager = GameObject.Find("LocalManager").GetComponent<FightManager>();
    }

    private void Start()
    {
        currentPhase = 1;

        attack1.SetActive(true);
        attack2.SetActive(false);
        attack3.SetActive(false); 
        attack4.SetActive(false); 
        attack5.SetActive(false);
    }

    private void Update()
    {
        if (currentPhase == 5) { return; }
        if(fightManager.enemyCurrentHealth <= phase5Health) 
        {
            attack4.SetActive(false);
            attack5.SetActive(true);
            currentPhase = 5;
        }

        if (currentPhase == 4) { return; }
        if (fightManager.enemyCurrentHealth <= phase4Health)
        {
            attack3.SetActive(false);
            attack4.SetActive(true);
            currentPhase = 4;
        }

        if (currentPhase == 3) { return; }
        if (fightManager.enemyCurrentHealth <= phase3Health)
        {
            attack2.SetActive(false);
            attack3.SetActive(true);
            anim.SetTrigger("Angered");
            currentPhase = 3;
        }

        if (currentPhase == 2) { return; }
        if (fightManager.enemyCurrentHealth <= phase2Health)
        {
            attack1.SetActive(false);
            attack2.SetActive(true);
            currentPhase = 2;
        }
    }

}
