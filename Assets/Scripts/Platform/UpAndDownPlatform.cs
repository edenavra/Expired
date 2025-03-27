using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Platform
{
    public class UpAndDownPlatform : MonoBehaviour, IPlatform
    {
        [SerializeField] GameLayers gameLayers;
        private Rigidbody2D _rb;
        [SerializeField] private float jumpForce;
        private float _gravityScale;
        private int _currentFat;
        private bool _enterdDeathZone;

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0;
        }




        
        public void UpdateOnPlatform(int playerFat)
        {
            if (_enterdDeathZone)
            {
                gameObject.SetActive(false);
            }
            _gravityScale = playerFat * 0.2f;
            _rb.gravityScale = _gravityScale;
            if (playerFat == 10)
            {
                _rb.linearVelocity = Vector2.down * jumpForce;
                return;
            }
            
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                _rb.linearVelocity = Vector2.up * jumpForce;
            }
        }

        public void OnPlatformEnter()
        {
            _rb.bodyType = RigidbodyType2D.Dynamic;
            //in future
        }

        public void OnPlatformExit()
        {
            //in future
        }
        public void OnCollisionEnter2D(Collision2D other)
        {
            if ((1 << other.gameObject.layer & gameLayers.deathTriggerLayer) != 0)
            {
                _enterdDeathZone = true;
            }
        }
    }
}