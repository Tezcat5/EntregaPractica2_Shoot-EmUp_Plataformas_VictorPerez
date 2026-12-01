using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GestorSecuenciaGameOver : MonoBehaviour
{
    public static GestorSecuenciaGameOver Instancia { get; private set; }

    [Header("UI de Has Perdido / Game Over")]
    [SerializeField] private GameObject panelHasPerdido;
    [SerializeField] private RectTransform rectTransformLetras;
    [SerializeField] private float esperaAntesDeMostrarPanel = 1.0f;
    [SerializeField] private float retrasoEntradaLetras = 0.35f;
    [SerializeField] private float duracionDeslizarIzquierda = 0.45f;
    [SerializeField] private float margenIzquierdaFuera = 700f;

    [Header("Menú tras llegar las letras al centro")]
    [SerializeField] private GameObject panelMenuDecisiones;
    [SerializeField] private float esperaTrasLlegarAlCentro = 3.5f;

    [Header("Botones opcionales (se reconectan solos al cargar escena)")]
    [SerializeField] private Button botonEmpezar;
    [SerializeField] private Button botonContinuar;
    [SerializeField] private Button botonSalir;

    [Header("Escenas de destino para los botones")]
    [SerializeField] private string escenaFase1ShootEmUp = "FaseEspacial1";
    [SerializeField] private string escenaMenuInicio = "MenuInicio";

    public static string UltimaEscenaJugada { get; private set; }
    public static bool TieneCheckpointGuardado { get; private set; }
    public static string EscenaCheckpoint { get; private set; }
    public static Vector3 PosicionCheckpoint { get; private set; }

    private bool secuenciaIniciada;
    private bool cargandoEscena;
    private Vector2 posicionFinalLetras;
    private bool posicionGuardada;
    private MovimientoCamaraInfinito camaraScrollActual;
    private Coroutine rutinaGameOverActual;

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            if (panelHasPerdido != null) Instancia.panelHasPerdido = panelHasPerdido;
            if (rectTransformLetras != null)
            {
                Instancia.rectTransformLetras = rectTransformLetras;
                Instancia.posicionFinalLetras = rectTransformLetras.anchoredPosition;
                Instancia.posicionGuardada = true;
            }
            if (panelMenuDecisiones != null) Instancia.panelMenuDecisiones = panelMenuDecisiones;
            if (botonEmpezar != null) Instancia.botonEmpezar = botonEmpezar;
            if (botonContinuar != null) Instancia.botonContinuar = botonContinuar;
            if (botonSalir != null) Instancia.botonSalir = botonSalir;

            if (!string.IsNullOrEmpty(escenaFase1ShootEmUp))
                Instancia.escenaFase1ShootEmUp = escenaFase1ShootEmUp;
            if (!string.IsNullOrEmpty(escenaMenuInicio))
                Instancia.escenaMenuInicio = escenaMenuInicio;

            Instancia.PrepararPanelesOcultos();
            Instancia.ReconectarBotones();

            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);

        if (rectTransformLetras != null && !posicionGuardada)
        {
            posicionFinalLetras = rectTransformLetras.anchoredPosition;
            posicionGuardada = true;
        }

        PrepararPanelesOcultos();
        ReconectarBotones();
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
    }

    public void RegistrarCheckpoint(Vector3 posicion)
    {
        TieneCheckpointGuardado = true;
        EscenaCheckpoint = SceneManager.GetActiveScene().name;
        PosicionCheckpoint = posicion;
    }

    public void LimpiarCheckpoint()
    {
        TieneCheckpointGuardado = false;
        EscenaCheckpoint = null;
    }

    private void PrepararPanelesOcultos()
    {
        if (panelHasPerdido != null)
        {
            HabilitarCanvasGroupSiExiste(panelHasPerdido, true);
            panelHasPerdido.SetActive(false);
        }

        if (panelMenuDecisiones != null)
        {
            HabilitarCanvasGroupSiExiste(panelMenuDecisiones, true);
            panelMenuDecisiones.SetActive(false);
        }
    }

    private void HabilitarCanvasGroupSiExiste(GameObject objetivo, bool interactuable)
    {
        CanvasGroup cg = objetivo.GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 1f;
            cg.interactable = interactuable;
            cg.blocksRaycasts = interactuable;
        }
    }

    private void ReconectarBotones()
    {
        if (botonEmpezar != null)
        {
            botonEmpezar.interactable = true;
            botonEmpezar.onClick.RemoveListener(BotonEmpezarDesdeElPrincipio);
            botonEmpezar.onClick.AddListener(BotonEmpezarDesdeElPrincipio);
        }

        if (botonContinuar != null)
        {
            botonContinuar.interactable = true;
            botonContinuar.onClick.RemoveListener(BotonContinuarLaFase);
            botonContinuar.onClick.AddListener(BotonContinuarLaFase);
        }

        if (botonSalir != null)
        {
            botonSalir.interactable = true;
            botonSalir.onClick.RemoveListener(BotonSalir);
            botonSalir.onClick.AddListener(BotonSalir);
        }
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        Time.timeScale = 1f;
        cargandoEscena = false;
        secuenciaIniciada = false;

        if (rutinaGameOverActual != null)
        {
            StopCoroutine(rutinaGameOverActual);
            rutinaGameOverActual = null;
        }

        camaraScrollActual = FindFirstObjectByType<MovimientoCamaraInfinito>();
        if (camaraScrollActual != null)
        {
            camaraScrollActual.enabled = true;
        }

        if (rectTransformLetras != null && posicionGuardada)
        {
            rectTransformLetras.anchoredPosition = posicionFinalLetras;
        }

        PrepararPanelesOcultos();
        ReconectarBotones();

        if (TieneCheckpointGuardado && EscenaCheckpoint == escena.name)
        {
            GameObject jugador = GameObject.FindGameObjectWithTag("Player");
            if (jugador != null)
            {
                jugador.transform.position = PosicionCheckpoint;
            }
        }
    }

    public void IniciarSecuenciaGameOver()
    {
        if (secuenciaIniciada || cargandoEscena) return;
        secuenciaIniciada = true;

        Time.timeScale = 1f;
        UltimaEscenaJugada = SceneManager.GetActiveScene().name;

        camaraScrollActual = FindFirstObjectByType<MovimientoCamaraInfinito>();
        if (camaraScrollActual != null)
        {
            camaraScrollActual.enabled = false;
        }

        if (rutinaGameOverActual != null)
        {
            StopCoroutine(rutinaGameOverActual);
        }
        rutinaGameOverActual = StartCoroutine(RutinaGameOver());
    }

    private IEnumerator RutinaGameOver()
    {
        yield return new WaitForSecondsRealtime(esperaAntesDeMostrarPanel);

        if (rectTransformLetras != null)
        {
            if (!posicionGuardada)
            {
                posicionFinalLetras = rectTransformLetras.anchoredPosition;
                posicionGuardada = true;
            }
            rectTransformLetras.anchoredPosition = posicionFinalLetras + Vector2.left * margenIzquierdaFuera;
            rectTransformLetras.gameObject.SetActive(false);
        }

        if (panelMenuDecisiones != null)
        {
            HabilitarCanvasGroupSiExiste(panelMenuDecisiones, true);
            panelMenuDecisiones.SetActive(false);
        }

        if (panelHasPerdido != null)
        {
            HabilitarCanvasGroupSiExiste(panelHasPerdido, true);
            panelHasPerdido.SetActive(true);
        }

        yield return new WaitForSecondsRealtime(retrasoEntradaLetras);

        if (rectTransformLetras != null)
        {
            rectTransformLetras.gameObject.SetActive(true);
            yield return StartCoroutine(DeslizarDesdeIzquierda());
        }

        yield return new WaitForSecondsRealtime(esperaTrasLlegarAlCentro);

        if (panelMenuDecisiones != null)
        {
            HabilitarCanvasGroupSiExiste(panelMenuDecisiones, true);
            panelMenuDecisiones.SetActive(true);
        }

        ReconectarBotones();
        rutinaGameOverActual = null;
    }

    private IEnumerator DeslizarDesdeIzquierda()
    {
        Vector2 inicio = posicionFinalLetras + Vector2.left * margenIzquierdaFuera;
        Vector2 fin = posicionFinalLetras;
        float tiempo = 0f;

        rectTransformLetras.anchoredPosition = inicio;

        while (tiempo < duracionDeslizarIzquierda)
        {
            tiempo += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(tiempo / duracionDeslizarIzquierda);
            float suave = 1f - Mathf.Pow(1f - t, 3f);
            rectTransformLetras.anchoredPosition = Vector2.LerpUnclamped(inicio, fin, suave);
            yield return null;
        }

        rectTransformLetras.anchoredPosition = fin;
    }

    // --- Botones del menú ---

    public void BotonEmpezarDesdeElPrincipio()
    {
        if (cargandoEscena) return;
        cargandoEscena = true;
        Time.timeScale = 1f;
        LimpiarCheckpoint();
        UltimaEscenaJugada = null;
        HUDColeccionables.ReiniciarDesdeCero();

        if (!string.IsNullOrEmpty(escenaFase1ShootEmUp))
        {
            SceneManager.LoadScene(escenaFase1ShootEmUp);
        }
        else
        {
            cargandoEscena = false;
            Debug.LogWarning("GestorSecuenciaGameOver: falta asignar 'escenaFase1ShootEmUp'.");
        }
    }

    public void BotonContinuarLaFase()
    {
        if (cargandoEscena) return;
        cargandoEscena = true;
        Time.timeScale = 1f;
        HUDColeccionables.RestaurarAlInicioDeFaseActual();

        string destino = !string.IsNullOrEmpty(UltimaEscenaJugada)
            ? UltimaEscenaJugada
            : SceneManager.GetActiveScene().name;

        if (!string.IsNullOrEmpty(destino))
        {
            SceneManager.LoadScene(destino);
        }
        else
        {
            cargandoEscena = false;
            Debug.LogWarning("GestorSecuenciaGameOver: no hay escena de destino para Continuar.");
        }
    }

    public void BotonSalir()
    {
        if (cargandoEscena) return;
        cargandoEscena = true;
        Time.timeScale = 1f;
        LimpiarCheckpoint();
        HUDColeccionables.ReiniciarDesdeCero();

        if (!string.IsNullOrEmpty(escenaMenuInicio))
        {
            SceneManager.LoadScene(escenaMenuInicio);
        }
        else
        {
            cargandoEscena = false;
            Debug.LogWarning("GestorSecuenciaGameOver: falta asignar 'escenaMenuInicio'.");
        }
    }
}