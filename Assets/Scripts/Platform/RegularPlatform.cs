using System;
using Food;
using UnityEngine;

namespace Platform
{
    public class RegularPlatform:  MonoBehaviour, IPlatform
    {
        [SerializeField] GameLayers gameLayers;
       
        
        private int _currentFat;
        private bool _enterdDeathZone;


        public void UpdateOnPlatform(int playerFat)
        {
            Debug.Log("entered!");
            _currentFat = playerFat;
            if (_enterdDeathZone)
            {
                gameObject.SetActive(false);
            }
        }

        public void OnPlatformEnter()
        {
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