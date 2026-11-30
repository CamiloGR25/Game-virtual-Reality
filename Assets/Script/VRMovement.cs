using UnityEngine;
using UnityEngine.XR;

public class VRMovement : MonoBehaviour
{
    public float speed = 5f; // Velocidad de movimiento
    private Rigidbody rb;

    // Variables para capturar el input de los joysticks
    private XRNode inputSource = XRNode.LeftHand; // Joystick izquierdo por defecto
    private Vector2 inputAxis;

    private void Start()
    {
        // Asegurarse de que el componente Rigidbody esté referenciado
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("El componente Rigidbody no está asignado.");
        }
    }

    private void Update()
    {
        // Capturar el input del joystick
        InputDevice device = InputDevices.GetDeviceAtXRNode(inputSource);
        if (device.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 axisValue))
        {
            inputAxis = axisValue; // Guardar el valor del joystick
        }
        else
        {
            inputAxis = Vector2.zero; // Si no hay input, mantener en reposo
        }
    }

    private void FixedUpdate()
    {
        if (inputAxis == Vector2.zero) return; // Si no hay input, no hacer nada

        // Obtener la dirección de la cámara
        Transform cameraTransform = Camera.main.transform;

        // Calcular la dirección hacia adelante y derecha basadas en la cámara
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        // Ignorar cualquier componente vertical de la dirección
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        // Combinar el input del joystick con las direcciones relativas a la cámara
        Vector3 movimiento = forward * inputAxis.y + right * inputAxis.x;

        // Aplicar movimiento al Rigidbody
        rb.MovePosition(rb.position + movimiento * speed * Time.fixedDeltaTime);
    }
}
