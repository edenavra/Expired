using System;
using Food;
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
        [SerializeField,ReadOnly] public int playerInitialHeavy = 1; 
        public int PlayerHeavy { get; private set; }
        [SerializeField,ReadOnly] private int maxHeavy = 4;
        public int MaxPlayerHeavy { get; private set; }
        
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
        private Vector2 _bottom;
        private Vector2 _top;
        private Vector2 _direction;
        private bool _hitMidInFrontBool;
        private bool _hitTopInFrontBool;
        private bool _hitBottomInFrontBool;


        public void Awake()
        {
            BoxCollider2D col = GetComponent<BoxCollider2D>(); 
            _width = col.size.x * transform.localScale.x;
            _height = col.size.y * transform.localScale.y;
            PlayerHeavy = playerInitialHeavy;
            MaxPlayerHeavy = maxHeavy;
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
            CheckPlatformBelowAndAbove();
            CheckPlatformObstacleInFront();
        }

        private void CheckPlatformObstacleInFront()
        {
            _bottom = (Vector2)transform.position + new Vector2(0, -_height / 4);
            _top = (Vector2)transform.position + new Vector2(0, _height / 4);
            _direction = new Vector2(playerMovement.FacingDirection,0);
            // Checks if there's a obstacle/platform in front of player
            RaycastHit2D hitTopInFront = Physics2D.Raycast(
                _top,
                _direction,
                inFrontChekcingDistance,
                gameLayers.platformLayer | gameLayers.obstacleLayer
            );
            
            RaycastHit2D hitMidInFront = Physics2D.Raycast(
                transform.position,
                _direction,
                inFrontChekcingDistance,
                gameLayers.platformLayer | gameLayers.obstacleLayer
            );
            
            RaycastHit2D hitBottomInFront = Physics2D.Raycast(
                _bottom,
                _direction,
                inFrontChekcingDistance,
                gameLayers.platformLayer | gameLayers.obstacleLayer
            );

            _hitMidInFrontBool = hitMidInFront.collider != null;
            _hitTopInFrontBool = hitTopInFront.collider != null;
            _hitBottomInFrontBool = hitBottomInFront.collider != null;
            
            ObstacleInFront = _hitMidInFrontBool || _hitTopInFrontBool || _hitBottomInFrontBool;
            
            
        }


        private void CheckPlatformBelowAndAbove()
        {
            // 1) Check if there's a ceiling above
            _left = (Vector2)transform.position + new Vector2(-_width / 2f,0);
            _right = (Vector2)transform.position + new Vector2(_width / 2f,0);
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
            Gizmos.color = _hitBottomInFrontBool ? Color.green : Color.red;
            Gizmos.DrawLine(_bottom, (Vector3)_bottom + (Vector3)_direction * inFrontChekcingDistance);
            Gizmos.color = _hitMidInFrontBool ? Color.green : Color.red;
            Gizmos.DrawLine(transform.position, transform.position + (Vector3)_direction * inFrontChekcingDistance);
            Gizmos.color = _hitTopInFrontBool ? Color.green : Color.red;
            Gizmos.DrawLine(_top, (Vector3)_top + (Vector3)_direction * inFrontChekcingDistance);
        }

        public void OnTriggerEnter2D(Collider2D other)
        {
            if ((1 << other.gameObject.layer & gameLayers.foodLayer) != 0)
            {
                IFood food = other.gameObject.GetComponent<IFood>();
                food.Activate((int addValue) => PlayerHeavy = Mathf.Clamp(PlayerHeavy + addValue, 1, MaxPlayerHeavy));
                UpdateFoodBar();
            }
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            
            
            if ((1 << collision.gameObject.layer & gameLayers.deathTriggerLayer) != 0)
            {
                if (collision.transform.position.y > transform.position.y) 
                    FinishGame(ScreenTexts.PlayerFlewTooHigh);
                else if(PlayerHeavy == MaxPlayerHeavy) 
                    FinishGame(ScreenTexts.PlayerIsTooHeavy);
                else 
                    FinishGame(ScreenTexts.PlayerFall);
                
                OveshPool.Instance.HitOveshDrop();
            }

            if ((1 << collision.gameObject.layer & gameLayers.oveshLayer) != 0)
                FinishGame(ScreenTexts.OveshGotPlayer);
            
            // if ((1 << collision.gameObject.layer & gameLayers.flyLayer) != 0)
            // {
            //     collision.gameObject.SetActive(false);
            //     FinishGame(ScreenTexts.FlyGotPlayer);
            // }
            if ((1 << collision.gameObject.layer & gameLayers.trophyLayer) != 0)
            {
                collision.gameObject.SetActive(false);
                FinishGame(ScreenTexts.Victory);
            }
        }

        private void FinishGame(ScreenTexts messageToRender)
        {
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