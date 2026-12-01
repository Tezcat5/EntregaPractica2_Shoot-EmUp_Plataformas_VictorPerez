using UnityEngine;

public class TornadoPerseguidorFenix : MonoBehaviour
{
    [Header("Persecución y duración")]
    [SerializeField] private float velocidadMovimiento = 3.6f;
    [SerializeField] private float giroSuave = 2.4f;
    [SerializeField] private float duracionPersecucion = 4.2f;

    [Header("Daño al jugador")]
    [SerializeField] private int danoAlJugador = 1;
    [SerializeField] private bool destruirAlImpactar = true;

    private Transform objetivoJugador;
    private Vector2 direccionActual = Vector2.left;
    private float tiempoVidaRestante;

    void Start()
    {
        tiempoVidaRestante = duracionPersecucion;

        ControlNaveShootEmUp nave = FindFirstObjectByType<ControlNaveShootEmUp>();
        if (nave != null)
        {
            objetivoJugador = nave.transform;
            Vector2 dirInicial = ((Vector2)objetivoJugador.position - (Vector2)transform.position).normalized;
            if (dirInicial.sqrMagnitude > 0.001f)
            {
                direccionActual = dirInicial;
            }
        }
    }

    void Update()
    {
        tiempoVidaRestante -= Time.deltaTime;
        if (tiempoVidaRestante <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        if (objetivoJugador != null)
        {
            Vector2 dirDeseada = ((Vector2)objetivoJugador.position - (Vector2)transform.position).normalized;
            if (dirDeseada.sqrMagnitude > 0.001f)
            {
                direccionActual = Vector2.Lerp(direccionActual, dirDeseada, giroSuave * Time.deltaTime).normalized;
            }
        }

        transform.position += (Vector3)(direccionActual * velocidadMovimiento * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ProcesarImpacto(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ProcesarImpacto(collision.gameObject);
    }

    private void ProcesarImpacto(GameObject otro)
    {
        ControlNaveShootEmUp nave = otro.GetComponentInParent<ControlNaveShootEmUp>();
        if (nave != null && !nave.EstaMuerta)
        {
            nave.RecibirDano(danoAlJugador);
            if (destruirAlImpactar)
            {
                Destroy(gameObject);
            }
        }
    }
}