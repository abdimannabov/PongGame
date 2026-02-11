using UnityEngine;

public class PaddleController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 10f;
    public KeyCode upKey = KeyCode.W;
    public KeyCode downKey = KeyCode.S;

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
        float move = 0f;
        if (Input.GetKey(upKey)) move = 1f;
        if (Input.GetKey(downKey)) move = -1f;

        Vector2 newPos = rb.position + Vector2.up * (move * speed * Time.fixedDeltaTime);
        newPos.y = Mathf.Clamp(newPos.y, minY, maxY);

        rb.MovePosition(newPos);
    }
}
