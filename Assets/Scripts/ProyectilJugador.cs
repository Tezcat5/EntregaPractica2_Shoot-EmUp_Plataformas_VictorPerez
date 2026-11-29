using UnityEngine;

public class ProyectilJugador : MonoBehaviour
{
    [SerializeField] private float velocidad = 16f;
    [SerializeField] private float tiempoVida = 3f;
    [SerializeField] private int dano = 1;
    [SerializeField] private bool atraviesaEnemigos = false;
    [SerializeField] private float cargaEspecialAlMatar = 25f;

    private DisparoJugador disparoOrigen;

    public int Dano => dano;

    public void Configurar(float nuevaVelocidad, int nuevoDano, bool perfora, DisparoJugador origen, float cargaAlMatar)
    {
        velocidad = nuevaVelocidad;
        dano = nuevoDano;
        atraviesaEnemigos = perfora;
        disparoOrigen = origen;
        cargaEspecialAlMatar = cargaAlMatar;
    }

    void Start()
    {
        Destroy(gameObject, tiempoVida);
    }

    void Update()
    {
        transform.position += Vector3.right * velocidad * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemigo"))
        {
            // Cuando añadamos vida a los enemigos, restaremos `dano` y sumaremos carga al morir
            if (disparoOrigen != null && cargaEspecialAlMatar > 0f)
            {
                disparoOrigen.SumarCargaEspecial(cargaEspecialAlMatar);
            }

            Destroy(other.gameObject);

            if (!atraviesaEnemigos)
            {
                Destroy(gameObject);
            }
        }
    }
}