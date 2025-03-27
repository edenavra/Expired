using System;
using DefaultNamespace.UI;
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
        if (other.gameObject.CompareTag("DeathSpace"))
        {
           GameManager.Instance.ScreenText = ScreenTexts.PlayerFall;
        }
        if(other.gameObject.CompareTag("Ovesh"))
        {
            GameManager.Instance.ScreenText = ScreenTexts.OveshGotPlayer;
        }

        if (other.gameObject.CompareTag("Trophy"))
        {
            GameManager.Instance.ScreenText = ScreenTexts.Victory;
        }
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
