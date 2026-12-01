using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControladorEntradaFenix : MonoBehaviour
{
    [Header("Referencias de fase y jugador")]
    [SerializeField] private TemporizadorFaseShootEmUp temporizadorFase;
    [SerializeField] private ControlNaveShootEmUp naveJugador;
    [SerializeField] private Camera camaraPrincipal;
    [SerializeField] private MovimientoCamaraInfinito camaraScroll;

    [Header("Limpieza al llegar a los 90s")]
    [SerializeField] private SpawnerColeccionables spawnerColeccionables;
    [SerializeField] private MonoBehaviour spawnerEnemigos;
    [SerializeField] private string[] tagsALimpiar = new string[] { "Enemigo", "Coleccionable", "Vida" };

    [Header("Restaurar vidas del jugador")]
    [SerializeField] private bool restaurarVidasAlEntrarJefe = true;

    [Header("Tiempos de la presentación")]
    [SerializeField] private float esperaAntesDeEntrarFenix = 1.0f;
    [SerializeField] private float duracionGritoPresentacion = 1.2f;

    [Header("Fénix y secuencia de entrada")]
    [SerializeField] private GameObject objetoFenix;
    [SerializeField] private JefeFenix jefeFenix;
    [SerializeField] private Animator animatorFenix;
    [SerializeField] private string parametroBoolEnfadado = "Enfadado";
    [SerializeField] private string triggerAnimacionGrito = "Gritar";
    [SerializeField] private float offsetXEntradaDerecha = 11f;
    [SerializeField] private float offsetXPeleaRelativoCamara = 5.5f;
    [SerializeField] private float velocidadEntradaFenix = 9f;

    [Header("Posición del jugador a la izquierda al iniciar")]
    [SerializeField] private bool colocarJugadorALaIzquierda = true;
    [SerializeField] private Vector2 posicionViewportJugador = new Vector2(0.18f, 0.5f);

    [Header("Cámara durante la pelea")]
    [SerializeField] private bool reactivarCamaraAlEmpezarPelea = true;

    [Header("Atajo rápido de prueba en Play")]
    [SerializeField] private bool permitirTeclaPrueba = true;

    public bool PeleaIniciada { get; private set; }

    private bool secuenciaActivada;

    void Awake()
    {
        if (temporizadorFase == null)
            temporizadorFase = FindFirstObjectByType<TemporizadorFaseShootEmUp>();

        if (naveJugador == null)
            naveJugador = FindFirstObjectByType<ControlNaveShootEmUp>();

        if (camaraPrincipal == null)
            camaraPrincipal = Camera.main;

        if (camaraScroll == null && camaraPrincipal != null)
            camaraScroll = camaraPrincipal.GetComponent<MovimientoCamaraInfinito>();

        if (camaraScroll == null)
            camaraScroll = FindFirstObjectByType<MovimientoCamaraInfinito>();

        if (spawnerColeccionables == null)
            spawnerColeccionables = FindFirstObjectByType<SpawnerColeccionables>();

        if (spawnerEnemigos == null)
        {
            GameObject objSpawnerEnemigos = GameObject.Find("SpawnerEnemigos");
            if (objSpawnerEnemigos != null)
            {
                MonoBehaviour[] comps = objSpawnerEnemigos.GetComponents<MonoBehaviour>();
                for (int i = 0; i < comps.Length; i++)
                {
                    if (comps[i] != null && comps[i].GetType().Name.Contains("Spawner"))
                    {
                        spawnerEnemigos = comps[i];
                        break;
                    }
                }
            }
        }

        if (objetoFenix != null)
        {
            if (jefeFenix == null)
                jefeFenix = objetoFenix.GetComponent<JefeFenix>();

            if (animatorFenix == null)
                animatorFenix = objetoFenix.GetComponentInChildren<Animator>();

            objetoFenix.SetActive(false);
        }
    }

    void OnEnable()
    {
        if (temporizadorFase != null)
            temporizadorFase.OnTiempoFaseCompletado += IniciarEntradaFenix;
    }

    void OnDisable()
    {
        if (temporizadorFase != null)
            temporizadorFase.OnTiempoFaseCompletado -= IniciarEntradaFenix;
    }

    void Update()
    {
        if (!permitirTeclaPrueba || secuenciaActivada) return;

        bool pulsoF9 = Keyboard.current != null && Keyboard.current.f9Key.wasPressedThisFrame;
        if (!pulsoF9)
        {
            pulsoF9 = Input.GetKeyDown(KeyCode.F9);
        }

        if (pulsoF9)
        {
            IniciarEntradaFenix();
        }
    }

    public void IniciarEntradaFenix()
    {
        if (secuenciaActivada) return;
        secuenciaActivada = true;

        StartCoroutine(RutinaEntradaFenix());
    }

    private IEnumerator RutinaEntradaFenix()
    {
        // 1. Frenar cámara y detener spawners / limpiar fase
        if (camaraScroll != null)
        {
            camaraScroll.enabled = false;
        }

        if (spawnerEnemigos != null)
        {
            spawnerEnemigos.CancelInvoke();
            spawnerEnemigos.StopAllCoroutines();
            spawnerEnemigos.enabled = false;
        }

        if (spawnerColeccionables != null)
        {
            spawnerColeccionables.CortarPorAparicionDelJefe();
            spawnerColeccionables.LimpiarColeccionablesRestantes();
        }

        LimpiarObjetosDeFase();

        // 2. Restaurar vidas del jugador
        if (restaurarVidasAlEntrarJefe)
        {
            RestaurarVidasJugador();
        }

        // 3. Colocar al jugador a la izquierda y dejarlo quieto durante la presentación
        if (naveJugador != null && !naveJugador.EstaMuerta)
        {
            naveJugador.ControlBloqueado = true;

            if (colocarJugadorALaIzquierda && camaraPrincipal != null)
            {
                float zDist = Mathf.Abs(camaraPrincipal.transform.position.z - naveJugador.transform.position.z);
                Vector3 posMundo = camaraPrincipal.ViewportToWorldPoint(
                    new Vector3(posicionViewportJugador.x, posicionViewportJugador.y, zDist)
                );
                naveJugador.transform.position = new Vector3(posMundo.x, posMundo.y, naveJugador.transform.position.z);
            }
        }

        // 4. Esperar un segundo con jugador y cámara quietos antes de que aparezca el Fénix
        if (esperaAntesDeEntrarFenix > 0f)
        {
            yield return new WaitForSeconds(esperaAntesDeEntrarFenix);
        }

        // 5. Hacer aparecer al Fénix desde la derecha hacia su posición de combate
        if (objetoFenix != null && camaraPrincipal != null)
        {
            float baseX = camaraPrincipal.transform.position.x;
            float baseY = camaraPrincipal.transform.position.y;
            Vector3 posInicial = new Vector3(baseX + offsetXEntradaDerecha, baseY, 0f);
            objetoFenix.transform.position = posInicial;
            objetoFenix.SetActive(true);

            while (objetoFenix != null)
            {
                float objetivoX = camaraPrincipal.transform.position.x + offsetXPeleaRelativoCamara;
                Vector3 actual = objetoFenix.transform.position;
                if (Mathf.Abs(actual.x - objetivoX) <= 0.08f)
                {
                    objetoFenix.transform.position = new Vector3(objetivoX, actual.y, actual.z);
                    break;
                }

                float dirX = Mathf.Sign(objetivoX - actual.x);
                objetoFenix.transform.position = new Vector3(
                    actual.x + dirX * velocidadEntradaFenix * Time.deltaTime,
                    actual.y,
                    actual.z
                );
                yield return null;
            }
        }

        // 6. Animación de grito / cabreo momentáneo sin activar todavía la fase enfadada
        if (animatorFenix != null)
        {
            if (!string.IsNullOrEmpty(parametroBoolEnfadado))
            {
                animatorFenix.SetBool(parametroBoolEnfadado, false);
            }

            if (!string.IsNullOrEmpty(triggerAnimacionGrito))
            {
                animatorFenix.SetTrigger(triggerAnimacionGrito);
            }
        }

        if (duracionGritoPresentacion > 0f)
        {
            yield return new WaitForSeconds(duracionGritoPresentacion);
        }

        // 7. Poner en marcha la cámara, devolver control al jugador y empezar la pelea
        if (reactivarCamaraAlEmpezarPelea && camaraScroll != null)
        {
            camaraScroll.enabled = true;
        }

        if (naveJugador != null && !naveJugador.EstaMuerta)
        {
            naveJugador.ControlBloqueado = false;
        }

        if (jefeFenix != null)
        {
            jefeFenix.IniciarCombate();
        }

        PeleaIniciada = true;
    }

    private void LimpiarObjetosDeFase()
    {
        if (tagsALimpiar == null) return;

        for (int i = 0; i < tagsALimpiar.Length; i++)
        {
            string tagActual = tagsALimpiar[i];
            if (string.IsNullOrEmpty(tagActual)) continue;

            try
            {
                GameObject[] encontrados = GameObject.FindGameObjectsWithTag(tagActual);
                for (int j = 0; j < encontrados.Length; j++)
                {
                    if (encontrados[j] != null)
                    {
                        Destroy(encontrados[j]);
                    }
                }
            }
            catch (UnityException)
            {
                // Ignora tags inexistentes para no detener la secuencia
            }
        }
    }

    private void RestaurarVidasJugador()
    {
        if (naveJugador != null && !naveJugador.EstaMuerta)
        {
            naveJugador.CurarVida(naveJugador.VidasMaximas);
            naveJugador.SendMessage("RestaurarVidaCompleta", SendMessageOptions.DontRequireReceiver);
            naveJugador.SendMessage("CurarTodo", SendMessageOptions.DontRequireReceiver);
        }

        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.SendMessage("RestaurarVidasJugador", SendMessageOptions.DontRequireReceiver);
        }
    }
}