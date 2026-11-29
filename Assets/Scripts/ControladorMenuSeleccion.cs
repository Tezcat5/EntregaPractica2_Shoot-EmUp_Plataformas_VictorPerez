using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorMenuSeleccion : MonoBehaviour
{
    [Header("Escena de Aventura")]
    public string nombreEscenaAventura = "Nivel1";

    [Header("Panel de Sonido")]
    public GameObject panelSonido;

    public void PulsarAventura()
    {
        if (!string.IsNullOrEmpty(nombreEscenaAventura))
        {
            SceneManager.LoadScene(nombreEscenaAventura);
        }
    }

    public void AbrirSonido()
    {
        if (panelSonido != null)
        {
            panelSonido.SetActive(true);
        }
    }

    public void CerrarSonido()
    {
        if (panelSonido != null)
        {
            panelSonido.SetActive(false);
        }
    }

    public void PulsarSalir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}