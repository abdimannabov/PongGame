using UnityEngine;

public class BallController : MonoBehaviour
{
    public float startSpeed = 8f;
    public float speedIncreasePerHit = 0.5f;
    public float maxSpeed = 18f;

    private Rigidbody2D rb;
    private Vector2 startPos;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPos = transform.position;
    }

    private void Start()
    {
        LaunchBall();
    }

    public void ResetBall()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = startPos;

        // Small delay makes it feel cleaner
        Invoke(nameof(LaunchBall), 0.6f);
    }

    private void LaunchBall()
    {
        // Randomize initial direction (avoid too vertical)
        float xDir = Random.value < 0.5f ? -1f : 1f;
        float yDir = Random.Range(-0.6f, 0.6f);

        Vector2 dir = new Vector2(xDir, yDir).normalized;
        rb.linearVelocity = dir * startSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Speed up when hitting paddles
        if (collision.collider.CompareTag("Paddle"))
        {
            float currentSpeed = rb.linearVelocity.magnitude;
            float newSpeed = Mathf.Min(currentSpeed + speedIncreasePerHit, maxSpeed);

            rb.linearVelocity = rb.linearVelocity.normalized * newSpeed;
        }
    }
}
