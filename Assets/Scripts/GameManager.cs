using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class GameManager : NetworkBehaviour
{
    public Transform tile;
    public List<Transform> obstacles = new List<Transform>();
    public Vector3 startPoint = new Vector3(0, 0, -5);
    public int initSpawnNum = 10;
    public int initNoObstacles = 4;

    private Vector3 nextTileLocation;
    private Quaternion nextTileRotation;

    public override void OnNetworkSpawn()
    {
        // Only the server spawns tiles
        if (!IsServer) return;

        nextTileLocation = startPoint;
        nextTileRotation = Quaternion.identity;

        for (int i = 0; i < initSpawnNum; i++)
        {
            SpawnNextTile(i >= initNoObstacles);
        }
    }

    public void SpawnNextTile(bool spawnObstacles = true)
    {
        var newTile = Instantiate(tile, nextTileLocation, nextTileRotation);

        // Spawn the tile on the network
        var tileNetObj = newTile.GetComponent<NetworkObject>();
        if (tileNetObj != null)
        {
            tileNetObj.Spawn();
        }

        var nextTile = newTile.Find("Next Spawn Point");
        nextTileLocation = nextTile.position;
        nextTileRotation = nextTile.rotation;

        if (spawnObstacles)
        {
            SpawnObstacle(newTile);
        }
    }

    private void SpawnObstacle(Transform newTile)
    {
        var obstacleSpawnPoints = new List<GameObject>();

        foreach (Transform child in newTile)
        {
            if (child.CompareTag("ObstacleSpawn"))
            {
                obstacleSpawnPoints.Add(child.gameObject);
            }
        }

        if (obstacleSpawnPoints.Count > 0)
        {
            var obstacle = obstacles[Random.Range(0, obstacles.Count)];
            var spawnPoint = obstacleSpawnPoints[Random.Range(0, obstacleSpawnPoints.Count)];
            var spawnPos = spawnPoint.transform.position;

            var newObstacle = Instantiate(obstacle, spawnPos, Quaternion.identity);

            // Spawn the obstacle on the network
            var obstacleNetObj = newObstacle.GetComponent<NetworkObject>();
            if (obstacleNetObj != null)
            {
                obstacleNetObj.Spawn();
            }

            //newObstacle.SetParent(spawnPoint.transform);
        }
    }
}
