using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private Vector2 moveInput;
    private Rigidbody2D rb;
    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveInput = Vector2.zero;

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            moveInput.x = -1;
        }
        else if (Keyboard.current.rightArrowKey.isPressed)
        {
            moveInput.x = 1;
        }

        transform.position += new Vector3(moveInput.x, 0, 0) * (moveSpeed * Time.deltaTime);
    }

    public void OnCollisionExit2D(Collision2D other)
    {
        if(other.gameObject.CompareTag("MovingPlatform"))
             rb.linearVelocityY = 0;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Fruit"))
        {
            moveSpeed -= 0.5f;
            rb.gravityScale=PlatformManager.Instance.GetGravityScale();
        }
        
    }
}
