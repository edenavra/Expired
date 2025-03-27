using System.Collections;
using UnityEngine;

public class OveshDropSpawner : MonoBehaviour
{
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private float spawnInterval = 2f;

    private void Start()
    {
        float initialDelay = Random.Range(0f, 2f);
        StartCoroutine(SpawnPrefab(initialDelay));
    }

    private IEnumerator SpawnPrefab(float initialDelay)
    {
        yield return new WaitForSeconds(initialDelay);
        while (true)
        {
            Instantiate(prefabToSpawn, transform.position, transform.rotation);
            yield return new WaitForSeconds(spawnInterval);
        }
    }
}