using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SalidaNivelPlataformas : MonoBehaviour
{
    [Header("Escena de destino (ej. FasePlataformas2)")]
    [SerializeField] private string nombreSiguienteEscena = "FasePlataformas2";

    [Header("Pantalla de carga del barril (arrastra el panel de tu Canvas)")]
    [SerializeField] private GameObject panelCargaBarril;
    [SerializeField] private float tiempoCargaSegundos = 2f;

    [Header("Tag del jugador")]
    [SerializeField] private string tagJugador = "Player";

    private bool saliendo;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (saliendo) return;
        if (!other.CompareTag(tagJugador)) return;

        saliendo = true;
        StartCoroutine(CargarSiguienteEscenaConBarril(other.gameObject));
    }

    private IEnumerator CargarSiguienteEscenaConBarril(GameObject jugador)
    {
        // Opcional: frenar al jugador mientras sale el barril de carga
        Rigidbody2D rb = jugador.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (panelCargaBarril != null)
        {
            panelCargaBarril.SetActive(true);
        }

        yield return new WaitForSecondsRealtime(tiempoCargaSegundos);

        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreSiguienteEscena);
    }
}