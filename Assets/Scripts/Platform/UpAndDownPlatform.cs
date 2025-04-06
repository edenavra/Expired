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
        [SerializeField] private float timeUntilStart;
        private float _currentTimeUntilStart;
        [SerializeField] private float PlayerMoveInExit;


        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0;
        }




        
        public void UpdateOnPlatform(PlayerData playerData, PlayerMovement playerMovement, Func<float> changePlayerPhysics)
        {
            _currentTimeUntilStart -= Time.deltaTime;
            if (_currentTimeUntilStart >= 0) return;
            _rb.gravityScale = changePlayerPhysics.Invoke();
            if (playerData.GetCurrentState() == SickStates.VerySick)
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
            _rb.bodyType = RigidbodyType2D.Dynamic;
            _currentTimeUntilStart = timeUntilStart;
            //in future
        }

        public void OnPlatformExit(PlayerMovement playerMovement)
        {
            playerMovement.GoDown(PlayerMoveInExit);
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