using Unity.VisualScripting;
using UnityEngine;

public class BossDoor : MonoBehaviour
{
    SaveManager saveManager;

    [SerializeField] private GameObject door1;
    [SerializeField] private GameObject door2;
    [SerializeField] private GameObject door3;
    [SerializeField] private GameObject door4;

    [SerializeField] private int levelNumber;
    private void Awake()
    {
        saveManager = GameObject.Find("SaveManager").GetComponent<SaveManager>();
    }

    private void Start()
    {
        if(levelNumber == 1) 
        {
            if(saveManager.enemiesDefeated == 1) 
            {
                door1.SetActive(true);
                door2.SetActive(false);
                door3.SetActive(false);
                door4.SetActive(false);
            }
            if(saveManager.enemiesDefeated == 2) 
            {
                door1.SetActive(false);
                door2.SetActive(true);
                door3.SetActive(false);
                door4.SetActive(false);
            }
            if(saveManager.enemiesDefeated == 3) 
            {
                door1.SetActive(false);
                door2.SetActive(false);
                door3.SetActive(true);
                door4.SetActive(false);
            }
            if(saveManager.enemiesDefeated == 4) 
            {
                door1.SetActive(false);
                door2.SetActive(false);
                door3.SetActive(false);
                door4.SetActive(true);
            }
        }
        if (levelNumber == 2)
        {
            if (saveManager.enemiesDefeated == 5)
            {
                door1.SetActive(true);
                door2.SetActive(false);
                door3.SetActive(false);
                door4.SetActive(false);
            }
            if (saveManager.enemiesDefeated == 6)
            {
                door1.SetActive(false);
                door2.SetActive(true);
                door3.SetActive(false);
                door4.SetActive(false);
            }
            if (saveManager.enemiesDefeated == 7)
            {
                door1.SetActive(false);
                door2.SetActive(false);
                door3.SetActive(true);
                door4.SetActive(false);
            }
            if (saveManager.enemiesDefeated == 8)
            {
                door1.SetActive(false);
                door2.SetActive(false);
                door3.SetActive(false);
                door4.SetActive(true);
            }
        }
        if (levelNumber == 3)
        {
            if (saveManager.enemiesDefeated == 9)
            {
                door1.SetActive(true);
                door2.SetActive(false);
                door3.SetActive(false);
                door4.SetActive(false);
            }
            if (saveManager.enemiesDefeated == 10)
            {
                door1.SetActive(false);
                door2.SetActive(true);
                door3.SetActive(false);
                door4.SetActive(false);
            }
            if (saveManager.enemiesDefeated == 11)
            {
                door1.SetActive(false);
                door2.SetActive(false);
                door3.SetActive(true);
                door4.SetActive(false);
            }
            if (saveManager.enemiesDefeated == 12)
            {
                door1.SetActive(false);
                door2.SetActive(false);
                door3.SetActive(false);
                door4.SetActive(true);
            }
        }
    }
}
