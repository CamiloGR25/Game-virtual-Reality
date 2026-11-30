using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerAnimals : MonoBehaviour
{
    public GameObject[] animals;
    private float spawnInterval = 120f;
    private int maxAnimals = 3;
    private List<GameObject> spawnedAnimals = new List<GameObject>(); // Lista para controlar los animales generados
    private int cont = 0;
    void Start()
    {

        StartCoroutine(SpawnAnimals());
    }

    private IEnumerator SpawnAnimals()
    {
        while (cont < maxAnimals)
        {
            if (spawnedAnimals.Count < maxAnimals)
            {
                SelectAnimals();
                //Debug.Log(spawnInterval);
                yield return new WaitForSeconds(spawnInterval);
            }


        }
    }

    public void SelectAnimals()
    {


        GameObject originalAnimal = animals[cont];
        Vector3 spawnPosition = originalAnimal.transform.position;
        Quaternion spawnRotation = originalAnimal.transform.rotation;

        // Instancia un nuevo animal en la posición del original
        GameObject animalClone = Instantiate(originalAnimal, spawnPosition, spawnRotation);
        animalClone.SetActive(true);

        // Añade el nuevo animal a la lista de generados
        spawnedAnimals.Add(animalClone);
        cont++;

    }

}
