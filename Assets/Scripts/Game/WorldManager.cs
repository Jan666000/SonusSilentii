using UnityEngine;

public class WorldManager : MonoBehaviour
{
    SaveManager saveManager;
    DialogueActivator dialogueActivator1;

    private void Awake()
    {
        saveManager = GameObject.Find("SaveManager")?.GetComponent<SaveManager>();
        dialogueActivator1 = GameObject.Find("DialogueActivator1").GetComponent<DialogueActivator>();
    }

    private void Start()
    {
        if(saveManager.tutorialDone == false) 
        {
            dialogueActivator1.StartDialogue();
        }
    }
}
