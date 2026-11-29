using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorMenuPrincipal : MonoBehaviour
{
    [Header("Escena de Selección")]
    public string nombreEscenaSeleccion = "MenuSeleccion";

    [Header("Controles para empezar")]
    public bool permitirTeclaInicio = true;
    public bool permitirClicEnPantalla = true;

    void Update()
    {
        bool pulsoTecla = permitirTeclaInicio && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space));
        bool pulsoClic = permitirClicEnPantalla && Input.GetMouseButtonDown(0);

        if (pulsoTecla || pulsoClic)
        {
            IrAMenuSeleccion();
        }
    }

    public void IrAMenuSeleccion()
    {
        if (!string.IsNullOrEmpty(nombreEscenaSeleccion))
        {
            SceneManager.LoadScene(nombreEscenaSeleccion);
        }
    }
}