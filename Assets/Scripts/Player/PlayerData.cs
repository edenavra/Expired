using System;
using DefaultNamespace.UI;
using Food;
using Platform;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Player
{
    public class PlayerData : MonoBehaviour
    {
        [SerializeField] PlayerMovement playerMovement;
        [SerializeField] GameLayers gameLayers;
        [SerializeField] private int playerInitialFat;
        public IPlatform CurrentPlatform { get; private set; }
        public int PlayerFat { get; private set; }
        
        public void Awake()
        {
            PlayerFat = playerInitialFat;
        }

        public void OnTriggerEnter2D(Collider2D other)
        {
            if ((1 << other.gameObject.layer & gameLayers.foodLayer) != 0)
            {
                IFood food = other.gameObject.GetComponent<IFood>();
                int addValue = food.Activate();
                PlayerFat = Mathf.Clamp(PlayerFat + addValue, 1, 10);
                Debug.Log(PlayerFat);
            }
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            if ((1 << collision.gameObject.layer & gameLayers.platformLayer) != 0)
            {
                if (CurrentPlatform != null) return;
                CurrentPlatform = collision.gameObject.GetComponent<IPlatform>();
                CurrentPlatform.OnPlatformEnter();
            }

            if ((1 << collision.gameObject.layer & gameLayers.deathTriggerLayer) != 0)
            {
                GameManager.Instance.ScreenText =
                    PlayerFat == 10 ? ScreenTexts.PlayerIsTooFat : ScreenTexts.PlayerFall;
                SceneManager.LoadScene(gameLayers.loadingSceneNumber);
            }

            if ((1 << collision.gameObject.layer & gameLayers.oveshLayer) != 0)
            {
                GameManager.Instance.ScreenText = ScreenTexts.OveshGotPlayer;
                SceneManager.LoadScene(gameLayers.loadingSceneNumber);
            }

            if ((1 << collision.gameObject.layer & gameLayers.flyLayer) != 0)
            {
                collision.gameObject.SetActive(false);
                GameManager.Instance.ScreenText = ScreenTexts.FlyGotPlayer;
                SceneManager.LoadScene(gameLayers.loadingSceneNumber);
            }
            if ((1 << collision.gameObject.layer & gameLayers.trophyLayer) != 0)
            {
                collision.gameObject.SetActive(false);
                GameManager.Instance.ScreenText = ScreenTexts.Victory;
                SceneManager.LoadScene(gameLayers.loadingSceneNumber);
            }
        }

        public void OnCollisionExit2D(Collision2D collision)
        {
            if ((1 << collision.gameObject.layer & gameLayers.platformLayer) != 0)
            {
                IPlatform platform = collision.gameObject.GetComponent<IPlatform>();
                if (CurrentPlatform == platform)
                {
                    playerMovement.StopHorizontalMovement();
                    CurrentPlatform.OnPlatformExit();
                    CurrentPlatform = null;
                }
            }
        }
    }
}