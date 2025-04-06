using UnityEngine;

namespace Enemies.Ovesh
{
    public class PlatfOveshPart : MonoBehaviour
    {
        private static readonly int Grow1 = Animator.StringToHash("Grow");
        private Animator _animator;
        private bool _hasActivated = false;
        
        [SerializeField] private bool flipX = false; 

        private void Awake()
        {
            _animator = GetComponent<Animator>();

            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = flipX;
            }
        }

        public void Grow()
        {
            if (_hasActivated) return;

            _hasActivated = true;
            _animator.SetTrigger(Grow1);  
        }

        private void OnValidate()
        {
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = flipX;
            }
        }
    }
}