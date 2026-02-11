using UnityEngine;

public class AIPaddleController : MonoBehaviour
{
    [Header("References")]
    public Transform ball;

    [Header("AI Movement")]
    public float speed = 9f;          // how fast AI moves
    public float deadZone = 0.15f;    // prevents jitter when aligned

    [Header("Clamp")]
    public float minY = -3.8f;
    public float maxY = 3.8f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
{
    if (ball == null) return;

    Rigidbody2D ballRb = ball.GetComponent<Rigidbody2D>();
    if (ballRb == null) return;

    // AI reacts only when ball is moving towards the left side
    if (ballRb.linearVelocity.x >= 0f)
        return;

    float diff = ball.position.y - transform.position.y;

    float move = 0f;
    if (Mathf.Abs(diff) > deadZone)
        move = Mathf.Sign(diff);

    Vector2 newPos = rb.position + Vector2.up * (move * speed * Time.fixedDeltaTime);
    newPos.y = Mathf.Clamp(newPos.y, minY, maxY);

    rb.MovePosition(newPos);
}

}
