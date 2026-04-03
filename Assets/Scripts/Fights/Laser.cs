using UnityEngine;
using System.Collections;

public class Laser : MonoBehaviour
{
    [Header("Timings")]
    public float expandTime = 0.2f;
    public float activeTime = 1f;
    public float collapseTime = 0.2f;

    [Header("Flip Settings")]
    public float flipInterval = 0.05f; // how often X inverts

    private Vector3 originalScale;
    private bool running = true;

    private void Start()
    {
        originalScale = transform.localScale;

        // Start compressed
        transform.localScale = new Vector3(0f, originalScale.y, originalScale.z);

        StartCoroutine(FlipRoutine());
        StartCoroutine(LaserRoutine());
    }

    private IEnumerator LaserRoutine()
    {
        // Fade in
        yield return ScaleX(0f, 1f, expandTime);

        // Active
        yield return new WaitForSeconds(activeTime);

        // Fade out
        yield return ScaleX(1f, 0f, collapseTime);

        running = false;
        Destroy(gameObject);
    }

    private IEnumerator ScaleX(float from, float to, float duration)
    {
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float x = Mathf.Lerp(from, to, t / duration);

            transform.localScale = new Vector3(
                x * originalScale.x,
                transform.localScale.y,
                transform.localScale.z
            );

            yield return null;
        }

        transform.localScale = new Vector3(
            to * originalScale.x,
            transform.localScale.y,
            transform.localScale.z
        );
    }

    private IEnumerator FlipRoutine()
    {
        while (running)
        {
            yield return new WaitForSeconds(flipInterval);

            transform.localScale = new Vector3(
                -transform.localScale.x,
                transform.localScale.y,
                transform.localScale.z
            );
        }
    }
}