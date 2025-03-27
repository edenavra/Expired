using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class JumpingScript : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private float jumpForce = 5f;
    private bool isPlayerOnPlatform = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0; // Disable gravity initially
    }

    void Update()
    {
        if (isPlayerOnPlatform && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rb.linearVelocity = Vector2.up * jumpForce;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerOnPlatform = true;
            rb.gravityScale = PlatformManager.Instance.GetGravityScale(); // Enable gravity when player collides
        }
    }

    public void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isPlayerOnPlatform = false;
            rb.linearVelocityY = 0;
            rb.gravityScale = 0; // Disable gravity when player exits
        }
    }
}