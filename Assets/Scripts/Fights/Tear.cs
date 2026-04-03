using UnityEngine;

public class Tear : MonoBehaviour
{
    [SerializeField] private float forceX = 5f;
    [SerializeField] private float forceY = 5f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        rb.AddForce(new Vector2(forceX, forceY), ForceMode2D.Impulse);
    }
}