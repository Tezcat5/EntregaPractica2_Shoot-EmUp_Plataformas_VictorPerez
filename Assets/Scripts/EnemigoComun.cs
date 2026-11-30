using UnityEngine;

public class EnemigoComun : MonoBehaviour
{
    public enum TipoMovimiento
    {
        AvanceIzquierda,
        FlotarSenoidal
    }

    [Header("Estadísticas del enemigo")]
    [SerializeField] private int vidaMaxima = 3;
    [SerializeField] private float velocidadIzquierda = 3.5f;
    [SerializeField] private int danoAlJugador = 1;

    [Header("Patrón de movimiento")]
    [SerializeField] private TipoMovimiento tipoMovimiento = TipoMovimiento.AvanceIzquierda;
    [SerializeField] private float amplitudOnda = 1.2f;
    [SerializeField] private float frecuenciaOnda = 2.5f;

    [Header("Limpieza fuera de pantalla")]
    [SerializeField] private float margenDestruccionIzquierda = 14f;

    private int vidaActual;
    private float tiempoVivo;
    private float posicionYInicial;
    private Transform camara;

    void Start()
    {
        vidaActual = vidaMaxima;
        posicionYInicial = transform.position.y;
        if (Camera.main != null)
        {
            camara = Camera.main.transform;
        }
    }

    void Update()
    {
        tiempoVivo += Time.deltaTime;

        float nuevaX = transform.position.x - velocidadIzquierda * Time.deltaTime;
        float nuevaY = transform.position.y;

        if (tipoMovimiento == TipoMovimiento.FlotarSenoidal)
        {
            nuevaY = posicionYInicial + Mathf.Sin(tiempoVivo * frecuenciaOnda) * amplitudOnda;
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
        if (other.CompareTag("Player") || other.GetComponentInParent<DisparoJugador>() != null)
        {
            // Aquí conectaremos el daño a la vida del jugador y al HUDVidas cuando lo tengas listo
            Debug.Log($"Jugador golpeado por {gameObject.name} (daño: {danoAlJugador})");
        }
    }
}