using UnityEngine;
using UnityEngine.UI;

public class HUDVidasPlataformas : MonoBehaviour
{
    [Header("Corazones en orden (de izquierda a derecha)")]
    [SerializeField] private Image[] corazones;

    [Header("Sprites de vida")]
    [SerializeField] private Sprite corazonRojo;
    [SerializeField] private Sprite corazonGris;

    public void ActualizarVidas(int vidasActuales)
    {
        if (corazones == null) return;

        for (int i = 0; i < corazones.Length; i++)
        {
            if (corazones[i] == null) continue;

            bool tieneEstaVida = i < vidasActuales;
            corazones[i].sprite = tieneEstaVida ? corazonRojo : corazonGris;
        }
    }
}