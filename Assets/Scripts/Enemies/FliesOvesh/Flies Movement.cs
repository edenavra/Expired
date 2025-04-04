using System.Collections;
using UnityEngine;

namespace Enemies.Flies
{
    public class FliesMovement : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private float moveDistance = 2f;

        private void Start()
        {
            StartCoroutine(MoveUpAndDown());
        }

        private IEnumerator MoveUpAndDown()
        {
            Vector3 startPosition = transform.position;
            Vector3 upPosition = startPosition + transform.up * moveDistance;
            Vector3 downPosition = startPosition - transform.up * moveDistance;

            while (true)
            {
                yield return MoveToPosition(upPosition);
                yield return MoveToPosition(downPosition);
            }
        }

        private IEnumerator MoveToPosition(Vector3 targetPosition)
        {
            while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
                yield return null;
            }
        }
    }
}