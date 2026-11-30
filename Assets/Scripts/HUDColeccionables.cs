using UnityEngine;
using TMPro;

public class HUDColeccionables : MonoBehaviour
{
    [Header("Textos del Cartel")]
    [SerializeField] private TextMeshProUGUI textoPlatanos;
    [SerializeField] private TextMeshProUGUI textoMonedas;

    void Start()
    {
        ActualizarContadores(0, 0);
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
}