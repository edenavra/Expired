using System;
using Food;
using Player;
using UnityEngine;

namespace Platform
{
    public class RegularPlatform:  MonoBehaviour, IPlatform
    {
        [SerializeField] private GameLayers gameLayers;
        
        
        private int _currentFat;
        private bool _enterdDeathZone;


        public void UpdateOnPlatform(PlayerData playerData, PlayerMovement playerMovement, Func<float> changePlayerPhysics)
        {
            Debug.Log("entered!");
            changePlayerPhysics.Invoke();            
            _currentFat = playerData.PlayerFat; 
            // linear velocity of y is 0
        }

        public void OnPlatformEnter()
        {
            // in future
        }
        

        public void OnPlatformExit(PlayerMovement playerMovement)
        {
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