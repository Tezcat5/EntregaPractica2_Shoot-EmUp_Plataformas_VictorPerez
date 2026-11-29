using UnityEngine;
using UnityEngine.SceneManagement;

public class IrSiguientePantallaMenu : MonoBehaviour
{
    [Header("Botón o tecla para continuar")]
    public KeyCode teclaContinuar = KeyCode.Return;
    public KeyCode teclaAlternativa = KeyCode.Space;

    [Header("Siguiente pantalla")]
    public string nombreEscenaSiguiente = "StartNewGame";
    public bool cargarSiExisteEnBuild = false;

    private bool activado;

    private void Update()
    {
        if (activado) return;

        if (Input.GetKeyDown(teclaContinuar) || Input.GetKeyDown(teclaAlternativa))
        {
            Continuar();
        }
    }

    public void Continuar()
    {
        if (activado) return;
        activado = true;

        if (cargarSiExisteEnBuild && !string.IsNullOrEmpty(nombreEscenaSiguiente))
        {
            SceneManager.LoadScene(nombreEscenaSiguiente);
        }
        else
        {
            Debug.Log("Botón/tecla pulsado -> listo para ir a la siguiente pantalla (" + nombreEscenaSiguiente + ")");
        }
    }
}