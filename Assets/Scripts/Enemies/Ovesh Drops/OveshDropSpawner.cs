using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Enemies.Ovesh_Drops
{
    public class OveshDropSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject prefabToSpawn;
        [SerializeField] private float spawnInterval = 2f;

        private void Start()
        {
            float initialDelay = Random.Range(0f, 2f);
            StartCoroutine(SpawnPrefab(initialDelay));
            OveshPool.Instance.OnOveshDropHit += StopSpawn;
        }

        private void OnDisable()
        {
            OveshPool.Instance.OnOveshDropHit -= StopSpawn;
        }
        private void StopSpawn()
        {
            StopAllCoroutines();
        }

        private IEnumerator SpawnPrefab(float initialDelay)
        {
            yield return new WaitForSeconds(initialDelay);
            while (true)
            {
                var drop= OveshPool.Instance.Get();
                drop.ReturnToPool();
                drop.transform.position = transform.position;
                yield return new WaitForSeconds(spawnInterval);
            }
        }
    }
}