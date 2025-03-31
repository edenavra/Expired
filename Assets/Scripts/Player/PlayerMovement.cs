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
        [SerializeField] [Range(0.1f, 2f)] private float playerInitialGravity;
        [SerializeField] [Range(0.1f, 0.5f)] private float playerHeavyEffectOnGravity;
        [SerializeField] [Range(0.1f, 1f)] private float playerHeavyEffectOnSpeed;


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
                    _rb.gravityScale = playerInitialGravity + (playerData.PlayerHeavy - playerData.playerInitialHeavy) 
                        * playerHeavyEffectOnGravity;
                    // we don't want negative physics
                    _rb.gravityScale = Mathf.Max(0.1f, _rb.gravityScale);
                    return _rb.gravityScale;
                });
            }
        }

        private void Move()
        {
            
            Vector2 moveInput = Vector2.zero;
            if (Keyboard.current.leftArrowKey.isPressed)
            {
                moveInput.x -= 1;
            }
            else if (Keyboard.current.rightArrowKey.isPressed)
            {
                moveInput.x += 1;
            }

            _currentSpeed = speed + Mathf.Abs(playerData.MaxPlayerHeavy-playerData.PlayerHeavy) * playerHeavyEffectOnSpeed;  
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
