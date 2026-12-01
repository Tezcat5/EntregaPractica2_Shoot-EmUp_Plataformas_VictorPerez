using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    [Header("Límites de coleccionables")]
    [SerializeField] private int maxPlatanos = 100;
    [SerializeField] private int maxMonedas = 10;

    public int PlatanosActuales { get; private set; }
    public int MonedasActuales { get; private set; }

    private int platanosBaseFase;
    private int monedasBaseFase;
    private HUDColeccionables hudActual;

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        hudActual = FindFirstObjectByType<HUDColeccionables>();
        RefrescarHUD();
    }

    public void SumarPlatano(int cantidad = 1)
    {
        PlatanosActuales = Mathf.Clamp(PlatanosActuales + cantidad, 0, maxPlatanos);
        RefrescarHUD();
    }

    public void SumarMoneda(int cantidad = 1)
    {
        MonedasActuales = Mathf.Clamp(MonedasActuales + cantidad, 0, maxMonedas);
        RefrescarHUD();
    }

    /// <summary>
    /// Consolida lo conseguido al superar una fase para que sea la base de la siguiente.
    /// </summary>
    public void ConfirmarYAvanzarAFaseSiguiente()
    {
        platanosBaseFase = PlatanosActuales;
        monedasBaseFase = MonedasActuales;
        RefrescarHUD();
    }

    /// <summary>
    /// Vuelve a los coleccionables con los que empezó la fase actual (al pulsar Continuar tras morir).
    /// </summary>
    public void RestaurarAlInicioDeFaseActual()
    {
        PlatanosActuales = platanosBaseFase;
        MonedasActuales = monedasBaseFase;
        RefrescarHUD();
    }

    /// <summary>
    /// Reinicia todo a 0 (al pulsar Empezar desde cero o Salir al menú).
    /// </summary>
    public void ReiniciarDesdeCero()
    {
        platanosBaseFase = 0;
        monedasBaseFase = 0;
        PlatanosActuales = 0;
        MonedasActuales = 0;
        RefrescarHUD();
    }

    private void RefrescarHUD()
    {
        if (hudActual == null)
        {
            hudActual = FindFirstObjectByType<HUDColeccionables>();
        }

        if (hudActual != null)
        {
            hudActual.ActualizarContadores(PlatanosActuales, MonedasActuales);
        }
    }
}