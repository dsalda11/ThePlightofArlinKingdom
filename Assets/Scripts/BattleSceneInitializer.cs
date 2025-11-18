using UnityEngine;

public class BattleSceneInitializer : MonoBehaviour
{
    [Header("Spawn Points")]
    public Transform playerSpawn;
    public Transform companionSpawn;

    [Header("Prefabs")]
    public GameObject playerPrefab;
    public GameObject archerPrefab;
    public GameObject knightPrefab;
    public GameObject mysticPrefab;

    void Start()
    {
        // Spawn Player
        Instantiate(playerPrefab, playerSpawn.position, Quaternion.identity);

        // Spawn Companion Based On Selected Class
        string c = GameState.selectedCharacter;

        if (c == "Archer")
            Instantiate(archerPrefab, companionSpawn.position, Quaternion.identity);

        if (c == "Knight")
            Instantiate(knightPrefab, companionSpawn.position, Quaternion.identity);

        if (c == "Mystic")
            Instantiate(mysticPrefab, companionSpawn.position, Quaternion.identity);
    }
}
