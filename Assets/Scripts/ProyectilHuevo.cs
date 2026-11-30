using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ProyectilHuevo : MonoBehaviour
{
    [Header("Movimiento del huevo")]
    [SerializeField] private float velocidad = 3.2f;
    [SerializeField] private int danoAlJugador = 1;
    [SerializeField] private float tiempoVidaMaximo = 8f;

    [Header("Animación de impacto")]
    [SerializeField] private Animator animator;
    [SerializeField] private string triggerGolpear = "Golpear";
    [SerializeField] private float retrasoDestruirTrasGolpe = 0.25f;

    private Vector2 direccion = Vector2.left;
    private bool haGolpeado;

    void Start()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        Destroy(gameObject, tiempoVidaMaximo);
    }

    // Llamado desde AtaquePajaroLanzador pasando la posición del jugador
    public void LanzarHacia(Vector3 posicionObjetivo)
    {
        Vector2 origen = transform.position;
        Vector2 destino = posicionObjetivo;
        Vector2 diff = destino - origen;

        if (diff.sqrMagnitude > 0.0001f)
        {
            direccion = diff.normalized;
        }
        else
        {
            direccion = Vector2.left;
        }

        float angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angulo);
    }

    void Update()
    {
        if (haGolpeado) return;

        transform.position += (Vector3)(direccion * velocidad * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (haGolpeado) return;

        if (other.CompareTag("Player"))
        {
            haGolpeado = true;

            ControlNaveShootEmUp nave = other.GetComponentInParent<ControlNaveShootEmUp>();
            if (nave != null)
            {
                nave.RecibirDano(danoAlJugador);
            }

            ActivarGolpeYDestruir();
        }
        else if (other.GetComponentInParent<DisparoJugador>() != null)
        {
            haGolpeado = true;
            ActivarGolpeYDestruir();
        }
    }

    private void ActivarGolpeYDestruir()
    {
        if (animator != null && !string.IsNullOrEmpty(triggerGolpear))
        {
            animator.SetTrigger(triggerGolpear);
        }

        Destroy(gameObject, retrasoDestruirTrasGolpe);
    }
}