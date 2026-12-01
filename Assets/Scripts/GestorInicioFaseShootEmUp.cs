using System.Collections;
using UnityEngine;

public class GestorInicioFaseShootEmUp : MonoBehaviour
{
    [Header("1. Panel de carga negra con animación del barril")]
    [SerializeField] private GameObject panelCargaNegra;
    [SerializeField] private float duracionCargaSegundos = 4.5f;

    [Header("2. Panel de cuenta atrás (3, 2, 1, YA)")]
    [SerializeField] private GameObject panelCuentaAtras;
    [SerializeField] private GameObject imagenNumero3;
    [SerializeField] private GameObject imagenNumero2;
    [SerializeField] private GameObject imagenNumero1;
    [SerializeField] private GameObject imagenYa;
    [SerializeField] private float tiempoPorCadaPasoCuentaAtras = 0.8f;

    [Header("3. Elementos bloqueados hasta que desaparezca el panel")]
    [SerializeField] private MovimientoCamaraInfinito camaraScroll;
    [SerializeField] private ControlNaveShootEmUp naveJugador;
    [SerializeField] private TemporizadorFaseShootEmUp temporizadorFase;
    [SerializeField] private MonoBehaviour[] scriptsADesactivarHastaYa;
    [SerializeField] private GameObject[] objetosSpawnersADesactivarHastaYa;

    void Awake()
    {
        if (camaraScroll == null && Camera.main != null)
        {
            camaraScroll = Camera.main.GetComponent<MovimientoCamaraInfinito>();
        }

        if (naveJugador == null)
        {
            naveJugador = FindFirstObjectByType<ControlNaveShootEmUp>();
        }

        if (temporizadorFase == null)
        {
            temporizadorFase = FindFirstObjectByType<TemporizadorFaseShootEmUp>();
        }

        SetJuegoBloqueado(true);
        OcultarTodasLasImagenes();

        if (panelCuentaAtras != null)
        {
            panelCuentaAtras.SetActive(false);
        }

        if (panelCargaNegra != null)
        {
            panelCargaNegra.SetActive(true);
        }
    }

    void Start()
    {
        StartCoroutine(SecuenciaCargaYCuentaAtras());
    }

    private IEnumerator SecuenciaCargaYCuentaAtras()
    {
        // 1. Panel negro con la animación del barril (4-5 segundos)
        yield return new WaitForSecondsRealtime(duracionCargaSegundos);

        if (panelCargaNegra != null)
        {
            panelCargaNegra.SetActive(false);
        }

        // 2. Panel de cuenta atrás: van pasando 3 -> 2 -> 1 -> ya
        if (panelCuentaAtras != null)
        {
            panelCuentaAtras.SetActive(true);
        }

        yield return StartCoroutine(MostrarImagen(imagenNumero3, tiempoPorCadaPasoCuentaAtras));
        yield return StartCoroutine(MostrarImagen(imagenNumero2, tiempoPorCadaPasoCuentaAtras));
        yield return StartCoroutine(MostrarImagen(imagenNumero1, tiempoPorCadaPasoCuentaAtras));
        yield return StartCoroutine(MostrarImagen(imagenYa, tiempoPorCadaPasoCuentaAtras * 0.85f));

        OcultarTodasLasImagenes();

        // 3. Desaparece el panel de cuenta atrás y entonces arranca todo
        if (panelCuentaAtras != null)
        {
            panelCuentaAtras.SetActive(false);
        }

        yield return null;

        SetJuegoBloqueado(false);
    }

    private IEnumerator MostrarImagen(GameObject imagen, float duracion)
    {
        OcultarTodasLasImagenes();

        if (imagen != null)
        {
            imagen.SetActive(true);
        }

        yield return new WaitForSecondsRealtime(duracion);

        if (imagen != null)
        {
            imagen.SetActive(false);
        }
    }

    private void OcultarTodasLasImagenes()
    {
        if (imagenNumero3 != null) imagenNumero3.SetActive(false);
        if (imagenNumero2 != null) imagenNumero2.SetActive(false);
        if (imagenNumero1 != null) imagenNumero1.SetActive(false);
        if (imagenYa != null) imagenYa.SetActive(false);
    }

    private void SetJuegoBloqueado(bool bloqueado)
    {
        if (camaraScroll != null)
        {
            camaraScroll.enabled = !bloqueado;
        }

        if (naveJugador != null)
        {
            naveJugador.ControlBloqueado = bloqueado;
        }

        if (temporizadorFase != null)
        {
            temporizadorFase.enabled = !bloqueado;
            if (!bloqueado)
            {
                temporizadorFase.IniciarTemporizador();
            }
        }

        if (scriptsADesactivarHastaYa != null)
        {
            foreach (MonoBehaviour script in scriptsADesactivarHastaYa)
            {
                if (script != null)
                {
                    script.enabled = !bloqueado;
                }
            }
        }

        if (objetosSpawnersADesactivarHastaYa != null)
        {
            foreach (GameObject obj in objetosSpawnersADesactivarHastaYa)
            {
                if (obj != null)
                {
                    obj.SetActive(!bloqueado);
                }
            }
        }
    }
}