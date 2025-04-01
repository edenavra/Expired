using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerMovement : MonoBehaviour
    {
        private static readonly int FallAnimator = Animator.StringToHash("fall");
        private static readonly int MoveAnimator = Animator.StringToHash("move");
        
        [Header("Player Scripts")]
        [SerializeField] private PlayerData playerData;
        
        
        [Header("Player Movement")]
        [SerializeField,ReadOnly] private float currentSpeed;
        [SerializeField,ReadOnly] private float currentGravity;
        [SerializeField] private float speed;
        [SerializeField] [Range(0.1f, 3f)] private float playerInitialGravity;
        [SerializeField] [Range(0.1f, 2f)] private float playerHeavyEffectOnGravity;
        [SerializeField] [Range(0.1f, 2f)] private float playerHeavyEffectOnSpeed;
        public int FacingDirection { get; private set; }
        private Rigidbody2D _rb;
        
        [Header("Player Animation")]
        [SerializeField] private Animator animator;
        [SerializeField] [Range(0f, 2f)] private float speedDownFallAniamtion;
        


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
                    currentGravity =_rb.gravityScale;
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
            
            animator.SetBool(FallAnimator,false);
            animator.SetBool(MoveAnimator,false);

            if (playerData.CurrentPlatform == null && _rb.linearVelocityY < -speedDownFallAniamtion) 
            {
                animator.SetBool(FallAnimator,true);
            }
            else if (moveInput.x != 0)
            {
                animator.SetBool(MoveAnimator,true); 
                FacingDirection = (int)Mathf.Sign(moveInput.x);
                Vector3 scale = transform.localScale;
                scale.x = Mathf.Abs(scale.x) * Mathf.Sign(moveInput.x);
                transform.localScale = scale;
            }

            if (!playerData.ObstacleInFront)
            {
                currentSpeed = speed + (playerData.playerInitialHeavy-playerData.PlayerHeavy) * playerHeavyEffectOnSpeed;
                currentSpeed = Mathf.Max(currentSpeed, 0.5f);
                transform.position += new Vector3(moveInput.x, 0, 0) * ( currentSpeed * Time.deltaTime);
            }
            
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
