using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class DisparoJugador : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private Camera camaraPrincipal;
    [SerializeField] private ControlNaveShootEmUp controlNave;

    [Header("Disparo 1: Bolita de fuego (Recto - Espacio)")]
    [SerializeField] private GameObject prefabDisparoLigero;
    [SerializeField] private float velocidadLigero = 16f;
    [SerializeField] private float cadenciaLigero = 0.25f;
    [SerializeField] private int danoLigero = 1;
    [SerializeField] private float cargaPorImpactoLigero = 10f;
    [SerializeField] private string sfxDisparoLigero = "bolafuego1";

    [Header("Disparo 2: Bomba (Tecla Q - Mecha + Gravedad + Área)")]
    [SerializeField] private GameObject prefabDisparoPesado;
    [SerializeField] private float velocidadPesado = 9f;
    [SerializeField] private float cadenciaPesado = 4f;
    [SerializeField] private float tiempoMechaBomba = 2.5f;
    [SerializeField] private int danoPesado = 3;
    [SerializeField] private float cargaPorImpactoBomba = 20f;
    [SerializeField] private float gravedadBomba = 0.7f;
    [SerializeField] private float radioAreaBomba = 2.2f;
    [SerializeField] private LayerMask capaEnemigos;
    [SerializeField] private string sfxBomba = "Bomba_0";

    [Header("Ataque Especial: Diddy Kong (Tecla E - Rebote 5s)")]
    [SerializeField] private GameObject prefabAtaqueEspecial;
    [SerializeField] private float duracionReboteDiddy = 5f;
    [SerializeField] private float velocidadReboteDiddy = 22f;
    [SerializeField] private bool volverALaNaveAlTerminar = true;
    [SerializeField] private int danoEspecial = 8;
    [SerializeField] private bool especialAtraviesaEnemigos = true;
    [SerializeField] private float cargaMaxima = 100f;
    [SerializeField] private string sfxEspecialDiddy = "diddy-kong1";

    public event Action OnDisparoLigeroEjecutado;
    public event Action OnBombaEjecutada;
    public event Action OnEspecialEjecutado;

    public float CargaActual { get; private set; }
    public float CargaMaxima => cargaMaxima;
    public float PorcentajeCargaEspecial => cargaMaxima > 0 ? CargaActual / cargaMaxima : 0f;
    public bool DiddyActivoEnPantalla => diddyActivosEnPantalla > 0;
    public bool EspecialListo => CargaActual >= cargaMaxima && !DiddyActivoEnPantalla;

    public float TiempoRestanteBomba => Mathf.Max(0f, siguienteDisparoPesado - Time.time);
    public float CadenciaBomba => cadenciaPesado;
    public bool BombaLista => Time.time >= siguienteDisparoPesado;
    public float PorcentajeCargaBomba => cadenciaPesado > 0f
        ? Mathf.Clamp01(1f - (TiempoRestanteBomba / cadenciaPesado))
        : 1f;

    private float siguienteDisparoLigero;
    private float siguienteDisparoPesado;
    private int diddyActivosEnPantalla;

    void Awake()
    {
        if (controlNave == null)
        {
            controlNave = GetComponentInParent<ControlNaveShootEmUp>();
        }
        if (controlNave == null)
        {
            controlNave = GetComponent<ControlNaveShootEmUp>();
        }
    }

    void Start()
    {
        if (camaraPrincipal == null)
        {
            camaraPrincipal = Camera.main;
        }

        if (controlNave == null)
        {
            controlNave = FindFirstObjectByType<ControlNaveShootEmUp>();
        }
    }

    public void RegistrarDiddyEnPantalla()
    {
        diddyActivosEnPantalla++;
    }

    public void LiberarDiddyDePantalla()
    {
        diddyActivosEnPantalla = Mathf.Max(0, diddyActivosEnPantalla - 1);
    }

    private bool NaveBloqueadaOMuerta()
    {
        if (controlNave == null)
        {
            controlNave = GetComponentInParent<ControlNaveShootEmUp>();
            if (controlNave == null)
            {
                controlNave = FindFirstObjectByType<ControlNaveShootEmUp>();
            }
        }

        if (controlNave != null && (controlNave.EstaMuerta || controlNave.ControlBloqueado || !controlNave.enabled))
        {
            return true;
        }

        return false;
    }

    void Update()
    {
        if (NaveBloqueadaOMuerta()) return;

        // 1. Bolita de fuego (Espacio o Clic Izquierdo)
        if (PulsandoDisparoLigero() && Time.time >= siguienteDisparoLigero)
        {
            siguienteDisparoLigero = Time.time + cadenciaLigero;
            LanzarDisparo(
                prefabDisparoLigero,
                ProyectilJugador.TipoProyectil.Recto,
                velocidadLigero,
                danoLigero,
                false,
                cargaPorImpactoLigero,
                sfxDisparoLigero
            );
            OnDisparoLigeroEjecutado?.Invoke();
        }

        // 2. Bomba (Tecla Q o Clic Derecho) - Solo si está lista
        if (PulsandoDisparoPesado() && BombaLista)
        {
            siguienteDisparoPesado = Time.time + cadenciaPesado;
            LanzarDisparo(
                prefabDisparoPesado,
                ProyectilJugador.TipoProyectil.BombaArea,
                velocidadPesado,
                danoPesado,
                false,
                cargaPorImpactoBomba,
                sfxBomba
            );
            OnBombaEjecutada?.Invoke();
        }

        // 3. Diddy Kong Especial (Tecla E) - Solo si está cargado y NO hay ningún Diddy en pantalla
        if (PulsandoAtaqueEspecial() && EspecialListo)
        {
            CargaActual = 0f;
            LanzarDisparo(
                prefabAtaqueEspecial,
                ProyectilJugador.TipoProyectil.DiddyRebotePantalla,
                velocidadReboteDiddy,
                danoEspecial,
                especialAtraviesaEnemigos,
                0f,
                sfxEspecialDiddy
            );
            OnEspecialEjecutado?.Invoke();
        }
    }

    public void SumarCargaEspecial(float cantidad)
    {
        if (NaveBloqueadaOMuerta()) return;
        CargaActual = Mathf.Clamp(CargaActual + cantidad, 0f, cargaMaxima);
    }

    private void LanzarDisparo(
        GameObject prefab,
        ProyectilJugador.TipoProyectil tipo,
        float vel,
        int dano,
        bool perfora,
        float cargaAlImpactar,
        string nombreSFX)
    {
        if (NaveBloqueadaOMuerta() || prefab == null) return;
        if (tipo == ProyectilJugador.TipoProyectil.DiddyRebotePantalla && DiddyActivoEnPantalla) return;

        if (!string.IsNullOrWhiteSpace(nombreSFX) && GestorAudio.Instancia != null)
        {
            GestorAudio.Instancia.ReproducirSFX(nombreSFX);
        }

        Vector3 origen = puntoDisparo != null ? puntoDisparo.position : transform.position;
        GameObject obj = Instantiate(prefab, origen, Quaternion.identity);

        ProyectilJugador proyectil = obj.GetComponent<ProyectilJugador>();
        if (proyectil != null)
        {
            proyectil.Configurar(
                tipo,
                vel,
                dano,
                perfora,
                this,
                transform,
                camaraPrincipal,
                cargaAlImpactar,
                tiempoMechaBomba,
                gravedadBomba,
                radioAreaBomba,
                capaEnemigos,
                duracionReboteDiddy,
                velocidadReboteDiddy,
                volverALaNaveAlTerminar
            );
        }
    }

    private bool PulsandoDisparoLigero()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed) return true;
        if (Mouse.current != null && Mouse.current.leftButton.isPressed) return true;
        return Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0);
    }

    private bool PulsandoDisparoPesado()
    {
        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame) return true;
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame) return true;
        return Input.GetKeyDown(KeyCode.Q) || Input.GetMouseButtonDown(1);
    }

    private bool PulsandoAtaqueEspecial()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) return true;
        return Input.GetKeyDown(KeyCode.E);
    }
}