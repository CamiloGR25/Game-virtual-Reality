using UnityEngine;
using UnityEngine.XR;

public class DoorInractable : MonoBehaviour
{
    public Transform door; // La puerta a abrir
    public float openAngle = 90f; // Ángulo de apertura
    public float openSpeed = 2f; // Velocidad de apertura
    private bool isOpen = false; // Estado de la puerta
    private bool isPlayerNearby = false; // Verificar si el jugador está cerca

    private XRNode inputSource = XRNode.RightHand; // Gatillo derecho
    private bool triggerPressed = false;

    private void Update()
    {
        // Detectar el input del gatillo derecho
        InputDevice device = InputDevices.GetDeviceAtXRNode(inputSource);
        if (device.TryGetFeatureValue(CommonUsages.triggerButton, out bool isPressed))
        {
            triggerPressed = isPressed;
        }

        // Si el jugador está cerca y presiona el gatillo, abre/cierra la puerta
        if (isPlayerNearby && triggerPressed && !isOpen)
        {
            OpenDoor();
        }
        else if (isPlayerNearby && triggerPressed && isOpen)
        {
            CloseDoor();
        }
    }

    private void OpenDoor()
    {
        isOpen = true;
        StopAllCoroutines(); // Detener cualquier otra animación
        StartCoroutine(OpenDoorAnimation()); // Iniciar la animación de apertura
    }

    private void CloseDoor()
    {
        isOpen = false;
        StopAllCoroutines(); // Detener cualquier otra animación
        StartCoroutine(CloseDoorAnimation()); // Iniciar la animación de cierre
    }

    private System.Collections.IEnumerator OpenDoorAnimation()
    {
        Quaternion startRotation = door.rotation;
        Quaternion endRotation = Quaternion.Euler(door.eulerAngles + new Vector3(0, openAngle, 0));
        
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * openSpeed;
            door.rotation = Quaternion.Slerp(startRotation, endRotation, t);
            yield return null;
        }
    }

    private System.Collections.IEnumerator CloseDoorAnimation()
    {
        Quaternion startRotation = door.rotation;
        Quaternion endRotation = Quaternion.Euler(door.eulerAngles - new Vector3(0, openAngle, 0));
        
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * openSpeed;
            door.rotation = Quaternion.Slerp(startRotation, endRotation, t);
            yield return null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true; // Detectar cuando el jugador está cerca de la puerta
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false; // Detectar cuando el jugador se aleja
        }
    }
}
