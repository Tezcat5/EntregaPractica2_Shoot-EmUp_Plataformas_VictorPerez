using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class VidaExtraFlotante : MonoBehaviour
{
    [Header("Curación")]
    [SerializeField] private int cantidadVidas = 1;

    [Header("Movimiento y flote")]
    [SerializeField] private float velocidadHorizontal = 0.25f;
    [SerializeField] private float amplitudFloteY = 0.35f;
    [SerializeField] private float frecuenciaFloteY = 1.4f;
    [SerializeField] private float margenDestruccionIzquierda = 25f;

    private float posicionYBase;
    private float tiempoVivo;
    private Transform camara;

    void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    void Start()
    {
        posicionYBase = transform.position.y;
        if (Camera.main != null)
        {
            camara = Camera.main.transform;
        }
    }

    void Update()
    {
        tiempoVivo += Time.deltaTime;

        float nuevaX = transform.position.x - velocidadHorizontal * Time.deltaTime;
        float nuevaY = posicionYBase + Mathf.Sin(tiempoVivo * frecuenciaFloteY) * amplitudFloteY;

        transform.position = new Vector3(nuevaX, nuevaY, transform.position.z);

        if (camara != null && transform.position.x < camara.position.x - margenDestruccionIzquierda)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        ControlNaveShootEmUp nave = other.GetComponentInParent<ControlNaveShootEmUp>();
        if (nave == null) return;

        bool curado = nave.CurarVida(cantidadVidas);
        if (curado)
        {
            Destroy(gameObject);
        }
    }
}