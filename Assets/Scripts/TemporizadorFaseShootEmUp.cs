using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TemporizadorFaseShootEmUp : MonoBehaviour
{
    [Header("Duración de la fase (1:30 = 90s)")]
    [SerializeField] private float duracionFaseSegundos = 90f;
    [SerializeField] private bool iniciarAlHabilitarse = false;

    [Header("Secuencia de salida al terminar la fase")]
    [SerializeField] private bool ejecutarSalidaPorDerecha = true;
    [SerializeField] private float velocidadSalidaJugador = 11f;
    [SerializeField] private float margenExtraFueraCamara = 2.0f;
    [SerializeField] private float esperaTrasSalirDeCamara = 1.0f;

    [Header("Siguiente escena")]
    [SerializeField] private bool cambiarEscenaAlTerminar = true;
    [SerializeField] private string nombreSiguienteEscena = "FaseEspacial2";

    [Header("Referencias")]
    [SerializeField] private Camera camaraPrincipal;
    [SerializeField] private MovimientoCamaraInfinito camaraScroll;
    [SerializeField] private ControlNaveShootEmUp naveJugador;

    public float TiempoTranscurrido { get; private set; }
    public float TiempoRestante => Mathf.Max(0f, duracionFaseSegundos - TiempoTranscurrido);
    public bool TiempoCompletado { get; private set; }
    public bool EstaActivo => temporizadorActivo;

    public event Action OnTiempoFaseCompletado;

    private bool temporizadorActivo;

    void Start()
    {
        if (camaraPrincipal == null)
        {
            camaraPrincipal = Camera.main;
        }

        if (camaraScroll == null && camaraPrincipal != null)
        {
            camaraScroll = camaraPrincipal.GetComponent<MovimientoCamaraInfinito>();
        }

        if (naveJugador == null)
        {
            naveJugador = FindFirstObjectByType<ControlNaveShootEmUp>();
        }

        TiempoTranscurrido = 0f;
        TiempoCompletado = false;
    }

    void OnEnable()
    {
        if (iniciarAlHabilitarse && !TiempoCompletado)
        {
            temporizadorActivo = true;
        }
    }

    public void IniciarTemporizador()
    {
        TiempoTranscurrido = 0f;
        TiempoCompletado = false;
        temporizadorActivo = true;
    }

    void Update()
    {
        if (!temporizadorActivo || TiempoCompletado) return;
        if (naveJugador != null && naveJugador.EstaMuerta) return;

        TiempoTranscurrido += Time.deltaTime;

        if (TiempoTranscurrido >= duracionFaseSegundos)
        {
            TiempoTranscurrido = duracionFaseSegundos;
            TiempoCompletado = true;
            temporizadorActivo = false;

            OnTiempoFaseCompletado?.Invoke();

            if (ejecutarSalidaPorDerecha)
            {
                StartCoroutine(RutinaSalidaYCambioFase());
            }
            else if (cambiarEscenaAlTerminar && !string.IsNullOrEmpty(nombreSiguienteEscena))
            {
                HUDColeccionables.ConfirmarYAvanzarAFaseSiguiente();
                SceneManager.LoadScene(nombreSiguienteEscena);
            }
        }
    }

    private IEnumerator RutinaSalidaYCambioFase()
    {
        // 1. Parar la cámara
        if (camaraScroll != null)
        {
            camaraScroll.enabled = false;
        }

        // 2. Bloquear el control normal del jugador para que pueda salirse de pantalla
        if (naveJugador != null)
        {
            naveJugador.ControlBloqueado = true;

            if (camaraPrincipal == null)
            {
                camaraPrincipal = Camera.main;
            }

            float limiteDerechoSalida = float.MaxValue;
            if (camaraPrincipal != null)
            {
                float zDist = Mathf.Abs(camaraPrincipal.transform.position.z - naveJugador.transform.position.z);
                Vector3 bordeDer = camaraPrincipal.ViewportToWorldPoint(new Vector3(1f, 0.5f, zDist));
                limiteDerechoSalida = bordeDer.x + margenExtraFueraCamara;
            }

            // 3. Mover el jugador hacia adelante (+X) hasta salirse de la vista de la cámara
            while (naveJugador != null && !naveJugador.EstaMuerta && naveJugador.transform.position.x < limiteDerechoSalida)
            {
                naveJugador.transform.position += Vector3.right * (velocidadSalidaJugador * Time.deltaTime);
                yield return null;
            }
        }

        if (naveJugador != null && naveJugador.EstaMuerta) yield break;

        // 4. Esperar 1 segundo tras salir de cámara y cargar FaseEspacial2
        yield return new WaitForSeconds(esperaTrasSalirDeCamara);

        if (cambiarEscenaAlTerminar && !string.IsNullOrEmpty(nombreSiguienteEscena))
        {
            if (GestorSecuenciaGameOver.Instancia != null)
            {
                GestorSecuenciaGameOver.Instancia.LimpiarCheckpoint();
            }
            HUDColeccionables.ConfirmarYAvanzarAFaseSiguiente();
            SceneManager.LoadScene(nombreSiguienteEscena);
        }
    }
}