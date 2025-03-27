using UnityEngine;

public class PlatformManager : MonoBehaviour
{
    [SerializeField] private Rigidbody2D[] platforms;
    private float gravityScale = 1;
    private int fruitCount = 0;
    public void OnPickup()
    {
        gravityScale += 0.5f;
        fruitCount++;
        foreach (Rigidbody2D platform in platforms)
        {
            if (platform.gravityScale != 0)
                platform.gravityScale = gravityScale;
        }
    }
}
