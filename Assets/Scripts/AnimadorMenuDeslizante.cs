using System.Collections;
using UnityEngine;

public class AnimadorMenuDeslizante : MonoBehaviour
{
    [Header("Opciones al entrar a la escena")]
    public RectTransform contenedorOpciones;
    public float duracionEntradaOpciones = 0.45f;
    public float offsetDerechaOpciones = 1400f;

    [Header("Panel de Sonido deslizante")]
    public RectTransform panelSonido;
    public float duracionPanelSonido = 0.35f;
    public float offsetDerechaPanel = 1900f;

    private Vector2 posOriginalOpciones;
    private Vector2 posOriginalPanel;
    private Coroutine rutinaPanel;

    void Awake()
    {
        if (contenedorOpciones != null)
        {
            posOriginalOpciones = contenedorOpciones.anchoredPosition;
            contenedorOpciones.anchoredPosition = posOriginalOpciones + Vector2.right * offsetDerechaOpciones;
        }

        if (panelSonido != null)
        {
            posOriginalPanel = panelSonido.anchoredPosition;
            panelSonido.anchoredPosition = posOriginalPanel + Vector2.right * offsetDerechaPanel;
            panelSonido.gameObject.SetActive(false);
        }
    }

    void Start()
    {
        if (contenedorOpciones != null)
        {
            StartCoroutine(MoverRect(contenedorOpciones, contenedorOpciones.anchoredPosition, posOriginalOpciones, duracionEntradaOpciones, false));
        }
    }

    public void MostrarPanelSonido()
    {
        if (panelSonido == null) return;

        if (rutinaPanel != null) StopCoroutine(rutinaPanel);
        panelSonido.gameObject.SetActive(true);
        rutinaPanel = StartCoroutine(MoverRect(panelSonido, panelSonido.anchoredPosition, posOriginalPanel, duracionPanelSonido, false));
    }

    public void OcultarPanelSonido()
    {
        if (panelSonido == null) return;

        if (rutinaPanel != null) StopCoroutine(rutinaPanel);
        Vector2 destinoFuera = posOriginalPanel + Vector2.right * offsetDerechaPanel;
        rutinaPanel = StartCoroutine(MoverRect(panelSonido, panelSonido.anchoredPosition, destinoFuera, duracionPanelSonido, true));
    }

    private IEnumerator MoverRect(RectTransform objetivo, Vector2 desde, Vector2 hasta, float duracion, bool desactivarAlTerminar)
    {
        float tiempo = 0f;
        objetivo.anchoredPosition = desde;

        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(tiempo / duracion);
            float suavizado = 1f - Mathf.Pow(1f - t, 3f);
            objetivo.anchoredPosition = Vector2.Lerp(desde, hasta, suavizado);
            yield return null;
        }

        objetivo.anchoredPosition = hasta;
        if (desactivarAlTerminar)
        {
            objetivo.gameObject.SetActive(false);
        }
    }
}