using UnityEngine;

public class ZonaMuertePlataformas : MonoBehaviour
{
    [Header("Detección del Jugador")]
    [SerializeField] private string tagJugador = "Player";
    [SerializeField] private bool matarEnTrigger = true;
    [SerializeField] private bool matarEnColision = true;

    private bool yaActivada;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!matarEnTrigger || yaActivada || other == null) return;
        EvaluarJugador(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!matarEnColision || yaActivada || collision == null) return;
        EvaluarJugador(collision.gameObject);
    }

    private void EvaluarJugador(GameObject objeto)
    {
        ControladorJugadorPlataformas jugador = objeto.GetComponentInParent<ControladorJugadorPlataformas>();
        if (jugador == null)
        {
            GameObject raiz = objeto.transform.root != null ? objeto.transform.root.gameObject : objeto;
            if (!string.IsNullOrEmpty(tagJugador) && (objeto.CompareTag(tagJugador) || raiz.CompareTag(tagJugador)))
                jugador = raiz.GetComponentInChildren<ControladorJugadorPlataformas>();
        }

        if (jugador == null || jugador.EstaMuerto) return;

        yaActivada = true;
        jugador.QuitarTodasLasVidasYMuerteSonic();
    }
}