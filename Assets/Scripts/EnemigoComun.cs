using System.Collections;
using UnityEngine;

public class EnemigoComun : MonoBehaviour
{
    public enum TipoMovimiento
    {
        LineaRectaCamara,       // Enemigo 1: recto suave en pantalla (lanza huevos)
        SubirBajarLento,        // Enemigo 2: sube y baja todo el rato, lento
        SubirBajarRapido,       // Enemigo 3: sube y baja todo el rato, más rápido que el 2
        VaivenYFloteCamara      // Enemigo 4: vaivén adelante/atrás + flote arriba/abajo
    }

    [Header("Estadísticas y vida por tipo de enemigo")]
    [SerializeField] private bool asignarVidaSegunTipo = true;
    [SerializeField] private int vidaEnemigo1Recto = 5;
    [SerializeField] private int vidaEnemigo2Lento = 3;
    [SerializeField] private int vidaEnemigo3Rapido = 5;
    [SerializeField] private int vidaEnemigo4Vaiven = 2;
    [SerializeField] private int vidaMaxima = 3;
    [SerializeField] private float velocidadIzquierda = 0.8f;
    [SerializeField] private int danoAlJugador = 1;

    [Header("Feedback al recibir golpe")]
    [SerializeField] private float duracionFlashGolpe = 0.08f;
    [SerializeField] private Color colorFlashGolpe = new Color(1f, 0.45f, 0.45f, 1f);

    [Header("Control de cantidad en pantalla")]
    [SerializeField] private int maxEnemigosActivosEnPantalla = 4;
    [SerializeField] private float separacionMinimaX = 2.5f;

    [Header("Aparición respecto a la cámara")]
    [SerializeField] private bool alinearAlBordeCamaraAlNacer = true;
    [SerializeField] private float offsetXInicialCamara = 9f;
    [SerializeField] private float margenDestruccionIzquierda = 25f;

    [Header("Patrón de movimiento")]
    [SerializeField] private TipoMovimiento tipoMovimiento = TipoMovimiento.LineaRectaCamara;
    [SerializeField] private float amplitudVertical = 1.1f;
    [SerializeField] private float velocidadVerticalLenta = 1.2f;
    [SerializeField] private float velocidadVerticalRapida = 2.8f;
    [SerializeField] private float amplitudVaivenX = 0.8f;
    [SerializeField] private float frecuenciaVaivenX = 1.6f;

    private int vidaActual;
    private float tiempoVivo;
    private float posicionYInicial;
    private float desplazamientoX;
    private Transform camara;
    private SpriteRenderer spriteRenderer;
    private Color colorOriginal;
    private Coroutine rutinaFlash;

    void Start()
    {
        EnemigoComun[] todos = FindObjectsByType<EnemigoComun>(FindObjectsSortMode.None);
        if (todos.Length > maxEnemigosActivosEnPantalla)
        {
            Destroy(gameObject);
            return;
        }

        if (asignarVidaSegunTipo)
        {
            vidaMaxima = ObtenerVidaPorTipo(tipoMovimiento);
        }

        vidaActual = Mathf.Max(2, vidaMaxima);
        vidaMaxima = vidaActual;
        posicionYInicial = transform.position.y;

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            colorOriginal = spriteRenderer.color;
        }

        if (Camera.main != null)
        {
            camara = Camera.main.transform;
        }

        if (camara != null && alinearAlBordeCamaraAlNacer)
        {
            desplazamientoX = offsetXInicialCamara;
            Vector3 posCandidata = new Vector3(camara.position.x + desplazamientoX, posicionYInicial, transform.position.z);

            // Evita que dos enemigos nazcan pegados en la misma X
            foreach (EnemigoComun otro in todos)
            {
                if (otro == null || otro == this) continue;
                if (Mathf.Abs(otro.transform.position.x - posCandidata.x) < separacionMinimaX)
                {
                    desplazamientoX += separacionMinimaX;
                    posCandidata.x = camara.position.x + desplazamientoX;
                }
            }

            transform.position = posCandidata;
        }
        else if (camara != null)
        {
            desplazamientoX = transform.position.x - camara.position.x;
        }
        else
        {
            desplazamientoX = transform.position.x;
        }
    }

    private int ObtenerVidaPorTipo(TipoMovimiento tipo)
    {
        int vidaElegida = tipo switch
        {
            TipoMovimiento.LineaRectaCamara => vidaEnemigo1Recto,
            TipoMovimiento.SubirBajarLento => vidaEnemigo2Lento,
            TipoMovimiento.SubirBajarRapido => vidaEnemigo3Rapido,
            TipoMovimiento.VaivenYFloteCamara => vidaEnemigo4Vaiven,
            _ => vidaMaxima
        };

        return Mathf.Max(2, vidaElegida);
    }

    void Update()
    {
        tiempoVivo += Time.deltaTime;

        desplazamientoX -= velocidadIzquierda * Time.deltaTime;

        float baseX = (camara != null ? camara.position.x : 0f) + desplazamientoX;
        float nuevaX = baseX;
        float nuevaY = posicionYInicial;

        switch (tipoMovimiento)
        {
            case TipoMovimiento.LineaRectaCamara:
                nuevaY = posicionYInicial;
                break;

            case TipoMovimiento.SubirBajarLento:
                nuevaY = posicionYInicial + Mathf.Sin(tiempoVivo * velocidadVerticalLenta) * amplitudVertical;
                break;

            case TipoMovimiento.SubirBajarRapido:
                nuevaY = posicionYInicial + Mathf.Sin(tiempoVivo * velocidadVerticalRapida) * amplitudVertical;
                break;

            case TipoMovimiento.VaivenYFloteCamara:
                nuevaX = baseX + Mathf.Sin(tiempoVivo * frecuenciaVaivenX) * amplitudVaivenX;
                nuevaY = posicionYInicial + Mathf.Cos(tiempoVivo * velocidadVerticalLenta) * (amplitudVertical * 0.85f);
                break;
        }

        transform.position = new Vector3(nuevaX, nuevaY, transform.position.z);

        if (camara != null && transform.position.x < camara.position.x - margenDestruccionIzquierda)
        {
            Destroy(gameObject);
        }
    }

    public void RecibirDano(int cantidad)
    {
        if (vidaActual <= 0 || cantidad <= 0) return;

        vidaActual -= cantidad;
        if (vidaActual <= 0)
        {
            vidaActual = 0;
            Destroy(gameObject);
            return;
        }

        if (spriteRenderer != null)
        {
            if (rutinaFlash != null)
            {
                StopCoroutine(rutinaFlash);
            }
            rutinaFlash = StartCoroutine(FlashGolpe());
        }
    }

    private IEnumerator FlashGolpe()
    {
        spriteRenderer.color = colorFlashGolpe;
        yield return new WaitForSeconds(duracionFlashGolpe);
        if (spriteRenderer != null)
        {
            spriteRenderer.color = colorOriginal;
        }
        rutinaFlash = null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ControlNaveShootEmUp nave = other.GetComponentInParent<ControlNaveShootEmUp>();
            if (nave != null)
            {
                nave.RecibirDano(danoAlJugador);
            }
        }
    }
}