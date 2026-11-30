using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class play : MonoBehaviour
{
    private string sceneName = "Juego";
    private void Start()
    {
        StartCoroutine(ChangeSceneAfterDelay());
    }

    private IEnumerator ChangeSceneAfterDelay()
    {
        // Espera el tiempo especificado
        yield return new WaitForSeconds(75f);

        // Cambia a la escena especificada
        SceneManager.LoadScene(sceneName);
    }
}
