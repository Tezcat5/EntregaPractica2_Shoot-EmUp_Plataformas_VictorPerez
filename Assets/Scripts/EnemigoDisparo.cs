using UnityEngine;

public class EnemigoDisparo : MonoBehaviour
{
    [SerializeField] private float velocidadMovimiento = 3f;
    [SerializeField] private int vidaMaxima = 3;
    [SerializeField] private GameObject proyectilEnemigoPrefab;
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private float velocidadBala = 8f;
    [SerializeField] private float intervaloDisparo = 1.5f;

    private int vidaActual;
    private float temporizador = 0f;

    void Start()
    {
        vidaActual = vidaMaxima;
    }

    void Update()
    {
        transform.Translate(Vector3.left * velocidadMovimiento * Time.deltaTime);

        temporizador += Time.deltaTime;
        if (temporizador >= intervaloDisparo)
        {
            Disparar();
            temporizador = 0f;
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

    void Disparar()
    {
        if (proyectilEnemigoPrefab != null && puntoDisparo != null)
        {
            GameObject bala = Instantiate(proyectilEnemigoPrefab, puntoDisparo.position, Quaternion.identity);
            Rigidbody2D rb = bala.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(-velocidadBala, 0f);
            }
        }
    }
}