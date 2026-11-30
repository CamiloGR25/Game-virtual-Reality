using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement; //escenas

public class AnimalFeeding : MonoBehaviour
{
    public enum FoodType { Fruit, Meat }
    public FoodType preferredFood; // Tipo de comida preferida por el animal
    public GameObject[] fruitPrefabs;
    public GameObject[] meatPrefabs;
    public Canvas dialogueCanvas; // Canvas en espacio mundial
    public Image foodImage; // Imagen UI para mostrar la comida
    public Sprite appleSprite;
    public Sprite pineappleSprite;
    public Sprite pearSprite;
    public Sprite orangeSprite;
    public Sprite bananaSprite;
    public Sprite meatSprite;
    public Sprite meat2Sprite;
    public Sprite fishSprite;
    private string expectedFoodName; // Nombre del alimento esperado
    private AudioSource eatingSound;
    public AudioSource escupirFood;
    public Slider barraTiempo;
    private string escenaGameOver="GameOver"; 
    private Timer timer;

    private void Start()
    {
        timer = FindObjectOfType<Timer>();
        // Asegurarse de que el Canvas este desactivado al inicio
        if (dialogueCanvas != null)
        {
            dialogueCanvas.gameObject.SetActive(false);
        }
        eatingSound = GetComponent<AudioSource>();
        SelectFood();
        StartCoroutine(TimeDecrease());
    }

    private void SelectFood()
    {
        GameObject food;

        if (preferredFood == FoodType.Fruit)
        {
            // Seleccionar una fruta aleatoria
            int randomIndex = Random.Range(0, fruitPrefabs.Length);
            food = Instantiate(fruitPrefabs[randomIndex]);
        }
        else
        {
            // Seleccionar una carne aleatoria
            int randomIndex = Random.Range(0, meatPrefabs.Length);
            food = Instantiate(meatPrefabs[randomIndex]);
        }

        // Limpiar "(Clone)" del nombre de la comida
        expectedFoodName = food.name.Replace("(Clone)", "").Trim();

        ShowFoodDialogue(food);
    }

    private void ShowFoodDialogue(GameObject food)
    {
        string foodName = food.gameObject.name.Replace("(Clone)", "").Trim();

        if (preferredFood == FoodType.Fruit)
        {
            if (foodName.Contains("Apple"))
            {
                ShowDialogue(appleSprite);
            }
            else if (foodName.Contains("Pineapple"))
            {
                ShowDialogue(pineappleSprite);
            }
            else if (foodName.Contains("Pear"))
            {
                ShowDialogue(pearSprite);
            }
            else if (foodName.Contains("Orange"))
            {
                ShowDialogue(orangeSprite);
            }
            else if (foodName.Contains("Banana"))
            {
                ShowDialogue(bananaSprite);
            }
        }
        else if (preferredFood == FoodType.Meat)
        {
            if (foodName.Contains("leg"))
            {
                ShowDialogue(meatSprite);
            }
            else if (foodName.Contains("Chop"))
            {
                ShowDialogue(meat2Sprite);
            }
            else if (foodName.Contains("pescado"))
            {
                ShowDialogue(fishSprite);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {


        // Limpiar "(Clone)" del nombre del objeto que colisiona
        string collidedObjectName = collision.gameObject.name.Replace("(Clone)", "").Trim();

        if (collidedObjectName == expectedFoodName)
        {
            SelectFood();
            Destroy(collision.gameObject);
            eatingSound.Play();
            barraTiempo.value += 10;
        }
        else
        {
            Debug.Log("El animal no come este tipo de alimento. Restar puntos.");
            Destroy(collision.gameObject);
            escupirFood.Play();
            barraTiempo.value -= 15;
        }
    }

    private void ShowDialogue(Sprite foodSprite)
    {
        if (dialogueCanvas != null && foodImage != null && foodSprite != null)
        {
            foodImage.sprite = foodSprite; // Cambiar la imagen en el UI
            dialogueCanvas.gameObject.SetActive(true); // Mostrar el Canvas
        }
    }
    private IEnumerator TimeDecrease()
    {
        while (barraTiempo.value > barraTiempo.minValue)
        {
            if (preferredFood == FoodType.Meat)
            {
                barraTiempo.value -= 2f;
                yield return new WaitForSeconds(1f);
            }
            else
            {
                barraTiempo.value -= 1;
                yield return new WaitForSeconds(1f);
            }
            //Debug.Log(barraTiempo.value);
        }
        GameOver();
    }
    private void GameOver()
    {
        Time.timeScale = 0f;
        GameData.minutos = timer.minutos;
        GameData.segundos = timer.segundos;
        SceneManager.LoadScene(escenaGameOver);
    }
}
