using UnityEngine;

[CreateAssetMenu(fileName = "GameLayers", menuName = "Scriptable Objects/GameLayers")]
public class GameLayers : ScriptableObject
{
    public LayerMask playerLayer;
    public LayerMask foodLayer;
    public LayerMask platformLayer;
    public LayerMask oveshLayer;
    public LayerMask trophyLayer;
    public LayerMask deathTriggerLayer;
    public LayerMask obstacleLayer;
    public LayerMask flyLayer;
    public int startSceneNumber;
    public int gameSceneNumber;
    public int tutorialSceneNumber;
}
