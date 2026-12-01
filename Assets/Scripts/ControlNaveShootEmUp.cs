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

    [Header("Explosión y Game Over")]
    [SerializeField] private GameObject prefabExplosion;
    [SerializeField] private Transform puntoExplosion;
    [SerializeField] private GameObject panelGameOverRespaldo;

    private int vidasActuales;
    private float temporizadorInvulnerable;
    private Color colorOriginalJugador;
    private Coroutine rutinaFlashDano;
    private bool estaMuerta;
    private bool controlBloqueado;
    private bool saliendoPorDerecha;
    private float velocidadSalidaDerecha = 11f;

    public int VidasActuales => vidasActuales;
    public int VidasMaximas => vidasMaximas;
    public bool EstaMuerta => estaMuerta;
    public bool PuedeDisparar => !estaMuerta && !controlBloqueado;
    public bool ControlBloqueado
    {
        get => controlBloqueado;
        set => controlBloqueado = value;
    }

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

        if (panelGameOverRespaldo != null)
        {
            panelGameOverRespaldo.SetActive(false);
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
        if (estaMuerta) return;

        if (saliendoPorDerecha)
        {
            transform.position += Vector3.right * velocidadSalidaDerecha * Time.deltaTime;
            return;
        }

        if (controlBloqueado) return;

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

    public void IniciarSalidaAutomaticaDerecha(float velocidad = 11f)
    {
        if (estaMuerta) return;
        controlBloqueado = true;
        saliendoPorDerecha = true;
        velocidadSalidaDerecha = velocidad;
    }

    public bool HaSalidoPorDerecha(float margenExtra = 1.5f)
    {
        if (camaraPrincipal == null) return true;
        float zDistancia = Mathf.Abs(camaraPrincipal.transform.position.z - transform.position.z);
        Vector3 esquinaSupDer = camaraPrincipal.ViewportToWorldPoint(new Vector3(1f, 1f, zDistancia));
        return transform.position.x > esquinaSupDer.x + margenExtra;
    }

    public bool CurarVida(int cantidad = 1)
    {
        if (estaMuerta || cantidad <= 0) return false;
        if (vidasActuales >= vidasMaximas) return false;

        vidasActuales = Mathf.Min(vidasMaximas, vidasActuales + cantidad);

        if (hudVidas != null)
        {
            hudVidas.ActualizarVidas(vidasActuales);
        }

        return true;
    }

    public void RecibirDano(int cantidad)
    {
        if (estaMuerta || cantidad <= 0 || vidasActuales <= 0 || temporizadorInvulnerable > 0f) return;

        vidasActuales = Mathf.Max(0, vidasActuales - cantidad);
        temporizadorInvulnerable = tiempoInvulnerabilidad;

        if (hudVidas != null)
        {
            hudVidas.ActualizarVidas(vidasActuales);
        }

        if (vidasActuales <= 0)
        {
            ExplotarYGameOver();
            return;
        }

        if (spriteRendererJugador != null)
        {
            if (rutinaFlashDano != null)
            {
                StopCoroutine(rutinaFlashDano);
            }
            rutinaFlashDano = StartCoroutine(FlashRojoAlRecibirDano());
        }
    }

    private void ExplotarYGameOver()
    {
        estaMuerta = true;
        controlBloqueado = true;

        DesactivarComponentesDeDisparo();

        if (rutinaFlashDano != null)
        {
            StopCoroutine(rutinaFlashDano);
            rutinaFlashDano = null;
        }

        Vector3 posExplosion = puntoExplosion != null ? puntoExplosion.position : transform.position;
        if (prefabExplosion != null)
        {
            Instantiate(prefabExplosion, posExplosion, Quaternion.identity);
        }

        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            r.enabled = false;
        }

        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        foreach (Collider2D c in colliders)
        {
            c.enabled = false;
        }

        if (GestorSecuenciaGameOver.Instancia != null)
        {
            GestorSecuenciaGameOver.Instancia.IniciarSecuenciaGameOver();
        }
        else if (panelGameOverRespaldo != null)
        {
            panelGameOverRespaldo.SetActive(true);
        }
    }

    private void DesactivarComponentesDeDisparo()
    {
        MonoBehaviour[] scripts = GetComponentsInChildren<MonoBehaviour>(true);
        for (int i = 0; i < scripts.Length; i++)
        {
            MonoBehaviour s = scripts[i];
            if (s == null || s == this) continue;

            string nombreTipo = s.GetType().Name.ToLowerInvariant();
            if (nombreTipo.Contains("disparo") || nombreTipo.Contains("arma") || nombreTipo.Contains("tiro") || nombreTipo.Contains("shoot"))
            {
                s.enabled = false;
            }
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