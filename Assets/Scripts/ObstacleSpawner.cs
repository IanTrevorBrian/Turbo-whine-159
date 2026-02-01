using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{   
    public GameObject obstaclePrefab; //The obstacle GameObject to spawn (must be a prefab)
    public float spawnRate = 2f; //Time (in seconds) between each spawn
    public float spawnX = 10f; //X position where obstacles appear (usually off-screen to the right)
    public float minY = -2f; //Random vertical range for spawning obstacles
    public float maxY = 2f; //Random vertical range for spawning obstacles


    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("SpawnObstacle", 1f, spawnRate); //Called SpawnObstacle once when the game starts and means obstacles spawn automatically on a timer.
    }

    // Update is called once per frame
    void SpawnObstacle()
    {
        Vector3 spawnPos = new Vector3(spawnX, Random.Range(minY, maxY), 0);  //Generate a random position. X is fixed (spawnX), Y is random between minY and maxY and Z is 0 (2D game)
        Instantiate(obstaclePrefab, spawnPos, Quaternion.identity); //Create the obstacle.Instantiate clones the prefab and Spawns it at spawnPos.
    }
}
