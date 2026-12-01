using UnityEngine;
using TMPro;

public class HUDColeccionables : MonoBehaviour
{
    public static int PlatanosAcumulados =>
        GameManager.Instancia != null ? GameManager.Instancia.PlatanosActuales : 0;

    public static int MonedasAcumuladas =>
        GameManager.Instancia != null ? GameManager.Instancia.MonedasActuales : 0;

    [Header("Textos del Cartel")]
    [SerializeField] private TextMeshProUGUI textoPlatanos;
    [SerializeField] private TextMeshProUGUI textoMonedas;

    void Start()
    {
        int platanosIniciales = GameManager.Instancia != null ? GameManager.Instancia.PlatanosActuales : 0;
        int monedasIniciales = GameManager.Instancia != null ? GameManager.Instancia.MonedasActuales : 0;
        ActualizarContadores(platanosIniciales, monedasIniciales);
    }

    public void ActualizarContadores(int platanos, int monedas)
    {
        if (textoPlatanos != null)
        {
            textoPlatanos.text = platanos.ToString();
        }

        if (textoMonedas != null)
        {
            textoMonedas.text = monedas.ToString();
        }
    }

    public static void ConfirmarYAvanzarAFaseSiguiente()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.ConfirmarYAvanzarAFaseSiguiente();
    }

    public static void RestaurarAlInicioDeFaseActual()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.RestaurarAlInicioDeFaseActual();
    }

    public static void ReiniciarDesdeCero()
    {
        if (GameManager.Instancia != null)
            GameManager.Instancia.ReiniciarDesdeCero();
    }
}