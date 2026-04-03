using UnityEngine;
using TMPro;

public class DialogueActivator : MonoBehaviour
{
    SaveManager saveManager;
    PlayerMovement playerMovement;

    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private Animator motherAnimator;

    public DialogueLines[] dialogueLines;

    public int currentLine;
    private bool isInDialogue;
    [SerializeField] private bool isRequired = false;
    [SerializeField] private bool motherDeath = false;
    [SerializeField] private bool crashout = false;
    [SerializeField] private bool guardian2 = false;
    [SerializeField] private bool guardian3 = false;
    [SerializeField] private bool guardian4 = false;

    [SerializeField] private GameObject door;
    [SerializeField] private GameObject pathway;
    [SerializeField] private GameObject fadeBlack;
    private void Awake()
    {
        saveManager = GameObject.Find("SaveManager").GetComponent<SaveManager>();
        if (dialogueManager == null)
        {
            dialogueManager = GameObject.Find("DialogueManager").GetComponent<DialogueManager>();
        }
        currentLine = 0;
        isInDialogue = false;
    }

    private void Start()
    {
        if(saveManager.enemiesDefeated == 13 && crashout) 
        {
            StartDialogue();
        }

        if(saveManager.enemiesDefeated == 1 && guardian2) 
        {
            StartDialogue();
        }
        if (saveManager.enemiesDefeated == 2 && guardian3)
        {
            StartDialogue();
        }
        if (saveManager.enemiesDefeated == 5 && guardian4)
        {
            StartDialogue();
        }
    }
    public void StartDialogue()
    {
        isInDialogue = true;
        NextLine();
    }

    private void Update()
    {
        if (dialogueManager == null)
        {
            dialogueManager = GameObject.Find("DialogueManager").GetComponent<DialogueManager>();
        }

        if (!isInDialogue) return;

        if (dialogueManager.VoiceFinished)
        {
            NextLine();
        }
    }

    void NextLine()
    {
        if (currentLine >= dialogueLines.Length)
        {
            dialogueManager.HideUI();
            if (isRequired)
            {
                door.SetActive(true);
            }
            if (crashout) 
            {
                pathway.SetActive(false);
                fadeBlack.SetActive(true);
            }
            if (motherDeath) 
            {
                Destroy(gameObject);
            }
            return;
        }

        // Trigger motherDie when line 14 begins
        if (motherDeath && currentLine == 13)
        {
            motherAnimator.SetTrigger("Dead");
        }

        dialogueManager.ShowUI();

        var line = dialogueLines[currentLine];

        dialogueManager.ShowText(line.text);
        dialogueManager.PlayVoice(line.voiceLine);

        if (line.character == DialogueLines.Character.GusFring)
        {
            dialogueManager.GusFringTalk();
        }

        switch (line.expression)
        {
            case DialogueLines.Expression.Happy:
                dialogueManager.BeHappy();
                break;
            case DialogueLines.Expression.Sad:
                dialogueManager.BeSad();
                break;
            case DialogueLines.Expression.Angry:
                dialogueManager.BeAngry();
                break;
            case DialogueLines.Expression.Stunned:
                dialogueManager.BeStunned();
                break;
        }

        currentLine++;
    }
}