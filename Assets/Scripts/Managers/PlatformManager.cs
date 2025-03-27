using UnityEngine;

public class PlatformManager : MonoBehaviour
{
    public static PlatformManager Instance { get; private set; }

    [SerializeField] private Rigidbody2D[] platforms;
    private float gravityScale = 1;
    private int fruitCount = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OnPickup()
    {
        gravityScale += 0.1f;
        fruitCount++;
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
