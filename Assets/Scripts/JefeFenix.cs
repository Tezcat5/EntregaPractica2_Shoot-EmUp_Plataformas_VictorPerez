using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class JefeFenix : MonoBehaviour
{
    public enum TipoAtaqueFenix
    {
        TornadoPerseguidor,
        EmbestidaRecta
    }

    [Header("Vida y estado enfadado")]
    [SerializeField] private int vidaMaxima = 300;
    [SerializeField] private float porcentajeEnfado = 0.5f;

    [Header("Movimiento vertical a la derecha (compensando cámara)")]
    [SerializeField] private Camera camaraPrincipal;
    [SerializeField] private float amplitudVertical = 2.2f;
    [SerializeField] private float frecuenciaVerticalNormal = 1.6f;
    [SerializeField] private float frecuenciaVerticalEnfadado = 3.0f;

    [Header("Ritmo de ataques")]
    [SerializeField] private float intervaloEntreAtaquesNormal = 2.8f;
    [SerializeField] private float intervaloEntreAtaquesEnfadado = 1.45f;
    [SerializeField] private bool alternarAtaques = true;

    [Header("Ataque 1: Tornado perseguidor")]
    [SerializeField] private GameObject prefabTornado;
    [SerializeField] private Transform puntoDisparo;

    [Header("Ataque 2: Aviso estruendoso + Embestida horizontal recta")]
    [SerializeField] private float duracionSacudidaAviso = 0.65f;
    [SerializeField] private float intensidadSacudidaX = 0.22f;
    [SerializeField] private float intensidadSacudidaY = 0.28f;
    [SerializeField] private float frecuenciaSacudida = 42f;
    [SerializeField] private float velocidadEmbestidaNormal = 15.0f;
    [SerializeField] private float velocidadEmbestidaEnfadado = 22.0f;
    [SerializeField] private float distanciaEmbestidaIzquierda = 15.0f;
    [SerializeField] private float velocidadRegresoRecto = 13.0f;

    [Header("Daño al tocar al jugador")]
    [SerializeField] private int danoContacto = 1;

    [Header("Animaciones y feedback visual")]
    [SerializeField] private Animator animator;
    [SerializeField] private string parametroBoolEnfadado = "Enfadado";
    [SerializeField] private string triggerGrito = "Gritar";
    [SerializeField] private float multiplicadorAnimNormal = 1.0f;
    [SerializeField] private float multiplicadorAnimEnfadado = 1.45f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color colorFlashDano = new Color(1f, 0.4f, 0.4f, 1f);
    [SerializeField] private float duracionFlashDano = 0.1f;

    [Header("Derrota del Fénix y transición de escena")]
    [SerializeField] private GameObject prefabExplosionDerrota;
    [SerializeField] private float retrasoTrasDerrota = 1.5f;
    [SerializeField] private ControlNaveShootEmUp naveJugador;
    [SerializeField] private MovimientoCamaraInfinito camaraScroll;
    [SerializeField] private float velocidadSalidaJugadorDerecha = 11f;
    [SerializeField] private float margenExtraSalidaDerecha = 1.5f;
    [SerializeField] private float esperaTrasSalirDerecha = 2.0f;
    [SerializeField] private string nombreSiguienteEscena = "";

    public int VidaActual { get; private set; }
    public bool EstaEnfadado { get; private set; }
    public bool PeleaActiva { get; private set; }
    public bool EstaMuerto { get; private set; }

    private Vector3 posicionBaseCombate;
    private float ultimaCamaraX;
    private bool tieneCamaraX;
    private float temporizadorAtaque;
    private float faseVertical;
    private bool ejecutandoAtaque;
    private TipoAtaqueFenix siguienteAtaque = TipoAtaqueFenix.TornadoPerseguidor;
    private Color colorOriginal;
    private Coroutine rutinaFlash;
    private Coroutine rutinaAtaque;

    void Awake()
    {
        VidaActual = vidaMaxima;

        if (camaraPrincipal == null)
            camaraPrincipal = Camera.main;

        if (camaraScroll == null && camaraPrincipal != null)
            camaraScroll = camaraPrincipal.GetComponent<MovimientoCamaraInfinito>();

        if (camaraScroll == null)
            camaraScroll = FindFirstObjectByType<MovimientoCamaraInfinito>();

        if (naveJugador == null)
            naveJugador = FindFirstObjectByType<ControlNaveShootEmUp>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
            colorOriginal = spriteRenderer.color;
    }

    public void IniciarCombate()
    {
        if (EstaMuerto) return;

        if (camaraPrincipal == null)
            camaraPrincipal = Camera.main;

        posicionBaseCombate = transform.position;
        if (camaraPrincipal != null)
        {
            ultimaCamaraX = camaraPrincipal.transform.position.x;
            tieneCamaraX = true;
        }

        faseVertical = 0f;
        temporizadorAtaque = Mathf.Max(0.4f, intervaloEntreAtaquesNormal * 0.45f);
        PeleaActiva = true;

        if (animator != null)
        {
            animator.speed = multiplicadorAnimNormal;
            if (!string.IsNullOrEmpty(parametroBoolEnfadado))
                animator.SetBool(parametroBoolEnfadado, EstaEnfadado);
        }
    }

    void Update()
    {
        if (EstaMuerto || !PeleaActiva) return;

        // Compensar el avance de la cámara para que el Fénix no sea arrastrado a la izquierda
        float deltaCamX = 0f;
        if (camaraPrincipal != null)
        {
            float actualCamX = camaraPrincipal.transform.position.x;
            if (!tieneCamaraX)
            {
                ultimaCamaraX = actualCamX;
                tieneCamaraX = true;
            }
            deltaCamX = actualCamX - ultimaCamaraX;
            ultimaCamaraX = actualCamX;
        }

        if (Mathf.Abs(deltaCamX) > 0f)
        {
            posicionBaseCombate.x += deltaCamX;
            transform.position = new Vector3(transform.position.x + deltaCamX, transform.position.y, transform.position.z);
        }

        if (!ejecutandoAtaque)
        {
            MoverArribaAbajoEnPosicionFija();

            float intervalo = EstaEnfadado ? intervaloEntreAtaquesEnfadado : intervaloEntreAtaquesNormal;
            temporizadorAtaque += Time.deltaTime;

            if (temporizadorAtaque >= intervalo)
            {
                temporizadorAtaque = 0f;
                TipoAtaqueFenix ataqueElegido = ElegirSiguienteAtaque();
                rutinaAtaque = StartCoroutine(EjecutarAtaque(ataqueElegido));
            }
        }
    }

    private TipoAtaqueFenix ElegirSiguienteAtaque()
    {
        if (prefabTornado == null)
            return TipoAtaqueFenix.EmbestidaRecta;

        if (!alternarAtaques)
            return Random.value < 0.5f ? TipoAtaqueFenix.TornadoPerseguidor : TipoAtaqueFenix.EmbestidaRecta;

        TipoAtaqueFenix actual = siguienteAtaque;
        siguienteAtaque = (siguienteAtaque == TipoAtaqueFenix.TornadoPerseguidor)
            ? TipoAtaqueFenix.EmbestidaRecta
            : TipoAtaqueFenix.TornadoPerseguidor;
        return actual;
    }

    private void MoverArribaAbajoEnPosicionFija()
    {
        float freq = EstaEnfadado ? frecuenciaVerticalEnfadado : frecuenciaVerticalNormal;
        faseVertical += freq * Time.deltaTime;

        float nuevaY = posicionBaseCombate.y + Mathf.Sin(faseVertical) * amplitudVertical;
        transform.position = new Vector3(posicionBaseCombate.x, nuevaY, posicionBaseCombate.z);
    }

    private IEnumerator EjecutarAtaque(TipoAtaqueFenix tipo)
    {
        ejecutandoAtaque = true;

        if (tipo == TipoAtaqueFenix.TornadoPerseguidor)
        {
            DispararTornadoPerseguidor();
            yield return new WaitForSeconds(0.25f);
        }
        else
        {
            yield return StartCoroutine(RutinaAvisoYEmbestidaRecta());
        }

        ejecutandoAtaque = false;
        rutinaAtaque = null;
    }

    private void DispararTornadoPerseguidor()
    {
        if (prefabTornado == null) return;
        Vector3 spawnPos = puntoDisparo != null ? puntoDisparo.position : transform.position;
        Instantiate(prefabTornado, spawnPos, Quaternion.identity);
    }

    private IEnumerator RutinaAvisoYEmbestidaRecta()
    {
        // Punto exacto de partida en la zona de combate a la derecha
        Vector3 puntoOrigenEmbestida = new Vector3(posicionBaseCombate.x, transform.position.y, transform.position.z);

        // 1. Sacudida estruendosa de aviso en el sitio antes de embestir
        float elapsed = 0f;
        float multSacudida = EstaEnfadado ? 1.35f : 1.0f;

        while (elapsed < duracionSacudidaAviso && !EstaMuerto)
        {
            elapsed += Time.deltaTime;
            float deltaCam = camaraPrincipal != null ? (camaraPrincipal.transform.position.x - ultimaCamaraX) : 0f;
            puntoOrigenEmbestida.x += deltaCam;

            float offsetX = Mathf.Sin(elapsed * frecuenciaSacudida * Mathf.PI * 2f) * intensidadSacudidaX * multSacudida;
            float offsetY = Mathf.Cos(elapsed * frecuenciaSacudida * 1.35f * Mathf.PI * 2f) * intensidadSacudidaY * multSacudida;

            transform.position = new Vector3(
                puntoOrigenEmbestida.x + offsetX,
                puntoOrigenEmbestida.y + offsetY,
                puntoOrigenEmbestida.z
            );
            yield return null;
        }

        if (EstaMuerto) yield break;

        transform.position = puntoOrigenEmbestida;

        // 2. Embestida en línea recta horizontal hacia la izquierda (sumando avance de cámara para que no se desvíe)
        float velocidadCharge = EstaEnfadado ? velocidadEmbestidaEnfadado : velocidadEmbestidaNormal;
        float distanciaRecorrida = 0f;

        while (!EstaMuerto && distanciaRecorrida < distanciaEmbestidaIzquierda)
        {
            float deltaCam = camaraPrincipal != null ? (camaraPrincipal.transform.position.x - ultimaCamaraX) : 0f;
            puntoOrigenEmbestida.x += deltaCam;

            float paso = velocidadCharge * Time.deltaTime;
            transform.position = new Vector3(
                transform.position.x - paso + deltaCam,
                puntoOrigenEmbestida.y,
                puntoOrigenEmbestida.z
            );
            distanciaRecorrida += paso;
            yield return null;
        }

        if (EstaMuerto) yield break;

        // 3. Regresar en línea recta por el mismo camino hasta su punto a la derecha
        while (!EstaMuerto)
        {
            float deltaCam = camaraPrincipal != null ? (camaraPrincipal.transform.position.x - ultimaCamaraX) : 0f;
            puntoOrigenEmbestida.x += deltaCam;

            Vector3 destino = new Vector3(puntoOrigenEmbestida.x, puntoOrigenEmbestida.y, puntoOrigenEmbestida.z);
            transform.position = Vector3.MoveTowards(
                transform.position,
                destino,
                velocidadRegresoRecto * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, destino) <= 0.08f)
            {
                transform.position = destino;
                break;
            }
            yield return null;
        }

        if (EstaMuerto) yield break;

        posicionBaseCombate.x = puntoOrigenEmbestida.x;
        float yRelativa = Mathf.Clamp(
            (puntoOrigenEmbestida.y - posicionBaseCombate.y) / Mathf.Max(0.01f, amplitudVertical),
            -1f,
            1f
        );
        faseVertical = Mathf.Asin(yRelativa);
    }

    public void RecibirDano(int cantidad)
    {
        if (EstaMuerto || cantidad <= 0) return;

        VidaActual = Mathf.Max(0, VidaActual - cantidad);

        if (spriteRenderer != null)
        {
            if (rutinaFlash != null) StopCoroutine(rutinaFlash);
            rutinaFlash = StartCoroutine(FlashDano());
        }

        float umbralVidaEnfado = vidaMaxima * porcentajeEnfado;
        if (!EstaEnfadado && VidaActual > 0 && VidaActual <= umbralVidaEnfado)
        {
            ActivarEstadoEnfadado();
        }

        if (VidaActual <= 0)
        {
            Morir();
        }
    }

    private void ActivarEstadoEnfadado()
    {
        EstaEnfadado = true;

        if (animator != null)
        {
            if (!string.IsNullOrEmpty(parametroBoolEnfadado))
                animator.SetBool(parametroBoolEnfadado, true);

            if (!string.IsNullOrEmpty(triggerGrito))
                animator.SetTrigger(triggerGrito);

            animator.speed = multiplicadorAnimEnfadado;
        }
    }

    private IEnumerator FlashDano()
    {
        spriteRenderer.color = colorFlashDano;
        yield return new WaitForSeconds(duracionFlashDano);
        if (spriteRenderer != null)
            spriteRenderer.color = colorOriginal;
        rutinaFlash = null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        IntentarDanarJugador(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        IntentarDanarJugador(collision.gameObject);
    }

    private void IntentarDanarJugador(GameObject objeto)
    {
        if (EstaMuerto || danoContacto <= 0) return;

        ControlNaveShootEmUp nave = objeto.GetComponentInParent<ControlNaveShootEmUp>();
        if (nave != null && !nave.EstaMuerta)
        {
            nave.RecibirDano(danoContacto);
        }
    }

    private void Morir()
    {
        if (EstaMuerto) return;
        EstaMuerto = true;
        PeleaActiva = false;
        ejecutandoAtaque = false;

        if (rutinaAtaque != null)
        {
            StopCoroutine(rutinaAtaque);
            rutinaAtaque = null;
        }

        TornadoPerseguidorFenix[] tornadosActivos = FindObjectsByType<TornadoPerseguidorFenix>(FindObjectsSortMode.None);
        for (int i = 0; i < tornadosActivos.Length; i++)
        {
            if (tornadosActivos[i] != null)
                Destroy(tornadosActivos[i].gameObject);
        }

        if (prefabExplosionDerrota != null)
            Instantiate(prefabExplosionDerrota, transform.position, Quaternion.identity);

        StartCoroutine(SecuenciaDerrota());
    }

    private IEnumerator SecuenciaDerrota()
    {
        // 1. Esperar unos segundos tras derrotar al Fénix
        if (retrasoTrasDerrota > 0f)
        {
            yield return new WaitForSeconds(retrasoTrasDerrota);
        }

        gameObject.SetActive(false);

        // 2. Frenar cámara y hacer que el jugador salga por la derecha fuera de pantalla
        if (camaraScroll != null)
        {
            camaraScroll.enabled = false;
        }

        if (naveJugador == null)
        {
            naveJugador = FindFirstObjectByType<ControlNaveShootEmUp>();
        }

        if (naveJugador != null && !naveJugador.EstaMuerta)
        {
            naveJugador.IniciarSalidaAutomaticaDerecha(velocidadSalidaJugadorDerecha);

            float tiempoLimite = 10f;
            float transcurrido = 0f;
            while (!naveJugador.HaSalidoPorDerecha(margenExtraSalidaDerecha) && transcurrido < tiempoLimite)
            {
                transcurrido += Time.deltaTime;
                yield return null;
            }
        }

        // 3. Esperar 2 segundos tras salir por la derecha y cargar la siguiente escena
        if (esperaTrasSalirDerecha > 0f)
        {
            yield return new WaitForSeconds(esperaTrasSalirDerecha);
        }

        if (!string.IsNullOrEmpty(nombreSiguienteEscena))
        {
            SceneManager.LoadScene(nombreSiguienteEscena);
        }
    }
}