using UnityEngine;
using TMPro;
using System.Collections;
using static UnityEngine.Rendering.DebugUI;

public class Credits : MonoBehaviour
{
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float stayDuration = 1.5f;
    [SerializeField] private float gapDuration = 0.5f; 

    [SerializeField] private TMP_Text jan;
    [SerializeField] private TMP_Text antoni;
    [SerializeField] private TMP_Text tim;
    [SerializeField] private TMP_Text fabian;

    [SerializeField] private GameObject fullCredits;
    private bool isFullCredits = false;
    [SerializeField] private float scrollSpeed = 50f;
    [SerializeField] private Transform fullCreditsPos;

    private void Start()
    {
        HideAllTexts();
        StartCoroutine(PlayCreditsSequence());
    }

    private void Update()
    {
        if (!isFullCredits) return;

        fullCreditsPos.Translate(Vector3.up * scrollSpeed * Time.deltaTime);
    }

    private void HideAllTexts()
    {
        TMP_Text[] texts = { jan, antoni, tim, fabian };
        foreach (var t in texts)
        {
            Color c = t.color;
            c.a = 0f;
            t.color = c;
        }
    }

    private IEnumerator PlayCreditsSequence()
    {
        yield return new WaitForSeconds(gapDuration);
        yield return FadeText(jan);
        yield return new WaitForSeconds(gapDuration);

        yield return FadeText(antoni);
        yield return new WaitForSeconds(gapDuration);

        yield return FadeText(tim);
        yield return new WaitForSeconds(gapDuration);

        yield return FadeText(fabian);
        yield return new WaitForSeconds(gapDuration);

        RollCredits();
    }

    private IEnumerator FadeText(TMP_Text text)
    {
        Color c = text.color;
        c.a = 0f;
        text.color = c;

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Clamp01(t / fadeDuration);
            text.color = c;
            yield return null;
        }

        yield return new WaitForSeconds(stayDuration);

        t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Clamp01(1f - (t / fadeDuration));
            text.color = c;
            yield return null;
        }

        c.a = 0f;
        text.color = c;
    }

    private void RollCredits()
    {
        fullCredits.SetActive(true);
        isFullCredits = true;
    }
}