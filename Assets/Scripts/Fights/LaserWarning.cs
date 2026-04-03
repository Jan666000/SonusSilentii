using UnityEngine;

public class LaserWarning : MonoBehaviour
{
    [Header("Fade Settings")]
    public float fadeInTime = 1f;
    public float fadeOutTime = 0.2f;
    [Range(0f, 1f)] public float maxAlpha = 1f;

    [Header("Laser")]
    public GameObject laserPrefab;

    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        Color c = sr.color;
        c.a = 0f;
        sr.color = c;
    }

    private void Start()
    {
        StartCoroutine(FadeRoutine());
    }

    private System.Collections.IEnumerator FadeRoutine()
    {
        float t = 0f;

        // Fade In
        while (t < fadeInTime)
        {
            t += Time.deltaTime;
            float a = Mathf.Clamp01(t / fadeInTime) * maxAlpha;

            Color c = sr.color;
            c.a = a;
            sr.color = c;

            yield return null;
        }

        // Spawn the laser
        Instantiate(laserPrefab, transform.position, transform.rotation);

        // Fade Out
        t = 0f;
        while (t < fadeOutTime)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(maxAlpha, 0f, t / fadeOutTime);

            Color c = sr.color;
            c.a = a;
            sr.color = c;

            yield return null;
        }

        Destroy(gameObject);
    }
}