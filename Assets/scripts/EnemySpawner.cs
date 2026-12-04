using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs; // Your different enemy types
    
    [Header("Spawning Settings")]
    public float spawnDistanceAhead = 20f; // How far ahead of the player to spawn
    public float spawnInterval = 2f;       // How many seconds between spawns
    public float minY = -2f;               // Lowest they can spawn
    public float maxY = 4f;                // Highest they can spawn

    private Transform playerTransform;
    private float nextSpawnTime = 0f;

    void Start()
    {
        // Find the player automatically
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        // Check if it's time to spawn a new enemy
        if (Time.time >= nextSpawnTime)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0) return;

        // 1. Pick a random enemy from the array
        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject enemyToSpawn = enemyPrefabs[randomIndex];

        // 2. Calculate the spawn position
        float spawnX = playerTransform.position.x + spawnDistanceAhead;
        float spawnY = Random.Range(minY, maxY);
        
        Vector3 spawnPos = new Vector3(spawnX, spawnY, 0);

        // 3. Spawn the enemy
        Instantiate(enemyToSpawn, spawnPos, Quaternion.identity);
    }
}