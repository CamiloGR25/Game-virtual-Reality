using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResultadoTiempo : MonoBehaviour
{
    public TextMeshProUGUI tiempoFinalTexto;

    void Start()
    {
        // Recupera los datos de GameData y muestra el tiempo.
        tiempoFinalTexto.text = string.Format("{0:00}:{1:00}", GameData.minutos, GameData.segundos);
    }
}
