using UnityEngine;
using Unity.Netcode;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : NetworkBehaviour
{
    public float speed = 5f;

    private Rigidbody rb;

    public override void OnNetworkSpawn()
    {
        rb = GetComponent<Rigidbody>();

        if (!IsOwner)
        {
            // Disable physics if not the owner
            rb.isKinematic = true;
            return;
        }

        // Allow input + physics for owner
        rb.isKinematic = false;
    }

    void Update()
    {
        if (!IsOwner || rb == null) return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 input = new Vector3(h, 0, v);
        rb.velocity = input * speed;
    }
}

