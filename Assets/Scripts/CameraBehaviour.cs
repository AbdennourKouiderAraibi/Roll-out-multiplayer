using Unity.Netcode;
using UnityEngine;

public class CameraBehaviour : MonoBehaviour
{
    public Vector3 offset = new Vector3(0, 3, -6);
    private Transform target;

    void Start()
    {
        // Delay to let the player finish spawning
        StartCoroutine(FindLocalPlayer());
    }

    System.Collections.IEnumerator FindLocalPlayer()
    {
        yield return new WaitForSeconds(0.5f); // wait for players to spawn

        foreach (var player in GameObject.FindGameObjectsWithTag("Player"))
        {
            var netObject = player.GetComponent<NetworkObject>();
            if (netObject != null && netObject.IsOwner)
            {
                target = player.transform;
                break;
            }
        }
    }

    void LateUpdate()
    {
        if (target != null)
        {
            transform.position = target.position + offset;
            transform.LookAt(target);
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

}
