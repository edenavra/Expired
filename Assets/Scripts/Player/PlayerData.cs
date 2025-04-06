using System;
using Attributes;
using Enemies.Ovesh_Drops;
using Food;
using Generics.MonoPool;
using Platform;
using UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Player
{
    public class PlayerData : MonoBehaviour
    {
        [Header("Player Scripts")]
        [SerializeField] PlayerMovement playerMovement;
        [Header("Player Values")]
        [SerializeField,ReadOnly] private SickStates currentState = SickStates.NotSick; 
        public SickStates GetCurrentState() => currentState;
        [Header("Layer Setup")]
        [SerializeField] private GameLayers gameLayers;

        [Header("Ceiling Check")]
        [SerializeField] private float ceilingCheckDistance;
        public bool IsCeilingAbove { get; private set; }

        [Header("Floor Check")]
        [SerializeField] private float platformBeneathCheckDistance;
        private bool _hasFloorHit;
        [Header("In Front Check")]
        [SerializeField] private float inFrontChekcingDistance;

        [SerializeField] private float inFrontRaycastBoxWidth;
        public bool ObstacleInFront { get; private set; }
        public IPlatform CurrentPlatform { get; private set; }
        
        [Header("UI")]
        [SerializeField] private FoodBarController foodBar;

        private Vector2 _left;
        private Vector2 _right;
        private bool _isRightAbove;
        private bool _isLeftAbove;
        private float _width;
        private float _height;
        private Vector2 _direction;
        private Vector2 _centerOfCollider;
        private BoxCollider2D _col;
        private Vector2 _inFrontBoxSize;


        public void Awake()
        {
            _col = GetComponent<BoxCollider2D>(); 
            _centerOfCollider = _col.bounds.center;
            _width = _col.bounds.size.x;
            _height = _col.bounds.size.y;
        }
        private void Start()
        {
            if (foodBar == null)
            {
                foodBar = Object.FindAnyObjectByType<FoodBarController>();
            }
            UpdateFoodBar();
        }

        
        void Update()
        {
            UpdateColliderFields();
            CheckPlatformBelowAndAbove();
            CheckPlatformObstacleInFront();
        }

        private void UpdateColliderFields()
        {
            _centerOfCollider = _col.bounds.center;
            _left = _centerOfCollider + new Vector2(-_width / 3f,0);
            _right = _centerOfCollider + new Vector2(_width / 3f,0);
            _direction = new Vector2(playerMovement.FacingDirection,0);
        }

        private void CheckPlatformObstacleInFront()
        {
            _inFrontBoxSize = new Vector2(inFrontRaycastBoxWidth,_height);
            RaycastHit2D hit = Physics2D.BoxCast(
                _centerOfCollider,      
                _inFrontBoxSize,        
                0f,          
                _direction,   
                inFrontChekcingDistance,    
                gameLayers.platformLayer | gameLayers.obstacleLayer
            );
            
            ObstacleInFront = hit.collider != null;
        }


        private void CheckPlatformBelowAndAbove()
        {
            // 1) Check if there's a ceiling above
            
            RaycastHit2D hitLeft = Physics2D.Raycast(
                _left,
                Vector2.up,
                ceilingCheckDistance,
                gameLayers.platformLayer | gameLayers.obstacleLayer
            );

            RaycastHit2D hitRight = Physics2D.Raycast(
                _right,
                Vector2.up,
                ceilingCheckDistance,
                gameLayers.platformLayer | gameLayers.obstacleLayer
            );

            _isRightAbove = hitRight.collider != null;
            _isLeftAbove = hitLeft.collider != null;
            IsCeilingAbove = _isRightAbove || _isLeftAbove;
            
            // 2) Check if there's a platform below
            RaycastHit2D floorHitRight = Physics2D.Raycast(
                _right,
                Vector2.down,
                platformBeneathCheckDistance,
                gameLayers.platformLayer
            );
            
            RaycastHit2D floorHitLeft = Physics2D.Raycast(
                _left,
                Vector2.down,
                platformBeneathCheckDistance,
                gameLayers.platformLayer
            );
            
            
            
             _hasFloorHit = playerMovement.FacingDirection ==  1 ? 
                 floorHitLeft.collider != null : floorHitRight.collider != null;
            if (!_hasFloorHit && CurrentPlatform == null) return;
            if (!_hasFloorHit)
            {
                CurrentPlatform.OnPlatformExit(playerMovement);
                CurrentPlatform = null;
                return;
            }
            IPlatform raycastPlatform = playerMovement.FacingDirection ==  1 ? 
                floorHitLeft.collider.GetComponent<IPlatform>() : floorHitRight.collider.GetComponent<IPlatform>();
            
            if (raycastPlatform != CurrentPlatform)
            {
                if(CurrentPlatform != null) CurrentPlatform.OnPlatformExit(playerMovement);
                CurrentPlatform = raycastPlatform;
                CurrentPlatform.OnPlatformEnter();
            }
        }

        private void OnDrawGizmosSelected()
        {
            //ceiling gizmos
            Gizmos.color = _isRightAbove ? Color.green : Color.red;
            Gizmos.DrawLine(_right, (Vector3)_right + Vector3.up * ceilingCheckDistance);
            Gizmos.color = _isLeftAbove ? Color.green : Color.red;
            Gizmos.DrawLine(_left, (Vector3)_left + Vector3.up * ceilingCheckDistance);
            
            //bottom gizmos
            Gizmos.color = _hasFloorHit ? Color.green : Color.red;
            Vector3 currentRaycastStartingPosition =  playerMovement.FacingDirection == 1 ? _left : _right;
            Gizmos.DrawLine(currentRaycastStartingPosition , currentRaycastStartingPosition + Vector3.down * platformBeneathCheckDistance);
            
            //in front gizmos
            Gizmos.color = ObstacleInFront ? Color.green : Color.red;
            Vector2 castEnd = _centerOfCollider + _direction * inFrontChekcingDistance;
            Gizmos.DrawCube(castEnd, _inFrontBoxSize);
            Gizmos.color = Color.black;
            Gizmos.DrawWireCube(castEnd, _inFrontBoxSize);
        }

        public void OnTriggerEnter2D(Collider2D other)
        {
            if ((1 << other.gameObject.layer & gameLayers.foodLayer) != 0)
            {
                IFood food = other.gameObject.GetComponent<IFood>();
                playerMovement.AnimateFoodEffect(food);
                food.Activate((int addValue)
                    => currentState =
                        (SickStates) Mathf.Clamp((int)currentState + addValue, (int)SickStates.NotSick, (int)SickStates.VerySick));
                UpdateFoodBar();
            }
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            
            
            if ((1 << collision.gameObject.layer & gameLayers.deathTriggerLayer) != 0)
            {
                if (collision.transform.position.y > transform.position.y) 
                    FinishGame(ScreenTexts.PlayerFlewTooHigh);
                else if(currentState == SickStates.VerySick) 
                    FinishGame(ScreenTexts.PlayerIsTooHeavy);
                else 
                    FinishGame(ScreenTexts.PlayerFall);
                
                OveshPool.Instance.HitOveshDrop();
            }

            if ((1 << collision.gameObject.layer & gameLayers.oveshLayer) != 0)
                FinishGame(ScreenTexts.OveshGotPlayer);
            
            if ((1 << collision.gameObject.layer & gameLayers.trophyLayer) != 0)
            {
                collision.gameObject.SetActive(false);
                FinishGame(ScreenTexts.Victory);
            }
        }

        private void FinishGame(ScreenTexts messageToRender)
        {
            SoundManager.Instance.StopBackgroundMusic();
            if (messageToRender == ScreenTexts.Victory)
            {
                SoundManager.Instance.PlaySound(SoundManager.SoundType.WinSpray, transform, false, 0f, 0.8f);
                SoundManager.Instance.PlaySound(SoundManager.SoundType.WinClap, transform, false, 1.5f, 0.8f); // השהיה של 1.5 שניות
            }
            else
            {
                SoundManager.Instance.PlaySound(SoundManager.SoundType.Lose, transform);
            }
            GameManager.Instance.LoadEndGame(messageToRender);
            OveshPool.Instance.HitOveshDrop();
            gameObject.SetActive(false);
        }

        private void UpdateFoodBar()
        {
            if (foodBar != null)
            {
                foodBar.SetFoodValue(this);
            }
        }
       
    }
}