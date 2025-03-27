using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private PlayerData playerData;
        private Rigidbody2D _rb;
        public void Start()
        {
            _rb = GetComponent<Rigidbody2D>();
        }
    
        void Update()
        {
            Move();
            if (playerData.CurrentPlatform != null)
            {
                Debug.Log("entered!");
                _rb.gravityScale = playerData.PlayerFat * 0.2f;
                playerData.CurrentPlatform.UpdateOnPlatform(playerData.PlayerFat);
            }
        }
    
        private void Move()
        {
            
            //TODO : make a ray cast so we wont move into blocks
            Vector2 moveInput = Vector2.zero;

            if (Keyboard.current.leftArrowKey.isPressed)
            {
                moveInput.x -= 1;
            }
            else if (Keyboard.current.rightArrowKey.isPressed)
            {
                moveInput.x += 1;
            }

            transform.position += new Vector3(moveInput.x, 0, 0) * (moveSpeed * Time.deltaTime);
        }

        public void StopHorizontalMovement()
        {
            _rb.linearVelocityY = 0;
        }
    }
}
