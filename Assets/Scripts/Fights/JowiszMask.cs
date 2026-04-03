using UnityEngine;

public class JowiszMask : MonoBehaviour
{
    [SerializeField] private Vector2 targetPosition;
    [SerializeField] private float moveSpeed = 5f;
    private bool moving = true;
    private void Update()
    {
        if (!moving) return;

        transform.position = Vector2.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, targetPosition) <= 0.01f)
        {
            transform.position = targetPosition;
            moving = false;
        }
    }
}