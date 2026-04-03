using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InitialQuote : MonoBehaviour
{
    public SaveManager saveManager;

    [SerializeField] private GameObject quote;
    [SerializeField] private TMP_Text quoteText;
    [SerializeField] private Image background;

    private bool hasShownQuote = false;
    private bool quoteShown = false;
    private bool fadingOut = false;

    private float alphaValue = 1f;
    [SerializeField] private float showTime = 4f;
    private float timer = 0f;

    private void Awake()
    {
        saveManager = GameObject.Find("SaveManager").GetComponent<SaveManager>();

        quote.SetActive(false);

        SetAlpha(1f);
    }

    private void Update()
    {
        if (saveManager.firstPlaySession && !hasShownQuote)
        {
            ShowQuote();
        }

        if (quoteShown)
        {
            timer += Time.deltaTime;

            if (timer >= showTime)
            {
                fadingOut = true;
            }

            if (fadingOut)
            {
                alphaValue -= Time.deltaTime * 0.4f;
                alphaValue = Mathf.Clamp01(alphaValue);

                SetAlpha(alphaValue);

                if (alphaValue <= 0f)
                {
                    quoteShown = false;

                    quote.SetActive(false);
                    background.gameObject.SetActive(false);
                }
            }
        }
    }

    void ShowQuote()
    {
        Debug.Log("Show quote");

        quote.SetActive(true);
        background.gameObject.SetActive(true);

        alphaValue = 1f;
        SetAlpha(1f);

        quoteShown = true;
        hasShownQuote = true;
        fadingOut = false;
        timer = 0f;

        saveManager.firstPlaySession = false;
        saveManager.SaveGameData();
    }

    void SetAlpha(float a)
    {
        quoteText.color = new Color(1f, 1f, 1f, a);

        Color bgColor = background.color;
        background.color = new Color(bgColor.r, bgColor.g, bgColor.b, a * 2);
    }
}