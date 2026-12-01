using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Checkpoint2D : MonoBehaviour
{
    [Header("Ajustes del checkpoint")]
    [SerializeField] private Transform puntoAparicion;
    [SerializeField] private bool activarSoloUnaVez = false;

    private bool activado;

    void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (activarSoloUnaVez && activado) return;

        activado = true;
        Vector3 pos = puntoAparicion != null ? puntoAparicion.position : transform.position;

        if (GestorSecuenciaGameOver.Instancia != null)
        {
            GestorSecuenciaGameOver.Instancia.RegistrarCheckpoint(pos);
        }
    }
}