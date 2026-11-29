using UnityEngine;
using UnityEngine.UI;

public class ControlVolumenGeneral : MonoBehaviour
{
    public Slider sliderVolumen;
    private const string CLAVE_VOLUMEN = "VolumenGeneral";

    void Start()
    {
        float volumenGuardado = PlayerPrefs.GetFloat(CLAVE_VOLUMEN, 1f);
        AudioListener.volume = volumenGuardado;

        if (sliderVolumen != null)
        {
            sliderVolumen.minValue = 0f;
            sliderVolumen.maxValue = 1f;
            sliderVolumen.value = volumenGuardado;
            sliderVolumen.onValueChanged.AddListener(CambiarVolumen);
        }
    }

    public void CambiarVolumen(float nuevoValor)
    {
        AudioListener.volume = nuevoValor;
        PlayerPrefs.SetFloat(CLAVE_VOLUMEN, nuevoValor);
        PlayerPrefs.Save();
    }
}