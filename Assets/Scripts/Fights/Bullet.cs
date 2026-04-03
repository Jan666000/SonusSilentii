using UnityEngine;

public class Bullet : MonoBehaviour
{
    FightManager fightManager;
    AudioManager audioManager;

    public float bulletLife = 1f;
    public float speed = 1f;

    private Vector2 spawnPoint;
    private float timer = 0f;

    private bool parried = false;
    private Vector2 parryOrigin;
    [SerializeField] private bool isParriable = false;
    [SerializeField] private bool spinnyCircle = false;

    [SerializeField] private AudioClip parrySFX;
    [SerializeField] private bool isTear = false;
    private Vector2 spinnyTarget = new Vector2(0f, -1.5f);

    private void Awake()
    {
        spawnPoint = transform.position;
        fightManager = GameObject.Find("LocalManager").GetComponent<FightManager>();
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }

    public void SetSize(float size)
    {
        transform.localScale = Vector3.one * size;
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    private void Update()
    {
        if (spinnyCircle)
        {
            SpinnyCircleMovement();
            return;
        }

        if (!parried)
        {
            timer += Time.deltaTime;
            if (timer > bulletLife) Destroy(gameObject);
            transform.position = Movement(timer);
        }
        else
        {
            MoveBackToOrigin();
        }
    }

    private Vector2 Movement(float timer)
    {
        if (isParriable)
        {
            float x2 = timer * speed * transform.up.x * -1;
            float y2 = timer * speed * transform.up.y * -1;
            return new Vector2(x2 + spawnPoint.x, y2 + spawnPoint.y);
        }

        if (isTear) 
        {
            float x3 = timer * speed * transform.up.x * -1;
            float y3 = timer * speed * transform.up.y * -1;
            return new Vector2(x3 + spawnPoint.x, y3 + spawnPoint.y);
        }
        float x = timer * speed * transform.right.x;
        float y = timer * speed * transform.right.y;
        return new Vector2(x + spawnPoint.x, y + spawnPoint.y);
    }

    public void Parried()
    {
        if (!parried)
        {
            parried = true;
            parryOrigin = spawnPoint;
            speed *= 2.2f;
            audioManager.PlaySFX(parrySFX);
        }
    }

    private void MoveBackToOrigin()
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            parryOrigin,
            speed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, parryOrigin) < 0.05f)
        {
            DamageEnemy();
            Destroy(gameObject);
        }
    }

    private void DamageEnemy()
    {
        fightManager.DamageEnemy();
    }

    private void SpinnyCircleMovement()
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            spinnyTarget,
            speed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, spinnyTarget) < 0.05f)
            Destroy(gameObject);
    }
}