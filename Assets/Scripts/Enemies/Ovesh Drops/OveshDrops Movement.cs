using UnityEngine;

public class OveshDropsMovement : MonoBehaviour
{
    [SerializeField] private float fallSpeed = 2f;
    [SerializeField] GameLayers gameLayers;
    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.down * (fallSpeed * Time.deltaTime);
    }
    public void OnCollisionEnter2D(Collision2D other)
    {
        Destroy(gameObject);
    }
}
