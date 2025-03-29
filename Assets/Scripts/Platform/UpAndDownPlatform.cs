using System;
using Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Platform
{
    public class UpAndDownPlatform : MonoBehaviour, IPlatform
    {
        [SerializeField] GameLayers gameLayers;
        private Rigidbody2D _rb;
        [SerializeField] private float jumpForce;
        // [SerializeField] private float timeUntilActivated = 0.1f;
        private float _gravityScale;
        private int _currentFat;
        private bool _enterdDeathZone;
        [SerializeField] float platformGravity;

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0;
        }




        
        public void UpdateOnPlatform(PlayerData playerData, PlayerMovement playerMovement, Func<float> changePlayerPhysics)
        {
            _gravityScale = playerData.PlayerFat * platformGravity;
            changePlayerPhysics.Invoke();
            _rb.gravityScale = _gravityScale;
            if (playerData.PlayerFat == 10)
            {
                _rb.linearVelocity = Vector2.down * jumpForce;
            }
            else if (playerData.IsCeilingAbove)
            {
                _rb.linearVelocityY = 0f;
                playerMovement.StopHorizontalMovement();
            }
            else if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                _rb.linearVelocity = Vector2.up * jumpForce;
            }
        }

        public void OnPlatformEnter()
        {
            //in future
        }

        public void OnPlatformExit(PlayerMovement playerMovement)
        {
            playerMovement.StopHorizontalMovement();
            _rb.linearVelocityY = 0f;
            //in future
        }
        public void OnCollisionEnter2D(Collision2D other)
        {
            if ((1 << other.gameObject.layer & gameLayers.deathTriggerLayer) != 0)
            {
                gameObject.SetActive(false);
            }
        }
    }
}