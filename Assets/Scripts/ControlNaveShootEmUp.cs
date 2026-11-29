using UnityEngine;
using UnityEngine.InputSystem;

public class ControlNaveShootEmUp : MonoBehaviour
{
    [Header("Movimiento del jugador")]
    [SerializeField] private float velocidadControl = 7f;

    [Header("Sincronía con cámara")]
    [SerializeField] private MovimientoCamaraInfinito camaraScroll;
    [SerializeField] private Camera camaraPrincipal;

    [Header("Márgenes dentro de pantalla")]
    [SerializeField] private float margenIzquierda = 1.2f;
    [SerializeField] private float margenDerecha = 1.2f;
    [SerializeField] private float margenArriba = 0.8f;
    [SerializeField] private float margenAbajo = 0.8f;

    void Start()
    {
        if (camaraPrincipal == null)
        {
            camaraPrincipal = Camera.main;
        }

        if (camaraScroll == null && camaraPrincipal != null)
        {
            camaraScroll = camaraPrincipal.GetComponent<MovimientoCamaraInfinito>();
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;
        float velocidadCamara = camaraScroll != null ? camaraScroll.VelocidadScroll : 0f;

        Vector2 direccionInput = LeerDireccionTeclado();

        Vector3 desplazamiento = new Vector3(
            velocidadCamara + direccionInput.x * velocidadControl,
            direccionInput.y * velocidadControl,
            0f
        ) * dt;

        Vector3 nuevaPos = transform.position + desplazamiento;

        if (camaraPrincipal != null)
        {
            float zDistancia = Mathf.Abs(camaraPrincipal.transform.position.z - transform.position.z);
            Vector3 esquinaInfIzq = camaraPrincipal.ViewportToWorldPoint(new Vector3(0f, 0f, zDistancia));
            Vector3 esquinaSupDer = camaraPrincipal.ViewportToWorldPoint(new Vector3(1f, 1f, zDistancia));

            nuevaPos.x = Mathf.Clamp(nuevaPos.x, esquinaInfIzq.x + margenIzquierda, esquinaSupDer.x - margenDerecha);
            nuevaPos.y = Mathf.Clamp(nuevaPos.y, esquinaInfIzq.y + margenAbajo, esquinaSupDer.y - margenArriba);
        }

        transform.position = nuevaPos;
    }

    private Vector2 LeerDireccionTeclado()
    {
        float x = 0f;
        float y = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) y -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) y += 1f;
        }
        else
        {
            x = Input.GetAxisRaw("Horizontal");
            y = Input.GetAxisRaw("Vertical");
        }

        return new Vector2(x, y).normalized;
    }
}