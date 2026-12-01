using UnityEngine;

public class ZonaMuertePlataformas : MonoBehaviour
{
    [Header("Tag del jugador")]
    [SerializeField] private string tagJugador = "Player";

    private bool activado;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activado) return;
        if (!other.CompareTag(tagJugador)) return;

        activado = true;

        // Buscamos el componente de vidas/salud que ya usas en el jugador o GameManager
        // Si tu script de vidas tiene un método para quitar vida o matar directamente, lo llamamos aquí:
        other.SendMessage("MatarInstantaneamente", SendMessageOptions.DontRequireReceiver);
        other.SendMessage("PerderTodasLasVidas", SendMessageOptions.DontRequireReceiver);
    }
}