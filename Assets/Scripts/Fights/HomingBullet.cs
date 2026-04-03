using UnityEngine;

public class HomingBullet : MonoBehaviour
{
    private float speed = 15f;

    [SerializeField] private float homingTime = 1f;

    private Transform target;
    private float timer;
    private Vector2 lastDirection;

    private void Awake()
    {
        target = GameObject.Find("Player").GetComponent<Transform>();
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
        timer += Time.deltaTime;

        if (timer <= homingTime && target != null)
        {
            // Calculate direction toward target
            Vector2 direction = (target.position - transform.position).normalized;
            lastDirection = direction;
            float offset = 90f;
            Vector3 rotDirection = target.position - transform.position;
            direction.Normalize();
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.AngleAxis(angle + offset, Vector3.forward);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 8f * Time.deltaTime);
            transform.position += (Vector3)(direction * speed * Time.deltaTime);
        }
        else
        {
            // Continue in last known direction
            transform.position += (Vector3)(lastDirection * speed * Time.deltaTime);
        }
    }
}