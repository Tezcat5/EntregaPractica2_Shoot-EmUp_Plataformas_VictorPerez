using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SonidoBotonUI : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private string sfxAlHacerClic = "BotonClic";
    [SerializeField] private string sfxAlPasarRaton = "BotonHover";

    void Awake()
    {
        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(() =>
            {
                if (GestorAudio.Instancia != null && !string.IsNullOrEmpty(sfxAlHacerClic))
                {
                    GestorAudio.Instancia.ReproducirSFX(sfxAlHacerClic);
                }
            });
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (GestorAudio.Instancia != null && !string.IsNullOrEmpty(sfxAlPasarRaton))
        {
            GestorAudio.Instancia.ReproducirSFX(sfxAlPasarRaton);
        }
    }
}