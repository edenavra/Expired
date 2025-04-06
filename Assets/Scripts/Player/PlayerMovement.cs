using Attributes;
using Food;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

namespace Player
{
    public class PlayerMovement : MonoBehaviour
    {
        private static readonly int FallAnimator = Animator.StringToHash("fall");
        private static readonly int MoveAnimator = Animator.StringToHash("move");
        private static readonly int Bad = Animator.StringToHash("Bad");
        private static readonly int Good = Animator.StringToHash("Good");

        [Header("Player Scripts")]
        [SerializeField] private PlayerData playerData;
        
        
        [Header("Player Movement")]
        [SerializeField,ReadOnly] private float currentSpeed;
        [SerializeField,ReadOnly] private float currentGravity;
        [SerializeField,ReadOnly] private Vector2 currentMoveInput;
        [SerializeField] private float speed;
        [SerializeField] [Range(0.1f, 3f)] private float playerInitialGravity;
        [SerializeField] [Range(0.1f, 2f)] private float playerHeavyEffectOnGravity;
        [SerializeField] [Range(0.1f, 2f)] private float playerHeavyEffectOnSpeed;
        
        public int FacingDirection { get; private set; }
        private Rigidbody2D _rb;
        
        [Header("Player Animation")]
        [SerializeField] private Animator animator;
        [SerializeField] private RuntimeAnimatorController notSickAnimator;
        [SerializeField] private AnimatorOverrideController aLittleSickAnimator;
        [SerializeField] private AnimatorOverrideController mediumSickAnimator;
        [SerializeField] private AnimatorOverrideController verySickAnimator;
        [SerializeField] [Range(0f, 2f)] private float speedDownFallAniamtion;
        [SerializeField] private Animator sparkAnimator;
        


        public void Start()
        {
            FacingDirection = 1;
            _rb = GetComponent<Rigidbody2D>();
        }
    
        void Update()
        {
            Move();
            Animate();
            ControlPlayerPyhsics();
        }

        private void Animate()
        {
            ChooseAnimationController(playerData.GetCurrentState());
            animator.SetBool(FallAnimator,false);
            animator.SetBool(MoveAnimator,false);
            
            if (playerData.CurrentPlatform == null && _rb.linearVelocityY < -speedDownFallAniamtion) 
            {
                animator.SetBool(FallAnimator,true);
            }
            else if (currentMoveInput.x != 0)
            {
                animator.SetBool(MoveAnimator,true); 
                FacingDirection = (int)Mathf.Sign(currentMoveInput.x);
            }
            
            
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * FacingDirection;
            transform.localScale = scale;
        }

        private void ChooseAnimationController(SickStates currentState)
        {
            switch (currentState)
            {
                case SickStates.NotSick:
                    animator.runtimeAnimatorController = notSickAnimator;
                    break;
                case SickStates.ALittleSick:
                    animator.runtimeAnimatorController = aLittleSickAnimator;
                    break;
                case SickStates.MediumSick:
                    animator.runtimeAnimatorController = mediumSickAnimator;
                    break;
                case SickStates.VerySick:
                    animator.runtimeAnimatorController = verySickAnimator;
                    break;
            }
        }

        private void ControlPlayerPyhsics()
        {
            
            if (playerData.CurrentPlatform != null)
            {
                playerData.CurrentPlatform.
                    UpdateOnPlatform(playerData,this,
                        () =>{
                    _rb.gravityScale = playerInitialGravity + (playerData.GetCurrentState() - SickStates.NotSick) 
                        * playerHeavyEffectOnGravity;
                    // we don't want negative physics in case someone changes inspector values
                    _rb.gravityScale = Mathf.Max(0.1f, _rb.gravityScale);
                    currentGravity =_rb.gravityScale;
                    return _rb.gravityScale;
                });
            }
        }

        private void Move()
        {
            currentMoveInput = Vector2.zero;
            if (Keyboard.current.leftArrowKey.isPressed)
            {
                currentMoveInput.x -= 1;
            }
            else if (Keyboard.current.rightArrowKey.isPressed)
            {
                currentMoveInput.x += 1;
            }
            
            if (!playerData.ObstacleInFront)
            {
                currentSpeed = speed + (SickStates.NotSick - playerData.GetCurrentState()) * playerHeavyEffectOnSpeed;
                currentSpeed = Mathf.Max(currentSpeed, 0.5f);
                transform.position += new Vector3(currentMoveInput.x, 0, 0) * ( currentSpeed * Time.deltaTime);
            }
            
        }

        

        public void StopHorizontalMovement()
        {
            _rb.linearVelocityY = 0;
        }

        public void GoDown(float playerMoveInExit)
        {
            _rb.linearVelocityY = playerMoveInExit;
        }

        public void AnimateFoodEffect(IFood food)
        {
            int type = food.GetFoodType();
            if (type >= 0)
            {
                sparkAnimator.SetTrigger(Bad);
            }
            else
            {
                sparkAnimator.SetTrigger(Good);
            }
        }
    }
}
