using UnityEngine;

public class EnemyAttacks : MonoBehaviour
{
    FightManager fightManager;

    [SerializeField] private GameObject attack1;
    [SerializeField] private GameObject attack2;
    [SerializeField] private GameObject attack3;
    [SerializeField] private GameObject attack4;

    private bool switchedToTwo = false;
    private bool switchedToThree = false;
    private bool switchedToFour = false;
    private bool switchedToOne = false;

    private float healthPercentage;
    private void Awake()
    {
        fightManager = GameObject.Find("LocalManager").GetComponent<FightManager>();
    }

    private void Update()
    {
        healthPercentage = (fightManager.enemyCurrentHealth / fightManager.enemyMaxHealth) * 100f;

        if(switchedToFour) { return; }

        if(healthPercentage <= 10f) 
        {
            attack3.SetActive(false);
            attack4.SetActive(true);
            switchedToFour = true;
        }

        if (switchedToThree) { return; }

        if (healthPercentage <= 40f)
        {
            attack2.SetActive(false);
            attack3.SetActive(true);
            switchedToThree = true;
        }

        if (switchedToTwo) { return; }

        if (healthPercentage <= 70f)
        {
            attack1.SetActive(false);
            attack2.SetActive(true);
            switchedToTwo = true;
        }

        if(switchedToOne) { return; }

        attack1.SetActive(true);
        attack2.SetActive(false);
        attack3.SetActive(false);
        attack4.SetActive(false);
        switchedToOne = true;
    }
}
