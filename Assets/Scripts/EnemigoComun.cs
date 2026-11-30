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

    [Header("Estadísticas del enemigo")]
    [SerializeField] private int vidaMaxima = 3;
    [SerializeField] private float velocidadIzquierda = 0.8f;
    [SerializeField] private int danoAlJugador = 1;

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

    void Start()
    {
        EnemigoComun[] todos = FindObjectsByType<EnemigoComun>(FindObjectsSortMode.None);
        if (todos.Length > maxEnemigosActivosEnPantalla)
        {
            Destroy(gameObject);
            return;
        }

        vidaActual = vidaMaxima;
        posicionYInicial = transform.position.y;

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
        vidaActual -= cantidad;
        if (vidaActual <= 0)
        {
            Destroy(gameObject);
        }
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