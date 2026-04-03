using UnityEngine;

public class FightPlayer : MonoBehaviour
{
    InputSystem_Actions inputActions;
    FightManager fightManager;
    AudioManager audioManager;
    Bullet bullet;

    private Rigidbody2D rb;

    [SerializeField] private float movementSpeed = 50f;

    private float parryTimer = 0f;
    private bool isParrying = false;
    private bool onCooldown = false;
    [SerializeField] private float parryDuration;
    [SerializeField] private float parryCooldown;
    private bool insideBullet = false;

    [SerializeField] private AudioClip playerHit;
    private Vector2 moveInput;

    private bool inLaser = false;
    private float laserTime = 0f;

    private bool invulnerable = false;
    private float invulTime = 0f;
    [SerializeField] private float invulDuration = 0.3f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        fightManager = GameObject.Find("LocalManager").GetComponent<FightManager>();
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        inputActions = new InputSystem_Actions();
        inputActions.Enable();

        inputActions.TopdownPlayer.Walking.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        inputActions.TopdownPlayer.Walking.canceled += ctx => moveInput = Vector2.zero;

        inputActions.TopdownPlayer.Interact.performed += ctx => StartParry();
    }

    private void FixedUpdate()
    {
        UpdateMovement();
    }

    private void UpdateMovement()
    {
        rb.linearVelocity = moveInput * movementSpeed * Time.deltaTime;

        if (insideBullet && isParrying)
        {
            bullet.Parried();
        }
    }

    private void Update()
    {
        if (isParrying)
        {
            if (parryTimer < parryDuration)
            {
                parryTimer += Time.deltaTime;
            }
            else
            {
                isParrying = false;
                parryTimer = 0f;
                onCooldown = true;
            }
        }

        if (onCooldown)
        {
            if (parryTimer < parryCooldown)
            {
                parryTimer += Time.deltaTime;
            }
            else
            {
                parryTimer = 0f;
                onCooldown = false;
            }
        }

        if (invulnerable)
        {
            invulTime += Time.deltaTime;
            if (invulTime >= invulDuration)
            {
                invulnerable = false;
                invulTime = 0f;
            }
        }

        if (inLaser && !invulnerable)
        {
            laserTime += Time.deltaTime;

            if (laserTime >= 1f)
            {
                laserTime = 0f;
                fightManager.DamagePlayer();
                audioManager.PlaySFX(playerHit);
                invulnerable = true;
            }
        }
    }

    private void StartParry()
    {
        if (!onCooldown && !isParrying)
        {
            isParrying = true;
            parryTimer = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Bullet" && !invulnerable)
        {
            fightManager.DamagePlayer();
            audioManager.PlaySFX(playerHit);
            Destroy(collision.gameObject);
            invulnerable = true;
        }

        if (collision.gameObject.tag == "Parriable")
        {
            bullet = collision.GetComponentInParent<Bullet>();
            insideBullet = true;
        }

        if (collision.gameObject.tag == "Laser" && !invulnerable)
        {
            inLaser = true;
            laserTime = 0f;
            fightManager.DamagePlayer();
            audioManager.PlaySFX(playerHit);
            invulnerable = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Parriable")
        {
            insideBullet = false;
        }

        if (collision.gameObject.tag == "Laser")
        {
            inLaser = false;
            laserTime = 0f;
        }
    }
}