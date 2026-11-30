using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyFruits : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name.Contains("(Clone)"))
        {
            Destroy(collision.gameObject); // Destruir el objeto
        }
    }
}
