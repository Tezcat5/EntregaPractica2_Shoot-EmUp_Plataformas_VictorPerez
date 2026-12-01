using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class ControladorJugadorPlataformas : MonoBehaviour
{
    [Header("Movimiento y Salto (WASD)")]
    [SerializeField] private float velocidadMovimiento = 4.5f;
    [SerializeField] private float fuerzaSalto = 11f;
    [SerializeField] private LayerMask capaSuelo;
    [SerializeField] private Transform chequeoSuelo;
    [SerializeField] private float radioChequeoSuelo = 0.2f;

    [Header("Agarre y Escalada King of Swing (Q = Izq | E = Der)")]
    [SerializeField] private float radioDeteccionAgarre = 1.35f;
    [SerializeField] private LayerMask capaAgarre;
    [SerializeField] private float velocidadGiroEje = 110f;
    [SerializeField] private float multiplicadorSentidoDerecha = -1f;
    [SerializeField] private float multiplicadorSentidoIzquierda = 1f;
    [SerializeField] private Transform anclaManoIzquierda;
    [SerializeField] private Transform anclaManoDerecha;
    [SerializeField] private bool rotarSpriteConEje = true;

    [Header("Mini Saltito al Soltar y Dos Manos (Q + E)")]
    [SerializeField] private float miniSaltoSoltarUnaMano = 5.5f;
    [SerializeField] private float impulsoArribaDosManos = 13.5f;
    [SerializeField] private float apoyoHorizontalSoltarDosManos = 4.5f;
    [SerializeField] private float tiempoCargaDosManos = 2f;
    [SerializeField] private float velocidadPropulsionCargada = 20f;

    [Header("Pisotón a Enemigos (Parte Superior / Cabeza)")]
    [SerializeField] private LayerMask capaEnemigos;
    [SerializeField] private string tagEnemigo = "Enemigo";
    [SerializeField] private int danoAEnemigo = 1;
    [SerializeField] private float rebotePisotón = 11f;
    [SerializeField] private float margenAlturaCabeza = 1.0f;
    [SerializeField] private bool destruirSiNoTieneVida = false;

    [Header("Vidas y Daño Recibido de Enemigos (3 Vidas HUD)")]
    [SerializeField] private int vidasMaximas = 3;
    [SerializeField] private int danoRecibidoPorGolpe = 1;
    [SerializeField] private float cooldownDanoRecibido = 1.0f;
    [SerializeField] private float empujeReboteHorizontal = 5.0f;
    [SerializeField] private float empujeReboteVertical = 6.5f;
    [SerializeField] private HUDVidasPlataformas hudVidasPlataformas;

    [Header("Muerte Tipo Sonic y Canvas")]
    [SerializeField] private string clipMuerte = "MUERTEDK";
    [SerializeField] private float impulsoSaltoMuerteY = 8.5f;
    [SerializeField] private float gravedadCaidaMuerte = 3.5f;
    [SerializeField] private float duracionSubidaAntesDeCaer = 0.28f;
    [SerializeField] private float esperaAntesDePanelPerdido = 1.1f;
    [SerializeField] private GameObject panelHasPerdido;
    [SerializeField] private float esperaEntrePerdidoYDecisiones = 1.5f;
    [SerializeField] private GameObject panelMenuDecisiones;
    [SerializeField] private bool ocultarPerdidoAlMostrarDecisiones = false;
    [SerializeField] private bool pausarAlMostrarPanel = false;

    [Header("Feedback Visual de Daño en DK")]
    [SerializeField] private SpriteRenderer spriteJugador;
    [SerializeField] private Color colorFlashDanoDK = new Color(1f, 0.25f, 0.25f, 1f);
    [SerializeField] private float duracionFlashDanoDK = 0.14f;

    [Header("Animaciones DK")]
    [SerializeField] private Animator animadorDK;
    [SerializeField] private string clipIdle = "IdleDK";
    [SerializeField] private string clipCaminar = "CaminarDK";
    [SerializeField] private string clipSaltar = "SaltarDK";
    [SerializeField] private string clipAgarreIzq = "IzquierdaDK";
    [SerializeField] private string clipAgarreDer = "DerechaDK";
    [SerializeField] private string clipAgarreDos = "DosIDK";

    public int VidasActuales { get; private set; }
    public bool EstaMuerto => estaMuerto;

    private Rigidbody2D rb;
    private Collider2D colJugador;
    private bool enSuelo;
    private float gravedadOriginal;
    private Vector3 escalaBase;

    private Transform agarreActual;
    private bool manoIzqAgarrada;
    private bool manoDerAgarrada;
    private bool qEstabaPulsada;
    private bool eEstabaPulsada;
    private bool estabaAgarradoElFrameAnterior;
    private bool estabanDosManosElFrameAnterior;
    private float temporizadorDosManos;
    private int direccionGiro = 1;
    private string animacionActual = "";

    private float ultimoTiempoDanoRecibido = -999f;
    private Color colorOriginalDK;
    private Coroutine rutinaFlashDK;
    private bool estaMuerto;
    private Coroutine rutinaMuerte;

    private bool TieneAgarreValido => agarreActual != null && EstaEnCapa(agarreActual.gameObject, capaAgarre);
    private bool EstaAgarradoUnaMano => TieneAgarreValido && (manoIzqAgarrada ^ manoDerAgarrada);
    private bool EstaAgarradoDosManos => TieneAgarreValido && manoIzqAgarrada && manoDerAgarrada;

    void Awake()
    {
        Time.timeScale = 1f;

        rb = GetComponent<Rigidbody2D>();
        colJugador = GetComponent<Collider2D>();
        gravedadOriginal = rb.gravityScale > 0f ? rb.gravityScale : 2.5f;
        rb.gravityScale = gravedadOriginal;
        escalaBase = transform.localScale;
        VidasActuales = Mathf.Max(1, vidasMaximas);

        if (animadorDK == null)
            animadorDK = GetComponentInChildren<Animator>();

        if (spriteJugador == null)
            spriteJugador = GetComponentInChildren<SpriteRenderer>();

        if (spriteJugador != null)
            colorOriginalDK = spriteJugador.color;

        if (hudVidasPlataformas == null)
            hudVidasPlataformas = FindFirstObjectByType<HUDVidasPlataformas>();

        if (panelHasPerdido == null)
            panelHasPerdido = BuscarObjetoCanvasPorNombre("hasperdido");

        if (panelMenuDecisiones == null)
            panelMenuDecisiones = BuscarObjetoCanvasPorNombre("menudecision");
    }

    void Start()
    {
        RefrescarHUDVidas();
    }

    private GameObject BuscarObjetoCanvasPorNombre(string fragmentoNombre)
    {
        GameObject[] todos = Resources.FindObjectsOfTypeAll<GameObject>();
        string buscado = fragmentoNombre.ToLowerInvariant();

        for (int i = 0; i < todos.Length; i++)
        {
            GameObject go = todos[i];
            if (go == null || !go.scene.IsValid()) continue;

            string nombre = go.name.ToLowerInvariant();
            if (nombre.Contains(buscado) && go.GetComponentInParent<Canvas>(true) != null)
                return go;
        }
        return null;
    }

    private void RefrescarHUDVidas()
    {
        if (hudVidasPlataformas != null)
            hudVidasPlataformas.ActualizarVidas(VidasActuales);
    }

    void Update()
    {
        if (estaMuerto)
            return;

        float inputX = LeerMovimientoHorizontal();
        float inputY = LeerMovimientoVertical();
        bool pulsaSalto = LeerSalto();
        bool mantieneQ = LeerManoIzquierda();
        bool mantieneE = LeerManoDerecha();

        bool qRecienPulsada = mantieneQ && !qEstabaPulsada;
        bool eRecienPulsada = mantieneE && !eEstabaPulsada;

        if (chequeoSuelo != null)
            enSuelo = Physics2D.OverlapCircle(chequeoSuelo.position, radioChequeoSuelo, capaSuelo);

        ActualizarEstadoAgarre(mantieneQ, mantieneE, qRecienPulsada, eRecienPulsada);

        if (EstaAgarradoUnaMano || EstaAgarradoDosManos)
        {
            estabaAgarradoElFrameAnterior = true;
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;

            if (EstaAgarradoDosManos)
            {
                temporizadorDosManos += Time.deltaTime;
                estabanDosManosElFrameAnterior = true;

                if (Mathf.Abs(inputX) > 0.05f)
                    AplicarDireccionMirada(inputX);

                if (temporizadorDosManos >= tiempoCargaDosManos)
                {
                    PropulsarHaciaDondeApunta(inputX, inputY);
                    GuardarEstadoTeclas(mantieneQ, mantieneE);
                    ActualizarAnimacion(inputX);
                    return;
                }

                if (pulsaSalto)
                {
                    PropulsarHaciaArribaDosManos(inputX);
                    GuardarEstadoTeclas(mantieneQ, mantieneE);
                    ActualizarAnimacion(inputX);
                    return;
                }
            }
            else
            {
                if (estabanDosManosElFrameAnterior)
                {
                    temporizadorDosManos = 0f;
                    estabanDosManosElFrameAnterior = false;
                }

                Transform pivote = ObtenerPivoteManoActiva();

                if (Mathf.Abs(inputX) > 0.01f)
                    direccionGiro = inputX > 0 ? 1 : -1;

                float sentidoMano = manoDerAgarrada ? multiplicadorSentidoDerecha : multiplicadorSentidoIzquierda;
                float anguloPaso = sentidoMano * direccionGiro * velocidadGiroEje * Time.deltaTime;

                transform.RotateAround(pivote.position, Vector3.forward, anguloPaso);

                if (!rotarSpriteConEje)
                    transform.rotation = Quaternion.identity;

                if (pulsaSalto)
                {
                    SoltarUnaManoConMiniSaltito(inputX, fuerzaSalto);
                    GuardarEstadoTeclas(mantieneQ, mantieneE);
                    ActualizarAnimacion(inputX);
                    return;
                }
            }
        }
        else
        {
            if (estabanDosManosElFrameAnterior)
            {
                bool soltoAntesDeTiempo = temporizadorDosManos < tiempoCargaDosManos;
                temporizadorDosManos = 0f;
                estabanDosManosElFrameAnterior = false;
                estabaAgarradoElFrameAnterior = false;

                if (soltoAntesDeTiempo)
                {
                    PropulsarHaciaArribaDosManos(inputX);
                    GuardarEstadoTeclas(mantieneQ, mantieneE);
                    ActualizarAnimacion(inputX);
                    return;
                }
            }
            else if (estabaAgarradoElFrameAnterior)
            {
                estabaAgarradoElFrameAnterior = false;
                temporizadorDosManos = 0f;
                SoltarUnaManoConMiniSaltito(inputX, miniSaltoSoltarUnaMano);
                GuardarEstadoTeclas(mantieneQ, mantieneE);
                ActualizarAnimacion(inputX);
                return;
            }

            temporizadorDosManos = 0f;

            if (!rotarSpriteConEje)
                transform.rotation = Quaternion.identity;
            else
                transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.identity, Time.deltaTime * 12f);

            rb.gravityScale = gravedadOriginal;
            rb.linearVelocity = new Vector2(inputX * velocidadMovimiento, rb.linearVelocity.y);

            if (Mathf.Abs(inputX) > 0.01f)
                AplicarDireccionMirada(inputX);

            if (pulsaSalto && enSuelo)
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
        }

        GuardarEstadoTeclas(mantieneQ, mantieneE);
        ActualizarAnimacion(inputX);
    }

    private void GuardarEstadoTeclas(bool q, bool e)
    {
        qEstabaPulsada = q;
        eEstabaPulsada = e;
    }

    private void AplicarDireccionMirada(float dirX)
    {
        float signo = dirX >= 0f ? 1f : -1f;
        transform.localScale = new Vector3(signo * Mathf.Abs(escalaBase.x), escalaBase.y, escalaBase.z);
    }

    private Transform ObtenerPivoteManoActiva()
    {
        if (manoIzqAgarrada && !manoDerAgarrada && anclaManoIzquierda != null)
            return anclaManoIzquierda;

        if (manoDerAgarrada && !manoIzqAgarrada && anclaManoDerecha != null)
            return anclaManoDerecha;

        return agarreActual;
    }

    private void ActualizarEstadoAgarre(bool q, bool e, bool qRecienPulsada, bool eRecienPulsada)
    {
        if (!q && !e)
        {
            manoIzqAgarrada = false;
            manoDerAgarrada = false;
            agarreActual = null;
            return;
        }

        Transform pegCercano = BuscarPuntoAgarreEstricto();

        if (pegCercano != null)
        {
            if (agarreActual != null && (qRecienPulsada || eRecienPulsada))
            {
                agarreActual = pegCercano;
            }
            else if (agarreActual == null)
            {
                agarreActual = pegCercano;
            }
        }

        if (!TieneAgarreValido)
        {
            manoIzqAgarrada = false;
            manoDerAgarrada = false;
            agarreActual = null;
            return;
        }

        if (q && e)
        {
            manoIzqAgarrada = true;
            manoDerAgarrada = true;
        }
        else if (qRecienPulsada && !e)
        {
            manoIzqAgarrada = true;
            manoDerAgarrada = false;
        }
        else if (eRecienPulsada && !q)
        {
            manoIzqAgarrada = false;
            manoDerAgarrada = true;
        }
        else
        {
            manoIzqAgarrada = q;
            manoDerAgarrada = e;
        }
    }

    private Transform BuscarPuntoAgarreEstricto()
    {
        if (capaAgarre.value == 0) return null;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radioDeteccionAgarre, capaAgarre);
        Transform mejor = null;
        float menorDist = float.MaxValue;

        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D col = hits[i];
            if (col == null || !col.enabled || !col.gameObject.activeInHierarchy) continue;
            if (!EstaEnCapa(col.gameObject, capaAgarre)) continue;

            float d = Vector2.Distance(transform.position, col.transform.position);
            if (d <= radioDeteccionAgarre && d < menorDist)
            {
                menorDist = d;
                mejor = col.transform;
            }
        }

        return mejor;
    }

    private bool EstaEnCapa(GameObject obj, LayerMask mascara)
    {
        if (obj == null || mascara.value == 0) return false;
        return (mascara.value & (1 << obj.layer)) != 0;
    }

    private void PropulsarHaciaArribaDosManos(float inputX)
    {
        manoIzqAgarrada = false;
        manoDerAgarrada = false;
        agarreActual = null;
        estabaAgarradoElFrameAnterior = false;
        temporizadorDosManos = 0f;
        transform.rotation = Quaternion.identity;
        rb.gravityScale = gravedadOriginal;
        rb.linearVelocity = new Vector2(inputX * apoyoHorizontalSoltarDosManos, impulsoArribaDosManos);
    }

    private void PropulsarHaciaDondeApunta(float inputX, float inputY)
    {
        float dirMiradaX = transform.localScale.x >= 0f ? 1f : -1f;
        Vector2 direccionApunte = new Vector2(
            Mathf.Abs(inputX) > 0.05f ? inputX : dirMiradaX,
            Mathf.Abs(inputY) > 0.05f ? inputY : 0.25f
        ).normalized;

        if (direccionApunte.x > 0.05f)
            AplicarDireccionMirada(1f);
        else if (direccionApunte.x < -0.05f)
            AplicarDireccionMirada(-1f);

        manoIzqAgarrada = false;
        manoDerAgarrada = false;
        agarreActual = null;
        estabaAgarradoElFrameAnterior = false;
        temporizadorDosManos = 0f;
        transform.rotation = Quaternion.identity;
        rb.gravityScale = gravedadOriginal;
        rb.linearVelocity = direccionApunte * velocidadPropulsionCargada;
    }

    private void SoltarUnaManoConMiniSaltito(float inputX, float impulsoY)
    {
        manoIzqAgarrada = false;
        manoDerAgarrada = false;
        agarreActual = null;
        estabaAgarradoElFrameAnterior = false;
        temporizadorDosManos = 0f;
        transform.rotation = Quaternion.identity;
        rb.gravityScale = gravedadOriginal;
        rb.linearVelocity = new Vector2(inputX * velocidadMovimiento, impulsoY);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (estaMuerto) return;

        float? puntoContactoY = collision.contactCount > 0 ? collision.GetContact(0).point.y : (float?)null;
        EvaluarInteraccionEnemigo(collision.gameObject, collision.collider, puntoContactoY);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (estaMuerto) return;
        EvaluarInteraccionEnemigo(other.gameObject, other, null);
    }

    private void EvaluarInteraccionEnemigo(GameObject objetoEnemigo, Collider2D colEnemigo, float? puntoContactoY)
    {
        if (objetoEnemigo == null) return;

        GameObject objetivoRaiz = objetoEnemigo.transform.root != null ? objetoEnemigo.transform.root.gameObject : objetoEnemigo;
        JefeKremlingPlataformas jefe = objetivoRaiz.GetComponentInChildren<JefeKremlingPlataformas>();
        VidaEnemigoPlataformas vidaScript = objetivoRaiz.GetComponentInChildren<VidaEnemigoPlataformas>();

        bool esEnemigoPorCapa = capaEnemigos.value != 0 &&
            (EstaEnCapa(objetoEnemigo, capaEnemigos) || EstaEnCapa(objetivoRaiz, capaEnemigos));
        bool esEnemigoPorTag = !string.IsNullOrEmpty(tagEnemigo) &&
            (objetoEnemigo.CompareTag(tagEnemigo) || objetivoRaiz.CompareTag(tagEnemigo));

        if (!esEnemigoPorCapa && !esEnemigoPorTag && jefe == null && vidaScript == null)
            return;

        if (Time.time - ultimoTiempoDanoRecibido < cooldownDanoRecibido * 0.35f)
            return;

        float lineaSuperiorCollider = ObtenerLimiteSuperiorEnemigo(objetoEnemigo, objetivoRaiz, colEnemigo);
        float centroEnemigoY = ObtenerCentroEnemigoY(objetoEnemigo, objetivoRaiz, colEnemigo);
        float baseJugador = ObtenerBaseJugador();
        float alturaReferencia = puntoContactoY.HasValue
            ? Mathf.Max(baseJugador, puntoContactoY.Value)
            : baseJugador;

        bool pisaPorArriba = rb.linearVelocity.y <= 3.5f &&
            ((alturaReferencia + margenAlturaCabeza) >= lineaSuperiorCollider || baseJugador >= centroEnemigoY);

        if (jefe != null && jefe.EsPisotónEnCabeza(this))
        {
            pisaPorArriba = true;
        }

        if (pisaPorArriba)
        {
            if (jefe != null)
            {
                jefe.RecibirDano(danoAEnemigo);
            }
            else if (vidaScript != null)
            {
                vidaScript.RecibirDano(danoAEnemigo);
            }
            else
            {
                objetivoRaiz.SendMessage("RecibirDano", danoAEnemigo, SendMessageOptions.DontRequireReceiver);
                objetivoRaiz.SendMessage("Morir", SendMessageOptions.DontRequireReceiver);

                if (destruirSiNoTieneVida)
                {
                    Destroy(objetivoRaiz);
                }
            }

            enSuelo = false;
            rb.gravityScale = gravedadOriginal;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rebotePisotón);
        }
        else if (jefe == null)
        {
            RecibirDanoDeEnemigo(objetoEnemigo.transform);
        }
    }

    private float ObtenerBaseJugador()
    {
        if (colJugador != null && colJugador.enabled)
            return colJugador.bounds.min.y;

        if (chequeoSuelo != null)
            return chequeoSuelo.position.y;

        return transform.position.y;
    }

    private float ObtenerCentroEnemigoY(GameObject objetoEnemigo, GameObject objetivoRaiz, Collider2D colEnemigo)
    {
        if (colEnemigo != null && colEnemigo.enabled)
            return colEnemigo.bounds.center.y;

        Collider2D[] cols = objetivoRaiz.GetComponentsInChildren<Collider2D>();
        for (int i = 0; i < cols.Length; i++)
        {
            if (cols[i] != null && cols[i].enabled && !cols[i].isTrigger)
                return cols[i].bounds.center.y;
        }

        return objetoEnemigo.transform.position.y;
    }

    private float ObtenerLimiteSuperiorEnemigo(GameObject objetoEnemigo, GameObject objetivoRaiz, Collider2D colEnemigo)
    {
        float maxY = float.NegativeInfinity;
        bool encontrado = false;

        if (colEnemigo != null && colEnemigo.enabled)
        {
            maxY = colEnemigo.bounds.max.y;
            encontrado = true;
        }

        Collider2D[] cols = objetivoRaiz.GetComponentsInChildren<Collider2D>();
        for (int i = 0; i < cols.Length; i++)
        {
            if (cols[i] != null && cols[i].enabled && !cols[i].isTrigger)
            {
                maxY = encontrado ? Mathf.Max(maxY, cols[i].bounds.max.y) : cols[i].bounds.max.y;
                encontrado = true;
            }
        }

        return encontrado ? maxY : objetoEnemigo.transform.position.y;
    }

    public void RecibirDanoDeEnemigo(Transform origenEnemigo)
    {
        if (estaMuerto) return;

        if (origenEnemigo != null)
        {
            JefeKremlingPlataformas jefeOrigen = origenEnemigo.GetComponentInParent<JefeKremlingPlataformas>();
            if (jefeOrigen != null &&
                (Time.time - jefeOrigen.TiempoUltimoPisotón <= jefeOrigen.ProteccionTrasPisotón ||
                 jefeOrigen.EsPisotónEnCabeza(this)))
            {
                return;
            }
        }

        if (Time.time - ultimoTiempoDanoRecibido < cooldownDanoRecibido)
            return;

        ultimoTiempoDanoRecibido = Time.time;

        manoIzqAgarrada = false;
        manoDerAgarrada = false;
        agarreActual = null;
        estabaAgarradoElFrameAnterior = false;
        estabanDosManosElFrameAnterior = false;
        temporizadorDosManos = 0f;
        transform.rotation = Quaternion.identity;

        VidasActuales = Mathf.Max(0, VidasActuales - danoRecibidoPorGolpe);
        RefrescarHUDVidas();

        if (spriteJugador != null)
        {
            if (rutinaFlashDK != null)
                StopCoroutine(rutinaFlashDK);

            rutinaFlashDK = StartCoroutine(FlashRojoDK());
        }

        if (VidasActuales <= 0)
        {
            IniciarMuerteTipoSonic();
            return;
        }

        float dirX = 0f;
        if (origenEnemigo != null)
            dirX = transform.position.x >= origenEnemigo.position.x ? 1f : -1f;
        else
            dirX = transform.localScale.x >= 0f ? -1f : 1f;

        enSuelo = false;
        rb.gravityScale = gravedadOriginal;
        rb.linearVelocity = new Vector2(dirX * empujeReboteHorizontal, empujeReboteVertical);
    }

    public void QuitarTodasLasVidasYMuerteSonic()
    {
        if (estaMuerto) return;

        VidasActuales = 0;
        RefrescarHUDVidas();
        IniciarMuerteTipoSonic();
    }

    public void IniciarMuerteTipoSonic()
    {
        if (estaMuerto) return;
        estaMuerto = true;

        manoIzqAgarrada = false;
        manoDerAgarrada = false;
        agarreActual = null;
        estabaAgarradoElFrameAnterior = false;
        estabanDosManosElFrameAnterior = false;
        temporizadorDosManos = 0f;
        transform.rotation = Quaternion.identity;

        if (rutinaFlashDK != null)
        {
            StopCoroutine(rutinaFlashDK);
            rutinaFlashDK = null;
        }

        if (spriteJugador != null)
            spriteJugador.color = colorOriginalDK;

        Collider2D[] todosCols = GetComponentsInChildren<Collider2D>();
        for (int i = 0; i < todosCols.Length; i++)
        {
            if (todosCols[i] != null)
                todosCols[i].enabled = false;
        }

        if (animadorDK != null && !string.IsNullOrEmpty(clipMuerte))
        {
            animacionActual = clipMuerte;
            animadorDK.Play(clipMuerte);
        }

        if (rutinaMuerte != null)
            StopCoroutine(rutinaMuerte);

        rutinaMuerte = StartCoroutine(SecuenciaMuerteSonicYPanel());
    }

    private IEnumerator SecuenciaMuerteSonicYPanel()
    {
        float xFijaMuerte = transform.position.x;

        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(0f, impulsoSaltoMuerteY);

        float tSubida = 0f;
        while (tSubida < duracionSubidaAntesDeCaer)
        {
            tSubida += Time.deltaTime;
            transform.position = new Vector3(xFijaMuerte, transform.position.y, transform.position.z);
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            yield return null;
        }

        rb.gravityScale = gravedadCaidaMuerte;
        rb.linearVelocity = new Vector2(0f, Mathf.Min(rb.linearVelocity.y, 0f));

        float tCaida = 0f;
        while (tCaida < esperaAntesDePanelPerdido)
        {
            tCaida += Time.deltaTime;
            transform.position = new Vector3(xFijaMuerte, transform.position.y, transform.position.z);
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;

        if (panelHasPerdido == null)
            panelHasPerdido = BuscarObjetoCanvasPorNombre("hasperdido");

        if (panelHasPerdido != null)
            panelHasPerdido.SetActive(true);

        if (esperaEntrePerdidoYDecisiones > 0f)
            yield return new WaitForSecondsRealtime(esperaEntrePerdidoYDecisiones);

        if (panelMenuDecisiones == null)
            panelMenuDecisiones = BuscarObjetoCanvasPorNombre("menudecision");

        if (ocultarPerdidoAlMostrarDecisiones && panelHasPerdido != null)
            panelHasPerdido.SetActive(false);

        if (panelMenuDecisiones != null)
            panelMenuDecisiones.SetActive(true);

        if (pausarAlMostrarPanel)
            Time.timeScale = 0f;
    }

    private IEnumerator FlashRojoDK()
    {
        spriteJugador.color = colorFlashDanoDK;
        yield return new WaitForSeconds(duracionFlashDanoDK);

        if (spriteJugador != null && !estaMuerto)
            spriteJugador.color = colorOriginalDK;

        rutinaFlashDK = null;
    }

    private void ActualizarAnimacion(float inputX)
    {
        if (animadorDK == null || estaMuerto) return;

        string deseada = clipIdle;

        if (EstaAgarradoDosManos)
            deseada = clipAgarreDos;
        else if (manoIzqAgarrada)
            deseada = clipAgarreIzq;
        else if (manoDerAgarrada)
            deseada = clipAgarreDer;
        else if (!enSuelo)
            deseada = clipSaltar;
        else if (Mathf.Abs(inputX) > 0.05f)
            deseada = clipCaminar;
        else
            deseada = clipIdle;

        if (deseada != animacionActual)
        {
            animacionActual = deseada;
            animadorDK.Play(deseada);
        }
    }

    private float LeerMovimientoHorizontal()
    {
        float x = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
        }
        if (Mathf.Approximately(x, 0f))
            x = Input.GetAxisRaw("Horizontal");

        return Mathf.Clamp(x, -1f, 1f);
    }

    private float LeerMovimientoVertical()
    {
        float y = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) y -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) y += 1f;
        }
        if (Mathf.Approximately(y, 0f))
            y = Input.GetAxisRaw("Vertical");

        return Mathf.Clamp(y, -1f, 1f);
    }

    private bool LeerSalto()
    {
        if (Keyboard.current != null && (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame))
            return true;
        return Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space);
    }

    private bool LeerManoIzquierda()
    {
        if (Keyboard.current != null && Keyboard.current.qKey.isPressed) return true;
        return Input.GetKey(KeyCode.Q);
    }

    private bool LeerManoDerecha()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.isPressed) return true;
        return Input.GetKey(KeyCode.E);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radioDeteccionAgarre);

        if (chequeoSuelo != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(chequeoSuelo.position, radioChequeoSuelo);
        }
    }
}