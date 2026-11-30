using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BandaMovimiento : MonoBehaviour
{
    public float conveyorSpeed = 2f; // Velocidad de la banda transportadora

    private void OnCollisionStay(Collision collision)
    {

        Rigidbody rb = collision.rigidbody;
        if (rb != null)
        {
            Vector3 direction = -transform.forward;
            rb.velocity = direction * conveyorSpeed;
        }
    }
}
