using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ObstacleBehaviour : MonoBehaviour
{
    // The time to wait before restarting the game
    public float waitTime = 2.0f;

    [Tooltip("Explosion Effect")]
    public GameObject explosion;

    private void OnCollisionEnter(Collision collision)
    {
        // Check if collision with the player happens
        /* if (collision.gameObject.GetComponent<PlayerBehaviour>())
        {
            // Destroy the player
            Destroy(collision.gameObject);

            // Restart the game
            Invoke("ResetGame", waitTime);
        } */
        if (!NetworkManager.Singleton.IsServer) return;

        var player = collision.gameObject.GetComponent<NetworkObject>();
        if (player != null)
        {
            player.Despawn(true); // true = destroy GameObject as well
            StartCoroutine(ResetGameCoroutine());
        }
    }

    private IEnumerator ResetGameCoroutine()
    {
        yield return new WaitForSeconds(waitTime);
        NetworkManager.Singleton.SceneManager.LoadScene("YourSceneName", LoadSceneMode.Single);
    }

    /// <summary>
    /// Will restart the currently loaded level
    /// </summary>
    private void ResetGame()
    {
        // Get the current level's name
        string sceneName = SceneManager.GetActiveScene().name;

        // Restarts the current level
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// If the object is tapped, we spawn an explosion and
    /// destroy this object
    /// </summary>
    private void PlayerTouch()
    {
        if (explosion != null) 
        {
            var particles = Instantiate(explosion, transform.position, Quaternion.identity);
            Destroy(particles, 1.0f);
            Destroy(this.gameObject);
        }
    }
}
