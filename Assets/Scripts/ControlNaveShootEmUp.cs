using System.Collections;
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

    [Header("Vida y daño")]
    [SerializeField] private int vidasMaximas = 3;
    [SerializeField] private float tiempoInvulnerabilidad = 1.0f;
    [SerializeField] private HUDVidas hudVidas;

    [Header("Feedback visual de daño")]
    [SerializeField] private SpriteRenderer spriteRendererJugador;
    [SerializeField] private Color colorDano = new Color(1f, 0.35f, 0.35f, 1f);
    [SerializeField] private float duracionFlashRojo = 0.14f;

    private int vidasActuales;
    private float temporizadorInvulnerable;
    private Color colorOriginalJugador;
    private Coroutine rutinaFlashDano;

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

        if (spriteRendererJugador == null)
        {
            spriteRendererJugador = GetComponentInChildren<SpriteRenderer>();
        }

        if (spriteRendererJugador != null)
        {
            colorOriginalJugador = spriteRendererJugador.color;
        }

        vidasActuales = vidasMaximas;
        if (hudVidas == null)
        {
            hudVidas = FindFirstObjectByType<HUDVidas>();
        }

        if (hudVidas != null)
        {
            hudVidas.ActualizarVidas(vidasActuales);
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;

        if (temporizadorInvulnerable > 0f)
        {
            temporizadorInvulnerable -= dt;
        }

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

    public void RecibirDano(int cantidad)
    {
        if (cantidad <= 0 || vidasActuales <= 0 || temporizadorInvulnerable > 0f) return;

        vidasActuales = Mathf.Max(0, vidasActuales - cantidad);
        temporizadorInvulnerable = tiempoInvulnerabilidad;

        if (spriteRendererJugador != null)
        {
            if (rutinaFlashDano != null)
            {
                StopCoroutine(rutinaFlashDano);
            }
            rutinaFlashDano = StartCoroutine(FlashRojoAlRecibirDano());
        }

        if (hudVidas != null)
        {
            hudVidas.ActualizarVidas(vidasActuales);
        }

        if (vidasActuales <= 0)
        {
            Debug.Log("Jugador sin vidas");
        }
    }

    private IEnumerator FlashRojoAlRecibirDano()
    {
        spriteRendererJugador.color = colorDano;
        yield return new WaitForSeconds(duracionFlashRojo);

        if (spriteRendererJugador != null)
        {
            spriteRendererJugador.color = colorOriginalJugador;
        }
        rutinaFlashDano = null;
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