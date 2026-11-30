using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class GenerationMeal : MonoBehaviour
{
    public GameObject[] mealPrefabs; // Array de frutas prefabricadas
    public Transform spawnPoint; // Punto fijo desde donde aparecerán las frutas
    private float spawnInterval = 1.5f; // Tiempo entre cada aparición
    private Timer timer;

    private void Start()
    {
        timer = FindObjectOfType<Timer>();
        // Inicia la corutina para generar frutas
        StartCoroutine(SpawnMeals());
    }

    private IEnumerator SpawnMeals()
    {
        while (true)
        {
            if (timer.minutos == 2)
            {
                spawnInterval = 1f;

            }
            else if (timer.minutos == 4)
            {
                spawnInterval = 0.5f;
            }
            SpawnMeal();
            yield return new WaitForSeconds(spawnInterval); // Espera antes de la siguiente aparición
        }
    }

    private void SpawnMeal()
    {
        // Verificar que hay prefabs en el array
        if (mealPrefabs.Length == 0)
        {
            Debug.LogWarning("El array de comidas está vacío.");
            return;
        }

        // Seleccionar una comida aleatoria del array
        int randomIndex = Random.Range(0, mealPrefabs.Length);
        GameObject meal = Instantiate(mealPrefabs[randomIndex]);

        // Colocar la comida en el punto de aparición
        meal.transform.position = spawnPoint.position;
    }
}
