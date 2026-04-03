using UnityEngine;
using UnityEngine.SceneManagement;

public class Interactable : MonoBehaviour
{
    SaveManager saveManager;

    [SerializeField] private Type type;
    [SerializeField] private int enemyNumber;
    [SerializeField] private DialogueActivator dialogueActivator;

    private void Awake()
    {
        saveManager = GameObject.Find("SaveManager").GetComponent<SaveManager>();
    }

    private void Start()
    {
        if (type == Type.Enemy && saveManager.GetFightStatus(enemyNumber) == 1)
        {
            Destroy(gameObject);
        }
    }

    private enum Type
    {
        NPC,
        Enemy
    }

    public void Interacted()
    {
        if (type == Type.Enemy)
        {
            saveManager.currentFight = enemyNumber;
            SceneManager.LoadScene("Encounter");
        }
        if(type == Type.NPC) 
        {
            dialogueActivator.StartDialogue();
        }
    }
}