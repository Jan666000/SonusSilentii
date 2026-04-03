using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FadeToBlack : MonoBehaviour
{
    [SerializeField] private float fadeTime = 2f;

    private Image img;
    private float timer = 0f;
    private bool done = false;

    void Awake()
    {
        img = GetComponent<Image>();
        Color c = img.color;
        c.a = 0f;
        img.color = c;
    }

    void Update()
    {
        if (done) return;

        timer += Time.deltaTime;
        float t = timer / fadeTime;

        Color c = img.color;
        c.a = Mathf.Clamp01(t);
        img.color = c;

        if (t >= 1f)
        {
            done = true;
            StartFinalCutscene();
        }
    }

    void StartFinalCutscene()
    {
        SceneManager.LoadScene("TrainScene");
    }
}