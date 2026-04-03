using UnityEngine;

public class ExplodingBullet : MonoBehaviour
{
    AudioManager audioManager;

    [SerializeField] private GameObject smallBulletPrefab;
    [SerializeField] private AudioClip explosionSFX;

    private void Awake()
    {
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }
    public void SetExplodeTime(float delay) 
    {
        Invoke(nameof(Explode), delay);
    }
    private void Explode()
    {
        audioManager.PlaySFX(explosionSFX);
        for (int i = 1; i <= 10; i++)
        {
            float angle = 36f * i;

            Quaternion rot = Quaternion.Euler(0f, 0f, angle);

            Instantiate(smallBulletPrefab, transform.position, rot);
        }

        Destroy(gameObject);
    }
}