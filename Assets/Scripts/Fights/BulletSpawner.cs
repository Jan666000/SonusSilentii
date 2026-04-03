using System.Reflection;
using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    //Attack Creator

    [Header("Global")]

    [SerializeField] private float bulletSpeed = 5f;
    [SerializeField] private float bulletSize = 1f;
    [SerializeField] private float timeBetweenBullets = 0.2f;
    [SerializeField] private float initialDelay;
    [SerializeField] private bool spawnOnPlayer;
    public AttackType attackType;
    public Rotation rotation;
   public enum AttackType
   {
        Bullet,
        Homing,
        Parriable,
        Laser,
        Exploding,
        Circle,
        SpinnyCircle
   }

    [Header("Rotation")]

    [SerializeField] private float rotationSpeed = 2f;
    [SerializeField] private bool curvedBullet = false;
    public enum Rotation 
    {
        None,
        Clockwise,
        Counterclockwise
    }

    [Header("Waves")]

    [SerializeField] private bool waves = false;
    [SerializeField] private float waveTime = 2f;
    [SerializeField] private float timeBetweenWaves = 1.5f;

    [Header("Exploding Bullet")]
    [SerializeField] private float explosionDelay = 2f;

    //Other Variables

    [Header ("Bullet Prefabs")]
    [SerializeField] private GameObject bullet;
    [SerializeField] private GameObject homing;
    [SerializeField] private GameObject parriable;
    [SerializeField] private GameObject laser;
    [SerializeField] private GameObject exploding;
    [SerializeField] private GameObject circle;
    [SerializeField] private GameObject spinnyCircle;

    private Transform player;

    private float spawnTimer = 0f;
    private float waveTimer = 0f;
    private bool inCooldown = false;
    private float initialDelayTimer;

    [HideInInspector] public bool attacking = false;

    private void Awake()
    {
        player = GameObject.Find("Player").transform;
    }
    private void Update()
    {
        if (initialDelayTimer < initialDelay)
        {
            initialDelayTimer += Time.deltaTime;
            return;
        }

        //Spawn bullet at appropiate time
        if (!waves) 
        {
            spawnTimer += Time.deltaTime;
            if(spawnTimer >= timeBetweenBullets) 
            {
                spawnTimer = 0f;
                SpawnBullet();
            }
        }
        else 
        {
            if(!inCooldown) 
            {
                waveTimer += Time.deltaTime;

                spawnTimer += Time.deltaTime;
                if (spawnTimer >= timeBetweenBullets)
                {
                    spawnTimer = 0f;
                    SpawnBullet();
                }

                if(waveTimer >= waveTime) 
                {
                    waveTimer = 0f;
                    inCooldown = true;
                }
            }
            else 
            {
                waveTimer += Time.deltaTime;

                if(waveTimer >= timeBetweenWaves) 
                {
                    waveTimer = 0f;
                    inCooldown = false;
                }
            }
        }

        //Rotate Spawner

        if(rotation != Rotation.None) 
        {
            if(rotation == Rotation.Clockwise) 
            {
                transform.Rotate(0, 0, 1 * rotationSpeed * Time.deltaTime);
            }
            else if(rotation == Rotation.Counterclockwise) 
            {
                transform.Rotate(0, 0, -1 * rotationSpeed * Time.deltaTime);
            }
        }
    }

    private Vector3 GetSpawnPosition()
    {
        return spawnOnPlayer ? player.position : transform.position;
    }
    private void SpawnBullet()
    {
        GameObject newBullet;
        Vector3 pos = GetSpawnPosition();

        if (attackType == AttackType.Bullet)
        {
            if (curvedBullet)
                newBullet = Instantiate(bullet, pos, transform.rotation, transform);
            else
                newBullet = Instantiate(bullet, pos, transform.rotation);

            Bullet bulletScript = newBullet.GetComponent<Bullet>();
            bulletScript.SetSize(bulletSize);
            bulletScript.SetSpeed(bulletSpeed);
        }
        else if (attackType == AttackType.Homing)
        {
            newBullet = Instantiate(homing, pos, transform.rotation);

            HomingBullet bulletScript = newBullet.GetComponent<HomingBullet>();
            bulletScript.SetSize(bulletSize);
            bulletScript.SetSpeed(bulletSpeed);
        }
        else if (attackType == AttackType.Parriable)
        {
            newBullet = Instantiate(parriable, pos,
                Quaternion.Euler(transform.rotation.eulerAngles.x,
                                 transform.rotation.eulerAngles.y,
                                 transform.rotation.eulerAngles.z + 90f));

            Bullet bulletScript = newBullet.GetComponent<Bullet>();
            bulletScript.SetSize(bulletSize);
            bulletScript.SetSpeed(bulletSpeed);
        }
        else if (attackType == AttackType.Exploding)
        {
            newBullet = Instantiate(exploding, pos,
                Quaternion.Euler(transform.rotation.eulerAngles.x,
                                 transform.rotation.eulerAngles.y,
                                 transform.rotation.eulerAngles.z + 90f));

            Bullet bulletScript = newBullet.GetComponent<Bullet>();
            ExplodingBullet explodingBulletScript = newBullet.GetComponent<ExplodingBullet>();

            bulletScript.SetSize(bulletSize);
            bulletScript.SetSpeed(bulletSpeed);
            explodingBulletScript.SetExplodeTime(explosionDelay);
        }
        else if (attackType == AttackType.Laser)
        {
            newBullet = Instantiate(laser, pos,
                Quaternion.Euler(transform.rotation.eulerAngles.x,
                                 transform.rotation.eulerAngles.y,
                                 transform.rotation.eulerAngles.z + 90f));
        }
        else if (attackType == AttackType.Circle)
        {
            newBullet = Instantiate(circle, pos,
                Quaternion.Euler(transform.rotation.eulerAngles.x,
                                 transform.rotation.eulerAngles.y,
                                 transform.rotation.eulerAngles.z + 90f));
        }
        else if (attackType == AttackType.SpinnyCircle)
        {
            newBullet = Instantiate(spinnyCircle, pos,
                Quaternion.Euler(transform.rotation.eulerAngles.x,
                                 transform.rotation.eulerAngles.y,
                                 transform.rotation.eulerAngles.z + 90f));
        }
    }
}
