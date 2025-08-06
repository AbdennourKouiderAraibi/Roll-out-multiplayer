using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class TileEndBehaviour : MonoBehaviour
{
    // Delay time of destroying a tile after reaching the end point
    public float destroyTime = 1.5f;

    private void OnTriggerEnter(Collider other)
    {
        // Check if collision with the player happens
        /* if (other.gameObject.GetComponent<PlayerBehaviour>())
        {
            // Spawn new tiles
            var gm = GameObject.FindObjectOfType<GameManager>();

            gm.SpawnNextTile();

            // Destroy this entire tile after a short delay
            Destroy(transform.parent.gameObject, destroyTime);
        } */

        if (!NetworkManager.Singleton.IsServer) return;

        if (other.gameObject.GetComponent<PlayerBehaviour>())
        {
            var gm = GameObject.FindObjectOfType<GameManager>();
            if (gm != null)
            {
                gm.SpawnNextTile();
            }

            Destroy(transform.parent.gameObject, destroyTime);
        }
    }
}
