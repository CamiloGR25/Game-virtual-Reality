using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GolpeFruta : MonoBehaviour
{
    private AudioSource golpeFruta;
    public enum objectType { otherObject, floor }
    public objectType objeto;
    void Start()
    {
        golpeFruta = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        golpeFruta.Play();

        if (objeto == objectType.floor)
        {
            StartCoroutine(Eliminarfruta(collision));
        }
    }

    private IEnumerator Eliminarfruta(Collision collision)
    {
        yield return new WaitForSeconds(3);
        Destroy(collision.gameObject);
    }
}
