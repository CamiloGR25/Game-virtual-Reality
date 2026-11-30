using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Timer : MonoBehaviour
{
    public TextMeshProUGUI tiempoTexto;
    private float tiempo = 0f;
    public int minutos;
    public int segundos;
    void Update()
    {
        tiempo += Time.deltaTime;

        // Calcula los minutos y segundos.
        minutos = Mathf.FloorToInt(tiempo / 60f);
        segundos = Mathf.FloorToInt(tiempo % 60f);
        // Formatea el texto en "minuto:segundos".
        tiempoTexto.text = string.Format("{0:00}:{1:00}", minutos, segundos);
    }
}
