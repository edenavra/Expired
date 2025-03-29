using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float speed;
        [SerializeField] private PlayerData playerData;
        private float _currentSpeed;
        private Rigidbody2D _rb;
        [SerializeField] private float playerGravity;

        public void Start()
        {
            _rb = GetComponent<Rigidbody2D>();
        }
    
        void Update()
        {
            Move();
            ControlPlayerPyhsics();
        }

        private void ControlPlayerPyhsics()
        {
            
            if (playerData.CurrentPlatform != null)
            {
                Debug.Log("entered!");
                playerData.CurrentPlatform.
                    UpdateOnPlatform(playerData,this,
                        () =>{
                    _rb.gravityScale = 1 + (playerData.PlayerFat - playerData.playerInitialFat) * playerGravity;
                    return _rb.gravityScale;
                });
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

            _currentSpeed = speed + Mathf.Abs(10-playerData.PlayerFat) * 0.1f;  
            transform.position += new Vector3(moveInput.x, 0, 0) * (_currentSpeed * Time.deltaTime);
        }

        public void StopHorizontalMovement()
        {
            _rb.linearVelocityY = 0;
        }

        public void GoDown()
        {
            _rb.linearVelocityY = Vector2.down.y;
        }
    }
}
