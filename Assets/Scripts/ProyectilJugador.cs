using System.Collections.Generic;
using UnityEngine;

public class ProyectilJugador : MonoBehaviour
{
    public enum TipoProyectil
    {
        Recto,
        BombaArea,
        DiddyRebotePantalla
    }

    [Header("Tipo y movimiento")]
    [SerializeField] private TipoProyectil tipo = TipoProyectil.Recto;
    [SerializeField] private float velocidad = 16f;
    [SerializeField] private float tiempoVida = 3f;
    [SerializeField] private int dano = 1;
    [SerializeField] private bool atraviesaEnemigos = false;
    [SerializeField] private float cargaEspecialAlImpactar = 10f;

    [Header("Animaciones")]
    [SerializeField] private Animator anim;
    [SerializeField] private string triggerEncendido = "Encender";
    [SerializeField] private string triggerImpacto = "Impactar";
    [SerializeField] private string triggerExplosion = "Explotar";
    [SerializeField] private float duracionAnimacionFin = 0.35f;

    [Header("Ajustes Bomba con Área")]
    [SerializeField] private float tiempoMechaExplosion = 2.5f;
    [SerializeField] private float gravedadEscala = 0.7f;
    [SerializeField] private float radioExplosion = 2.2f;
    [SerializeField] private LayerMask capaEnemigos;

    [Header("Ajustes Diddy Rebote Pantalla")]
    [SerializeField] private float duracionRebote = 5f;
    [SerializeField] private float velocidadRebote = 22f;
    [SerializeField] private float margenPantalla = 0.5f;
    [SerializeField] private float cooldownMismoEnemigo = 0.25f;
    [SerializeField] private bool volverALaNaveAlTerminar = true;
    [SerializeField] private float velocidadRegresoNave = 26f;

    private Rigidbody2D rb;
    private Collider2D col;
    private DisparoJugador disparoOrigen;
    private Transform transformJugador;
    private Camera camaraRef;

    private Vector2 direccionRebote = new Vector2(1f, 0.75f).normalized;
    private float tiempoTranscurrido;
    private bool volviendoALaNave;
    private bool yaDetono;
    private bool inhabilitado;
    private bool diddyRegistrado;

    private readonly Dictionary<GameObject, float> ultimoGolpeEnemigo = new Dictionary<GameObject, float>();

    public int Dano => dano;

    public void Configurar(
        TipoProyectil nuevoTipo,
        float nuevaVelocidad,
        int nuevoDano,
        bool perfora,
        DisparoJugador origen,
        Transform jugadorRef,
        Camera camaraPrincipal,
        float cargaAlImpactar,
        float tiempoMecha = 2.5f,
        float gravedadBomba = 0.7f,
        float radioBomba = 2.2f,
        LayerMask mascaraEnemigos = default,
        float duracionReboteDiddy = 5f,
        float velocidadReboteDiddy = 22f,
        bool volverNave = true)
    {
        LiberarRegistroDiddySiCorresponde();

        tipo = nuevoTipo;
        velocidad = nuevaVelocidad;
        dano = nuevoDano;
        atraviesaEnemigos = perfora;
        disparoOrigen = origen;
        transformJugador = jugadorRef;
        camaraRef = camaraPrincipal != null ? camaraPrincipal : Camera.main;
        cargaEspecialAlImpactar = cargaAlImpactar;
        tiempoMechaExplosion = tiempoMecha;
        gravedadEscala = gravedadBomba;
        radioExplosion = radioBomba;
        if (mascaraEnemigos.value != 0)
        {
            capaEnemigos = mascaraEnemigos;
        }
        duracionRebote = duracionReboteDiddy;
        velocidadRebote = velocidadReboteDiddy;
        volverALaNaveAlTerminar = volverNave;

        RegistrarDiddySiCorresponde();

        float anguloAleatorio = Random.Range(-35f, 35f) * Mathf.Deg2Rad;
        direccionRebote = new Vector2(Mathf.Cos(anguloAleatorio), Mathf.Sin(anguloAleatorio)).normalized;
        if (Mathf.Abs(direccionRebote.y) < 0.35f)
        {
            direccionRebote = new Vector2(0.8f, 0.6f).normalized;
        }

        AplicarFisicasIniciales();
    }

    private void RegistrarDiddySiCorresponde()
    {
        if (tipo == TipoProyectil.DiddyRebotePantalla && disparoOrigen != null && !diddyRegistrado)
        {
            disparoOrigen.RegistrarDiddyEnPantalla();
            diddyRegistrado = true;
        }
    }

    private void LiberarRegistroDiddySiCorresponde()
    {
        if (diddyRegistrado && disparoOrigen != null)
        {
            disparoOrigen.LiberarDiddyDePantalla();
            diddyRegistrado = false;
        }
    }

    void OnDestroy()
    {
        LiberarRegistroDiddySiCorresponde();
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        if (anim == null) anim = GetComponent<Animator>();
        if (camaraRef == null) camaraRef = Camera.main;
    }

    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (col == null) col = GetComponent<Collider2D>();
        if (anim == null) anim = GetComponent<Animator>();
        if (camaraRef == null) camaraRef = Camera.main;

        RegistrarDiddySiCorresponde();

        if (tipo == TipoProyectil.Recto)
        {
            Destroy(gameObject, tiempoVida);
        }
        else if (tipo == TipoProyectil.BombaArea && anim != null && !string.IsNullOrEmpty(triggerEncendido))
        {
            anim.SetTrigger(triggerEncendido);
        }

        AplicarFisicasIniciales();
    }

    private void AplicarFisicasIniciales()
    {
        if (rb == null) return;

        if (tipo == TipoProyectil.BombaArea)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = gravedadEscala;
            rb.linearVelocity = Vector2.right * velocidad;
        }
        else
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
        }
    }

    void Update()
    {
        if (inhabilitado) return;

        tiempoTranscurrido += Time.deltaTime;

        if (tipo == TipoProyectil.Recto)
        {
            transform.position += Vector3.right * velocidad * Time.deltaTime;
        }
        else if (tipo == TipoProyectil.BombaArea)
        {
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(velocidad, rb.linearVelocity.y);
            }

            if (tiempoTranscurrido >= tiempoMechaExplosion)
            {
                DetonarArea(null);
            }
        }
        else if (tipo == TipoProyectil.DiddyRebotePantalla)
        {
            ActualizarDiddyRebotando();
        }
    }

    private void ActualizarDiddyRebotando()
    {
        if (!volviendoALaNave)
        {
            if (tiempoTranscurrido >= duracionRebote)
            {
                if (volverALaNaveAlTerminar && transformJugador != null)
                {
                    volviendoALaNave = true;
                }
                else
                {
                    LiberarRegistroDiddySiCorresponde();
                    Destroy(gameObject);
                    return;
                }
            }
            else
            {
                Vector3 siguientePos = transform.position + (Vector3)(direccionRebote * velocidadRebote * Time.deltaTime);

                if (camaraRef != null)
                {
                    float zDist = Mathf.Abs(camaraRef.transform.position.z - transform.position.z);
                    Vector3 minVis = camaraRef.ViewportToWorldPoint(new Vector3(0f, 0f, zDist));
                    Vector3 maxVis = camaraRef.ViewportToWorldPoint(new Vector3(1f, 1f, zDist));

                    float minX = minVis.x + margenPantalla;
                    float maxX = maxVis.x - margenPantalla;
                    float minY = minVis.y + margenPantalla;
                    float maxY = maxVis.y - margenPantalla;

                    if (siguientePos.x < minX)
                    {
                        siguientePos.x = minX;
                        direccionRebote.x = Mathf.Abs(direccionRebote.x);
                    }
                    else if (siguientePos.x > maxX)
                    {
                        siguientePos.x = maxX;
                        direccionRebote.x = -Mathf.Abs(direccionRebote.x);
                    }

                    if (siguientePos.y < minY)
                    {
                        siguientePos.y = minY;
                        direccionRebote.y = Mathf.Abs(direccionRebote.y);
                    }
                    else if (siguientePos.y > maxY)
                    {
                        siguientePos.y = maxY;
                        direccionRebote.y = -Mathf.Abs(direccionRebote.y);
                    }

                    direccionRebote.Normalize();
                }

                transform.position = siguientePos;
                return;
            }
        }

        if (transformJugador == null)
        {
            LiberarRegistroDiddySiCorresponde();
            Destroy(gameObject);
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            transformJugador.position,
            velocidadRegresoNave * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, transformJugador.position) <= 0.8f)
        {
            LiberarRegistroDiddySiCorresponde();
            Destroy(gameObject);
        }
    }

    private bool EsObjetivoValido(GameObject obj)
    {
        if (obj == null) return false;
        if (obj.GetComponentInParent<JefeFenix>() != null) return true;
        return obj.CompareTag("Enemigo");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (inhabilitado) return;

        if (EsObjetivoValido(other.gameObject))
        {
            if (tipo == TipoProyectil.BombaArea)
            {
                DetonarArea(other.gameObject);
            }
            else if (tipo == TipoProyectil.DiddyRebotePantalla)
            {
                GolpearEnemigoConCooldown(other.gameObject);
            }
            else
            {
                GolpearEnemigoConCooldown(other.gameObject);
                if (!atraviesaEnemigos)
                {
                    IniciarFinConAnimacion(triggerImpacto);
                }
            }
        }
    }

    private void DetonarArea(GameObject objetivoDirecto)
    {
        if (yaDetono) return;
        yaDetono = true;

        if (objetivoDirecto != null && EsObjetivoValido(objetivoDirecto))
        {
            GolpearEnemigoConCooldown(objetivoDirecto);
        }

        if (radioExplosion > 0f)
        {
            Collider2D[] alcanzados = Physics2D.OverlapCircleAll(transform.position, radioExplosion, capaEnemigos);
            foreach (Collider2D colEnemigo in alcanzados)
            {
                if (colEnemigo != null && colEnemigo.gameObject != objetivoDirecto && EsObjetivoValido(colEnemigo.gameObject))
                {
                    GolpearEnemigoConCooldown(colEnemigo.gameObject);
                }
            }
        }

        IniciarFinConAnimacion(triggerExplosion);
    }

    private void GolpearEnemigoConCooldown(GameObject enemigo)
    {
        if (enemigo == null) return;

        JefeFenix jefeFenix = enemigo.GetComponentInParent<JefeFenix>();
        GameObject claveObjetivo = jefeFenix != null ? jefeFenix.gameObject : enemigo;

        if (ultimoGolpeEnemigo.TryGetValue(claveObjetivo, out float tiempoUltimoGolpe))
        {
            if (Time.time - tiempoUltimoGolpe < cooldownMismoEnemigo)
            {
                return;
            }
        }
        ultimoGolpeEnemigo[claveObjetivo] = Time.time;

        if (disparoOrigen != null && cargaEspecialAlImpactar > 0f)
        {
            disparoOrigen.SumarCargaEspecial(cargaEspecialAlImpactar);
        }

        if (jefeFenix != null)
        {
            jefeFenix.RecibirDano(dano);
            return;
        }

        EnemigoComun enemigoComun = enemigo.GetComponentInParent<EnemigoComun>();
        if (enemigoComun != null)
        {
            enemigoComun.RecibirDano(dano);
        }
        else
        {
            Destroy(enemigo);
        }
    }

    private void IniciarFinConAnimacion(string nombreTrigger)
    {
        inhabilitado = true;
        if (col != null) col.enabled = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0f;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        if (anim != null && !string.IsNullOrEmpty(nombreTrigger))
        {
            anim.SetTrigger(nombreTrigger);
            Destroy(gameObject, duracionAnimacionFin);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (tipo == TipoProyectil.BombaArea)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, radioExplosion);
        }
    }
}