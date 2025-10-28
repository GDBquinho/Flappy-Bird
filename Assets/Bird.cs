using UnityEngine;
using UnityEngine.InputSystem;

public class FlappyBirdController : MonoBehaviour
{
    public float jumpForce = 5f;

    private Rigidbody2D rb;
    private bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isDead)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame)
        {
            Jump();
        }
    }

    void Jump()
    {
        rb.linearVelocity = Vector2.up * jumpForce;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Die();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Score"))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.AdicionarPonto();
            }
        }
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;
        rb.linearVelocity = Vector2.zero;

        if (GameManager.instance != null)
        {
            GameManager.instance.GameOver();
        }
    }
}