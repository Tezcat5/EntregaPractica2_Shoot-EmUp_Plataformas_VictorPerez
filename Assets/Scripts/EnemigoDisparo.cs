using UnityEngine;

public class EnemigoDisparo : MonoBehaviour
{
    [Header("Posicionamiento en la derecha")]
    [SerializeField] private float velocidadLlegada = 4.5f;
    [SerializeField] private float margenDerechoPantalla = 1.5f;
    [SerializeField] private float anchoZonaDerecha = 2.5f;
    [SerializeField] private float margenVertical = 1.2f;
    [SerializeField] private float distanciaMinimaEntreEnemigos = 1.4f;
    [SerializeField] private int maxIntentosHueco = 15;

    [Header("Límite respecto al objeto seguidor (Eje X)")]
    [SerializeField] private SeguidorCamara objetoReferencia;
    [SerializeField] private float distanciaMinimaX = 4f;
    [SerializeField] private float distanciaMaximaX = 7f;

    [Header("Quieto al llegar")]
    [SerializeField] private bool flotarAlColocarse = false;
    [SerializeField] private float amplitudFlotacion = 0.25f;
    [SerializeField] private float frecuenciaFlotacion = 2f;

    [Header("Vida y disparo")]
    [SerializeField] private int vidaMaxima = 3;
    [SerializeField] private GameObject proyectilEnemigoPrefab;
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private float velocidadBala = 7f;
    [SerializeField] private float intervaloDisparo = 1.6f;

    private int vidaActual;
    private float distanciaXAsignada;
    private Vector3 posicionObjetivo;
    private bool colocado = false;
    private float temporizadorDisparo;
    private float tiempoFlotacion;
    private Camera camaraPrincipal;

    void Start()
    {
        vidaActual = vidaMaxima;
        camaraPrincipal = Camera.main;

        if (objetoReferencia == null)
        {
            objetoReferencia = FindFirstObjectByType<SeguidorCamara>();
        }

        float minDist = Mathf.Min(distanciaMinimaX, distanciaMaximaX);
        float maxDist = Mathf.Max(distanciaMinimaX, distanciaMaximaX);
        distanciaXAsignada = Random.Range(minDist, maxDist);

        tiempoFlotacion = Random.Range(0f, Mathf.PI * 2f);
        posicionObjetivo = BuscarPosicionLibreDerecha();
    }

    void Update()
    {
        if (!colocado)
        {
            AvanzarHastaPosicion();
        }
        else
        {
            if (flotarAlColocarse)
            {
                FlotarEnSitio();
            }

            GestionarDisparo();
        }

        AplicarClampEjeX();
    }

    float ObtenerLimiteMinimoX()
    {
        if (objetoReferencia != null)
        {
            return objetoReferencia.transform.position.x + distanciaXAsignada;
        }

        if (camaraPrincipal != null)
        {
            float bordeIzquierdo = camaraPrincipal.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).x;
            return bordeIzquierdo + distanciaXAsignada;
        }

        return float.NegativeInfinity;
    }

    void AplicarClampEjeX()
    {
        float limiteMinX = ObtenerLimiteMinimoX();
        float xClampeada = Mathf.Max(transform.position.x, limiteMinX);

        if (!Mathf.Approximately(xClampeada, transform.position.x))
        {
            transform.position = new Vector3(xClampeada, transform.position.y, transform.position.z);
        }

        if (posicionObjetivo.x < limiteMinX)
        {
            posicionObjetivo.x = limiteMinX;
        }
    }

    Vector3 BuscarPosicionLibreDerecha()
    {
        if (camaraPrincipal == null)
        {
            float xFallback = transform.position.x - 3f;
            xFallback = Mathf.Max(xFallback, ObtenerLimiteMinimoX());
            return new Vector3(xFallback, transform.position.y, 0f);
        }

        Vector3 min = camaraPrincipal.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
        Vector3 max = camaraPrincipal.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));

        float limiteMinX = ObtenerLimiteMinimoX();
        float xMaxima = max.x - margenDerechoPantalla;
        float xMinima = Mathf.Max(limiteMinX, xMaxima - anchoZonaDerecha);

        if (xMinima > xMaxima)
        {
            xMaxima = xMinima;
        }

        float yMinima = min.y + margenVertical;
        float yMaxima = max.y - margenVertical;

        Vector3 mejorCandidata = new Vector3(
            Random.Range(xMinima, xMaxima),
            Random.Range(yMinima, yMaxima),
            0f
        );

        for (int i = 0; i < maxIntentosHueco; i++)
        {
            Vector3 candidata = new Vector3(
                Random.Range(xMinima, xMaxima),
                Random.Range(yMinima, yMaxima),
                0f
            );

            if (!EstaOcupada(candidata))
            {
                return candidata;
            }

            mejorCandidata = candidata;
        }

        return mejorCandidata;
    }

    bool EstaOcupada(Vector3 punto)
    {
        Collider2D[] cercanos = Physics2D.OverlapCircleAll(punto, distanciaMinimaEntreEnemigos);
        foreach (Collider2D col in cercanos)
        {
            if (col.gameObject == gameObject) continue;
            if (col.GetComponentInParent<EnemigoDisparo>() != null)
            {
                return true;
            }
        }
        return false;
    }

    void AvanzarHastaPosicion()
    {
        if (camaraPrincipal != null)
        {
            Vector3 max = camaraPrincipal.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));
            float limiteDerechoActual = max.x - margenDerechoPantalla;
            if (posicionObjetivo.x > limiteDerechoActual)
            {
                posicionObjetivo.x = limiteDerechoActual;
            }
        }

        posicionObjetivo.x = Mathf.Max(posicionObjetivo.x, ObtenerLimiteMinimoX());

        transform.position = Vector3.MoveTowards(
            transform.position,
            posicionObjetivo,
            velocidadLlegada * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, posicionObjetivo) <= 0.02f)
        {
            transform.position = posicionObjetivo;
            colocado = true;
            temporizadorDisparo = 0f;
        }
    }

    void FlotarEnSitio()
    {
        tiempoFlotacion += Time.deltaTime * frecuenciaFlotacion;
        float offsetY = Mathf.Sin(tiempoFlotacion) * amplitudFlotacion;
        transform.position = new Vector3(posicionObjetivo.x, posicionObjetivo.y + offsetY, transform.position.z);
    }

    void GestionarDisparo()
    {
        temporizadorDisparo += Time.deltaTime;
        if (temporizadorDisparo >= intervaloDisparo)
        {
            Disparar();
            temporizadorDisparo = 0f;
        }
    }

    void Disparar()
    {
        if (proyectilEnemigoPrefab == null) return;

        Vector3 origen = puntoDisparo != null
            ? puntoDisparo.position
            : transform.position + new Vector3(-0.6f, 0f, 0f);

        GameObject bala = Instantiate(proyectilEnemigoPrefab, origen, Quaternion.identity);
        Rigidbody2D rb = bala.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(-velocidadBala, 0f);
        }
    }

    public void RecibirDanio(int cantidad)
    {
        vidaActual -= cantidad;
        if (vidaActual <= 0)
        {
            Destroy(gameObject);
        }
    }
}