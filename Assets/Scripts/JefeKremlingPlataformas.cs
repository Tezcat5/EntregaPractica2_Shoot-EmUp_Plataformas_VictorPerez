using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class JefeKremlingPlataformas : MonoBehaviour
{
    private enum EstadoJefe
    {
        Rondando,
        Acelerando,
        BolaRebotando,
        CansadoTrasBola,
        Muerto
    }

    [Header("Vida y Victoria (3 Pisotones)")]
    [SerializeField] private int vidaMaxima = 3;
    [SerializeField] private float esperaTrasMorir = 2.0f;
    [SerializeField] private GameObject panelHasGanado;
    [SerializeField] private GameObject efectoMuerte;

    [Header("Espacio Cerrado (Solo Izquierda <-> Derecha)")]
    [SerializeField] private bool usarLimitesManuales = true;
    [SerializeField] private float limiteIzquierdoX = -6f;
    [SerializeField] private float limiteDerechoX = 18f;
    [SerializeField] private Transform puntoIzquierdo;
    [SerializeField] private Transform puntoDerecho;
    [SerializeField] private float velocidadRonda = 3.2f;
    [SerializeField] private int direccionInicial = -1;

    [Header("Ataque 1: Acelerón Hacia Delante")]
    [SerializeField] private float intervaloEntreAtaques = 3.0f;
    [SerializeField] private float tiempoPreparacionAceleron = 0.35f;
    [SerializeField] private float velocidadAceleron = 9.0f;
    [SerializeField] private float duracionAceleron = 0.85f;

    [Header("Ataque 2: Se Convierte en Bola y Salta Arriba/Abajo ~5 Seg")]
    [SerializeField] private float duracionModoBola = 5.0f;
    [SerializeField] private float velocidadHorizontalBola = 4.0f;
    [SerializeField] private float fuerzaSaltoBolaArriba = 7.5f;
    [SerializeField] private float gravedadBola = 1.8f;
    [SerializeField] private float intervaloSaltoForzadoBola = 1.15f;
    [SerializeField] private Sprite spriteBolaOpcional;
    [SerializeField] private Vector3 escalaBola = new Vector3(0.85f, 0.85f, 1f);
    [SerializeField] private bool rotarEnModoBola = false;
    [SerializeField] private float velocidadRotacionBola = 360f;

    [Header("Cansancio Quieto Tras el Ataque de Bola")]
    [SerializeField] private float duracionCansadoTrasBola = 1.6f;

    [Header("Pisotón y Daño al Jugador")]
    [SerializeField] private float reboteJugadorAlPisar = 11.5f;
    [SerializeField] private float margenPisotón = 1.1f;
    [SerializeField] private float proteccionTrasPisotón = 0.65f;
    [SerializeField] private float cooldownDanoJugador = 0.9f;

    [Header("Visual, Giro y Flash Rojo")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private bool invertirFlipX = false;
    [SerializeField] private Color colorFlashDano = new Color(1f, 0.22f, 0.22f, 1f);
    [SerializeField] private float duracionFlash = 0.12f;

    [Header("Animaciones Kremling")]
    [SerializeField] private Animator animador;
    [SerializeField] private string clipAndar = "andarcroco";
    [SerializeField] private string clipIdle = "idlecroco";
    [SerializeField] private string clipLanzarse = "lanzarse croco";
    [SerializeField] private string clipBola = "bolacroco";

    private Rigidbody2D rb;
    private Collider2D colJefe;
    private float gravedadOriginal;
    private Vector3 escalaOriginal;
    private Sprite spriteOriginal;
    private int vidaActual;
    private int direccionActual = -1;
    private EstadoJefe estadoActual = EstadoJefe.Rondando;
    private float temporizadorAtaque;
    private float temporizadorAceleron;
    private float temporizadorPreparacion;
    private float temporizadorBola;
    private float temporizadorSaltoBola;
    private float temporizadorCansancio;
    private float ultimoDanoJugador = -999f;
    private float ultimoPisotón = -999f;
    private bool alternarAtaqueBola;
    private string animActual = "";

    private Color colorOriginal;
    private Coroutine rutinaFlash;
    private Coroutine rutinaCicloAtaque;

    public float TiempoUltimoPisotón => ultimoPisotón;
    public float ProteccionTrasPisotón => proteccionTrasPisotón;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        colJefe = GetComponent<Collider2D>();
        gravedadOriginal = rb.gravityScale > 0f ? rb.gravityScale : 2.5f;
        rb.gravityScale = gravedadOriginal;

        escalaOriginal = transform.localScale;
        vidaActual = Mathf.Max(1, vidaMaxima);
        direccionActual = direccionInicial >= 0 ? 1 : -1;

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            colorOriginal = spriteRenderer.color;
            spriteOriginal = spriteRenderer.sprite;
        }

        if (animador == null)
            animador = GetComponentInChildren<Animator>();

        if (panelHasGanado == null)
            panelHasGanado = BuscarPanelHasGanadoAutomatico();

        SincronizarLimites();
        AplicarFlip();
    }

    void Start()
    {
        temporizadorAtaque = intervaloEntreAtaques;
        ReproducirAnimacion(clipAndar);
    }

    private void SincronizarLimites()
    {
        if (!usarLimitesManuales && puntoIzquierdo != null && puntoDerecho != null)
        {
            limiteIzquierdoX = Mathf.Min(puntoIzquierdo.position.x, puntoDerecho.position.x);
            limiteDerechoX = Mathf.Max(puntoIzquierdo.position.x, puntoDerecho.position.x);
        }
        else if (limiteIzquierdoX > limiteDerechoX)
        {
            float aux = limiteIzquierdoX;
            limiteIzquierdoX = limiteDerechoX;
            limiteDerechoX = aux;
        }
    }

    void FixedUpdate()
    {
        if (estadoActual == EstadoJefe.Muerto)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        SincronizarLimites();

        if (estadoActual == EstadoJefe.Rondando)
        {
            AplicarMovimientoHorizontalFisico(velocidadRonda, true);
            ReproducirAnimacion(clipAndar);

            temporizadorAtaque -= Time.fixedDeltaTime;
            if (temporizadorAtaque <= 0f)
            {
                temporizadorAtaque = intervaloEntreAtaques;
                if (rutinaCicloAtaque != null)
                    StopCoroutine(rutinaCicloAtaque);

                rutinaCicloAtaque = StartCoroutine(EjecutarSiguienteAtaque());
            }
        }
        else if (estadoActual == EstadoJefe.Acelerando)
        {
            if (temporizadorPreparacion > 0f)
            {
                temporizadorPreparacion -= Time.fixedDeltaTime;
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                ReproducirAnimacion(clipLanzarse);
            }
            else
            {
                temporizadorAceleron -= Time.fixedDeltaTime;
                AplicarMovimientoHorizontalFisico(velocidadAceleron, false);
                ReproducirAnimacion(clipLanzarse);

                if (temporizadorAceleron <= 0f)
                {
                    estadoActual = EstadoJefe.Rondando;
                    ReproducirAnimacion(clipAndar);
                }
            }
        }
        else if (estadoActual == EstadoJefe.BolaRebotando)
        {
            temporizadorBola -= Time.fixedDeltaTime;
            if (temporizadorBola <= 0f)
            {
                EntrarEnCansancioTrasBola();
                return;
            }

            AplicarMovimientoHorizontalFisico(velocidadHorizontalBola, false);
            ReproducirAnimacion(clipBola);

            temporizadorSaltoBola -= Time.fixedDeltaTime;
            if (temporizadorSaltoBola <= 0f)
            {
                temporizadorSaltoBola = Mathf.Max(0.35f, intervaloSaltoForzadoBola);
                rb.linearVelocity = new Vector2(direccionActual * velocidadHorizontalBola, fuerzaSaltoBolaArriba);
            }

            if (rotarEnModoBola && spriteRenderer != null)
            {
                float sentidoGiro = -direccionActual * velocidadRotacionBola * Time.fixedDeltaTime;
                spriteRenderer.transform.Rotate(0f, 0f, sentidoGiro);
            }
        }
        else if (estadoActual == EstadoJefe.CansadoTrasBola)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            ReproducirAnimacion(clipIdle);

            temporizadorCansancio -= Time.fixedDeltaTime;
            if (temporizadorCansancio <= 0f)
            {
                estadoActual = EstadoJefe.Rondando;
                ReproducirAnimacion(clipAndar);
            }
        }
    }

    private void AplicarMovimientoHorizontalFisico(float velocidad, bool actualizarFlip)
    {
        float x = rb.position.x;

        if (x >= limiteDerechoX)
        {
            x = limiteDerechoX;
            direccionActual = -1;
            if (actualizarFlip) AplicarFlip();
        }
        else if (x <= limiteIzquierdoX)
        {
            x = limiteIzquierdoX;
            direccionActual = 1;
            if (actualizarFlip) AplicarFlip();
        }

        float siguienteX = Mathf.Clamp(x + direccionActual * velocidad * Time.fixedDeltaTime, limiteIzquierdoX, limiteDerechoX);
        rb.MovePosition(new Vector2(siguienteX, rb.position.y));
        rb.linearVelocity = new Vector2(direccionActual * velocidad, rb.linearVelocity.y);
    }

    private IEnumerator EjecutarSiguienteAtaque()
    {
        alternarAtaqueBola = !alternarAtaqueBola;

        if (!alternarAtaqueBola)
        {
            estadoActual = EstadoJefe.Acelerando;
            temporizadorPreparacion = tiempoPreparacionAceleron;
            temporizadorAceleron = duracionAceleron;
            yield break;
        }

        EntrarEnModoBola();
    }

    private void EntrarEnModoBola()
    {
        estadoActual = EstadoJefe.BolaRebotando;
        temporizadorBola = duracionModoBola;
        temporizadorSaltoBola = Mathf.Max(0.35f, intervaloSaltoForzadoBola);

        if (animador != null && !animador.enabled)
            animador.enabled = true;

        if (spriteRenderer != null && spriteBolaOpcional != null)
            spriteRenderer.sprite = spriteBolaOpcional;

        transform.localScale = escalaBola;
        rb.gravityScale = gravedadBola;
        rb.linearVelocity = new Vector2(direccionActual * velocidadHorizontalBola, fuerzaSaltoBolaArriba);

        animActual = "";
        ReproducirAnimacion(clipBola);
    }

    private void EntrarEnCansancioTrasBola()
    {
        if (estadoActual == EstadoJefe.Muerto) return;

        estadoActual = EstadoJefe.CansadoTrasBola;
        temporizadorCansancio = Mathf.Max(0.1f, duracionCansadoTrasBola);
        rb.gravityScale = gravedadOriginal;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        transform.localScale = escalaOriginal;

        if (spriteRenderer != null)
        {
            spriteRenderer.transform.localRotation = Quaternion.identity;
            if (spriteOriginal != null)
                spriteRenderer.sprite = spriteOriginal;
        }

        if (animador != null)
        {
            if (!animador.enabled)
                animador.enabled = true;

            animActual = "";
            ReproducirAnimacion(clipIdle);
        }

        AplicarFlip();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (estadoActual == EstadoJefe.Muerto || collision == null || collision.gameObject == null) return;

        ControladorJugadorPlataformas dk = collision.gameObject.GetComponentInParent<ControladorJugadorPlataformas>();
        if (dk != null && !dk.EstaMuerto)
        {
            if (EsPisotónEnCabeza(dk))
            {
                EjecutarPisotónSobreJefe(dk);
            }
            else if (Time.time - ultimoPisotón > proteccionTrasPisotón && Time.time - ultimoDanoJugador >= cooldownDanoJugador)
            {
                ultimoDanoJugador = Time.time;
                dk.RecibirDanoDeEnemigo(transform);
            }
            return;
        }

        if (estadoActual == EstadoJefe.BolaRebotando && collision.contactCount > 0)
        {
            Vector2 normal = collision.GetContact(0).normal;
            if (normal.y > 0.35f)
            {
                temporizadorSaltoBola = Mathf.Max(0.35f, intervaloSaltoForzadoBola);
                rb.linearVelocity = new Vector2(direccionActual * velocidadHorizontalBola, fuerzaSaltoBolaArriba);
            }
            else if (Mathf.Abs(normal.x) > 0.35f)
            {
                direccionActual = normal.x > 0f ? 1 : -1;
                rb.linearVelocity = new Vector2(direccionActual * velocidadHorizontalBola, rb.linearVelocity.y);
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (estadoActual == EstadoJefe.Muerto || collision == null || collision.gameObject == null) return;

        ControladorJugadorPlataformas dk = collision.gameObject.GetComponentInParent<ControladorJugadorPlataformas>();
        if (dk != null && !dk.EstaMuerto && EsPisotónEnCabeza(dk))
        {
            EjecutarPisotónSobreJefe(dk);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (estadoActual == EstadoJefe.Muerto || other == null) return;

        ControladorJugadorPlataformas dk = other.GetComponentInParent<ControladorJugadorPlataformas>();
        if (dk != null && !dk.EstaMuerto)
        {
            if (EsPisotónEnCabeza(dk))
            {
                EjecutarPisotónSobreJefe(dk);
            }
            else if (Time.time - ultimoPisotón > proteccionTrasPisotón && Time.time - ultimoDanoJugador >= cooldownDanoJugador)
            {
                ultimoDanoJugador = Time.time;
                dk.RecibirDanoDeEnemigo(transform);
            }
        }
    }

    public bool EsPisotónEnCabeza(ControladorJugadorPlataformas dk)
    {
        if (dk == null) return false;

        Rigidbody2D rbDK = dk.GetComponent<Rigidbody2D>();
        Collider2D colDK = dk.GetComponent<Collider2D>();

        float velYDK = rbDK != null ? rbDK.linearVelocity.y : 0f;
        float baseDK = colDK != null ? colDK.bounds.min.y : dk.transform.position.y;
        float centroDK = colDK != null ? colDK.bounds.center.y : dk.transform.position.y;

        float limiteSuperiorJefe = colJefe != null ? colJefe.bounds.max.y : transform.position.y + 0.5f;
        float centroJefeY = colJefe != null ? colJefe.bounds.center.y : transform.position.y;

        return velYDK <= 5.0f &&
            ((baseDK + margenPisotón) >= limiteSuperiorJefe ||
             baseDK >= (centroJefeY - 0.15f) ||
             centroDK > centroJefeY);
    }

    private void EjecutarPisotónSobreJefe(ControladorJugadorPlataformas dk)
    {
        if (Time.time - ultimoPisotón < 0.35f) return;
        ultimoPisotón = Time.time;
        ultimoDanoJugador = Time.time;

        RecibirDano(1);

        Rigidbody2D rbDK = dk.GetComponent<Rigidbody2D>();
        if (rbDK != null)
            rbDK.linearVelocity = new Vector2(rbDK.linearVelocity.x, reboteJugadorAlPisar);
    }

    public void RecibirDano(int cantidad)
    {
        if (estadoActual == EstadoJefe.Muerto || cantidad <= 0) return;

        vidaActual -= cantidad;

        if (spriteRenderer != null)
        {
            if (rutinaFlash != null)
                StopCoroutine(rutinaFlash);

            rutinaFlash = StartCoroutine(FlashRojo());
        }

        if (vidaActual <= 0)
        {
            vidaActual = 0;
            Morir();
        }
    }

    public void Morir()
    {
        if (estadoActual == EstadoJefe.Muerto) return;
        estadoActual = EstadoJefe.Muerto;

        if (rutinaCicloAtaque != null)
        {
            StopCoroutine(rutinaCicloAtaque);
            rutinaCicloAtaque = null;
        }

        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        if (efectoMuerte != null)
            Instantiate(efectoMuerte, transform.position, Quaternion.identity);

        StartCoroutine(SecuenciaMuerteYHasGanado());
    }

    private IEnumerator SecuenciaMuerteYHasGanado()
    {
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        Collider2D[] cols = GetComponentsInChildren<Collider2D>();
        for (int i = 0; i < cols.Length; i++)
        {
            if (cols[i] != null)
                cols[i].enabled = false;
        }

        yield return new WaitForSeconds(esperaTrasMorir);

        if (panelHasGanado == null)
            panelHasGanado = BuscarPanelHasGanadoAutomatico();

        if (panelHasGanado != null)
            panelHasGanado.SetActive(true);

        Destroy(gameObject);
    }

    private GameObject BuscarPanelHasGanadoAutomatico()
    {
        GameObject[] todos = Resources.FindObjectsOfTypeAll<GameObject>();
        for (int i = 0; i < todos.Length; i++)
        {
            GameObject go = todos[i];
            if (go == null || !go.scene.IsValid()) continue;

            string nombre = go.name.ToLowerInvariant();
            if ((nombre.Contains("hasganado") || nombre.Contains("ganado") || nombre.Contains("victoria"))
                && go.GetComponentInParent<Canvas>() != null)
            {
                return go;
            }
        }
        return null;
    }

    private IEnumerator FlashRojo()
    {
        spriteRenderer.color = colorFlashDano;
        yield return new WaitForSeconds(duracionFlash);

        if (spriteRenderer != null && estadoActual != EstadoJefe.Muerto)
            spriteRenderer.color = colorOriginal;

        rutinaFlash = null;
    }

    private void AplicarFlip()
    {
        if (spriteRenderer == null) return;
        bool miraIzquierda = direccionActual < 0;
        spriteRenderer.flipX = invertirFlipX ? !miraIzquierda : miraIzquierda;
    }

    private void ReproducirAnimacion(string nombreClip)
    {
        if (animador == null || !animador.enabled || string.IsNullOrEmpty(nombreClip) || animActual == nombreClip) return;
        animActual = nombreClip;
        animador.Play(nombreClip);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 izq = new Vector3(limiteIzquierdoX, transform.position.y, transform.position.z);
        Vector3 der = new Vector3(limiteDerechoX, transform.position.y, transform.position.z);
        Gizmos.DrawLine(izq, der);
        Gizmos.DrawSphere(izq, 0.16f);
        Gizmos.DrawSphere(der, 0.16f);
    }
}