
using UnityEngine;

namespace Enemies.Ovesh
{
    public class PlatfOveshPart : MonoBehaviour
    {
        private static readonly int Grow1 = Animator.StringToHash("Grow");
        private Animator _animator;
        private bool _hasActivated = false;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        public void Grow()
        {
            if (_hasActivated) return;

            _hasActivated = true;
            _animator.SetTrigger(Grow1);  
        }
    }
}