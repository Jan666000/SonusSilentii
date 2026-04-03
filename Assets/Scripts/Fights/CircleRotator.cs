using UnityEngine;

public class CircleRotator : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 40f;

    private int direction;

    private void Start()
    {
        rotateSpeed = Random.Range(40f, 80f);
        float randomZ = Random.Range(0f, 360f);
        transform.rotation = Quaternion.Euler(0f, 0f, randomZ);

        direction = Random.value < 0.5f ? 1 : -1;
    }

    private void Update()
    {
        transform.Rotate(0f, 0f, rotateSpeed * direction * Time.deltaTime);
    }
}
