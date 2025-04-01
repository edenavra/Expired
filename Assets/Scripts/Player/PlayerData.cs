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
        public IPlatform CurrentPlatform { get; private set; }
        
        [Header("UI")]
        [SerializeField] private FoodBarController foodBar;
        
        
        
        
        public void Awake()
        {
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
        }

        private void CheckPlatformBelowAndAbove()
        {
            // 1) Check if there's a ceiling above
            RaycastHit2D hit = Physics2D.Raycast
                (transform.position,
                    Vector2.up,
                    ceilingCheckDistance, 
                    gameLayers.platformLayer | gameLayers.obstacleLayer
                    );
            IsCeilingAbove = hit.collider != null;
            
            
            // 2) Check if there's a platform below
            RaycastHit2D floorHit = Physics2D.Raycast(
                transform.position,
                Vector2.down,
                platformBeneathCheckDistance,
                gameLayers.platformLayer
            );
            
            _hasFloorHit = floorHit.collider != null;
            if (!_hasFloorHit && CurrentPlatform == null) return;
            if (!_hasFloorHit)
            {
                CurrentPlatform.OnPlatformExit(playerMovement);
                CurrentPlatform = null;
                return;
            }
            IPlatform raycastPlatform = floorHit.collider.GetComponent<IPlatform>();
            
            if (raycastPlatform != CurrentPlatform)
            {
                if(CurrentPlatform != null) CurrentPlatform.OnPlatformExit(playerMovement);
                CurrentPlatform = raycastPlatform;
                CurrentPlatform.OnPlatformEnter();
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = IsCeilingAbove ? Color.green : Color.red;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * ceilingCheckDistance);
            Gizmos.color = _hasFloorHit ? Color.green : Color.red;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.down * platformBeneathCheckDistance);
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