using System;
using TMPro;
using UnityEngine;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    InputSystem_Actions inputActions;

    [SerializeField] private GameObject dialogueUI;

    //Portrait references
    [SerializeField] private GameObject gusFringPortraits;

    [SerializeField] private GameObject gusFringHappy;
    [SerializeField] private GameObject gusFringAngry;
    [SerializeField] private GameObject gusFringSad;
    [SerializeField] private GameObject gusFringStunned;

    //Typewriter Effect Variables
    [SerializeField] private TMP_Text dialogueText;

    private int currentVisibleCharacterIndex;
    private Coroutine typewriterCoroutine;
    public bool readyForNewText = true;
    public bool skipInput = false;

    private WaitForSeconds simpleDelay;
    private WaitForSeconds interpunctuationDelay;
    private WaitForSeconds skipDelay;
    private WaitForSeconds textboxFullEventDelay;

    [Header("Typewriter Settings")]
    [SerializeField] private float charactersPerSecond = 20f;
    [SerializeField] private float interpunctuationDelayAmount = 0.5f;

    [Header("Skip Settings")]
    public bool currentlySkipping { get; private set; }
    [SerializeField] private bool quickSkip = true;
    [SerializeField][Min(1)] private int skipSpeedup = 5;

    [SerializeField][Range(0.1f, 0.5f)] private float sendDoneDelay = 0.25f;

    public static event Action CompleteTextRevealed;
    public static event Action<char> CharacterRevealed;

    [SerializeField] private AudioSource voiceSource;

    private bool voicePlaying;

    public bool VoiceFinished => !voicePlaying;

    public void PlayVoice(AudioClip clip)
    {
        if (clip == null)
        {
            voicePlaying = false;
            return;
        }

        voiceSource.clip = clip;
        voiceSource.Play();
        voicePlaying = true;
        StartCoroutine(WaitForVoiceEnd());
    }

    private System.Collections.IEnumerator WaitForVoiceEnd()
    {
        yield return new WaitWhile(() => voiceSource.isPlaying);
        voicePlaying = false;
    }
    //Typewriter Logic
    private void Awake()
    {
        inputActions = new InputSystem_Actions();
        inputActions.Enable();
        inputActions.UI.SkipText.performed += ctx => skipInput = true;
        inputActions.UI.SkipText.canceled += ctx => skipInput = false;

        simpleDelay = new WaitForSeconds(1f / charactersPerSecond);
        interpunctuationDelay = new WaitForSeconds(interpunctuationDelayAmount);
        skipDelay = new WaitForSeconds(1f / (charactersPerSecond * skipSpeedup));
        textboxFullEventDelay = new WaitForSeconds(sendDoneDelay);
        readyForNewText = true;
    }

    private void Start()
    {
        dialogueUI.SetActive(false);
    }
    private void Update()
    {
        if (skipInput)
        {
            if (dialogueText.maxVisibleCharacters < dialogueText.textInfo.characterCount)
            {
                Skip();
                skipInput = false;
            }
        }
    }

    public void ShowUI()
    {
        dialogueUI.SetActive(true);
    }

    public void HideUI()
    {
        dialogueUI?.SetActive(false);
    }
    public void ShowText(string newText)
    {
        if (typewriterCoroutine != null)
        {
            StopCoroutine(typewriterCoroutine);
        }

        currentlySkipping = false;
        dialogueText.text = newText;
        dialogueText.ForceMeshUpdate();

        readyForNewText = false;
        dialogueText.maxVisibleCharacters = 0;
        currentVisibleCharacterIndex = 0;

        typewriterCoroutine = StartCoroutine(Typewriter());
    }

    private IEnumerator Typewriter()
    {
        dialogueText.ForceMeshUpdate();

        while (dialogueText.textInfo.characterCount == 0)
        {
            yield return null;
            dialogueText.ForceMeshUpdate();
        }

        int lastCharacterIndex = dialogueText.textInfo.characterCount - 1;

        while (currentVisibleCharacterIndex <= lastCharacterIndex)
        {
            char character = dialogueText.textInfo.characterInfo[currentVisibleCharacterIndex].character;

            dialogueText.maxVisibleCharacters++;

            if (!currentlySkipping && (character == '?' || character == '.' || character == ',' || character == '!'))
            {
                yield return interpunctuationDelay;
            }
            else
            {
                yield return currentlySkipping ? skipDelay : simpleDelay;
            }

            CharacterRevealed?.Invoke(character);
            currentVisibleCharacterIndex++;
        }

        yield return textboxFullEventDelay;
        CompleteTextRevealed?.Invoke();
        readyForNewText = true;
        currentlySkipping = false;
    }

    private void Skip()
    {
        if (currentlySkipping) return;

        currentlySkipping = true;

        if (!quickSkip)
        {
            StartCoroutine(SkipSpeedupReset());
            return;
        }

        if (typewriterCoroutine != null)
        {
            StopCoroutine(typewriterCoroutine);
        }

        dialogueText.maxVisibleCharacters = dialogueText.textInfo.characterCount;
        readyForNewText = true;
        CompleteTextRevealed?.Invoke();
    }

    private IEnumerator SkipSpeedupReset()
    {
        yield return new WaitUntil(() => dialogueText.maxVisibleCharacters >= dialogueText.textInfo.characterCount);
        currentlySkipping = false;
    }

    //Character Portrait Logic
    public void GusFringTalk() 
    {
        RemovePortraits();
        gusFringPortraits.SetActive(true);
    }

    public void BeHappy()
    {
        RemoveExpressions();
        gusFringHappy.SetActive(true);
    }

    public void BeSad() 
    {
        RemoveExpressions();
        gusFringSad.SetActive(true);
    }
    public void BeAngry()
    {
        RemoveExpressions();
        gusFringAngry.SetActive(true);
    }

    public void BeStunned()
    {
        RemoveExpressions();
        gusFringStunned.SetActive(true);
    }

    public void RemoveExpressions()
    {
        gusFringHappy.SetActive(false);
        gusFringAngry.SetActive(false);
        gusFringSad.SetActive(false);
        gusFringStunned.SetActive(false);
    }

    public void RemovePortraits() 
    {
        gusFringPortraits.SetActive(false);
    }

    private void OnEnable()
    {
        if (inputActions == null)
        {
            inputActions = new InputSystem_Actions();
        }

        inputActions.UI.SkipText.performed += OnSkipPerformed;
        inputActions.UI.SkipText.canceled += OnSkipCanceled;

        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.UI.SkipText.performed -= OnSkipPerformed;
        inputActions.UI.SkipText.canceled -= OnSkipCanceled;

        inputActions.Disable();
    }

    private void OnSkipPerformed(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
    {
        skipInput = true;
    }

    private void OnSkipCanceled(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
    {
        skipInput = false;
    }

}
