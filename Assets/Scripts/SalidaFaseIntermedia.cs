using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SalidaFaseIntermedia : MonoBehaviour
{
    [Header("Destino y espera")]
    [SerializeField] private string nombreSiguienteEscena = "FasePlataformas1";
    [SerializeField] private float retrasoSegundos = 1f;

    [Header("Pantalla de carga (opcional)")]
    [SerializeField] private GameObject panelCargaNegra;
    [SerializeField] private string tagJugador = "Player";

    private bool activado;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activado) return;
        if (!other.CompareTag(tagJugador)) return;

        activado = true;
        StartCoroutine(EsperarYCargar());
    }

    private IEnumerator EsperarYCargar()
    {
        if (panelCargaNegra != null)
            panelCargaNegra.SetActive(true);

        yield return new WaitForSecondsRealtime(retrasoSegundos);

        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreSiguienteEscena);
    }
}