using UnityEngine;

public class MoveObject : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float speed = 2f;

    private Transform target;

    private void Start()
    {
        target = pointB;
    }

    private void Update()
    {
        Vector2 current = transform.position;
        Vector2 destination = target.position;

        Vector2 newPos = Vector2.MoveTowards(current, destination, speed * Time.deltaTime);
        transform.position = new Vector3(newPos.x, newPos.y, transform.position.z);

        if (Vector2.Distance(current, destination) < 0.01f)
        {
            target = (target == pointA) ? pointB : pointA;
        }
    }
}