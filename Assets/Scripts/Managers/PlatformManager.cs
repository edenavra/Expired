using DefaultNamespace;
using UnityEngine;

public class PlatformManager : MonoSingleton<PlatformManager>
{
    public static PlatformManager Instance { get; private set; }

    [SerializeField] private Rigidbody2D[] platforms;
    private float gravityScale = 1;
    private int BadFoodCount { get; set; }

    private void Awake()
    {
        BadFoodCount = 0;
    }

    public void OnPickup()
    {
        gravityScale += 0.1f;
        BadFoodCount++;
        foreach (Rigidbody2D platform in platforms)
        {
            if (platform.gravityScale != 0)
                platform.gravityScale = gravityScale;
        }
    }

    public float GetGravityScale()
    {
        return gravityScale;
    }
}
