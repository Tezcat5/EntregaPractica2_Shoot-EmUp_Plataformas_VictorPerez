using System;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerColeccionables : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject prefabPlatano;
    [SerializeField] private GameObject prefabPlatano5;
    [SerializeField] private GameObject prefabMoneda;

    [Header("Probabilidad de Plátano de 5 (0 a 1)")]
    [Range(0f, 1f)]
    [SerializeField] private float probabilidadPlatano5 = 0.2f;

    [Header("Cantidad exacta en esta fase")]
    [SerializeField] private int platanosObjetivoEnFase = 25;
    [SerializeField] private int monedasObjetivoEnFase = 2;

    [Header("Momentos fijos de las monedas (en segundos, ej: 35 y 65)")]
    [SerializeField] private float[] segundosAparicionMonedas = new float[] { 35f, 65f };

    [Header("Sincronización con la fase (1:30 = 90s)")]
    [SerializeField] private TemporizadorFaseShootEmUp temporizadorFase;
    [SerializeField] private float segundoLimiteAparicionColeccionables = 80f;
    [SerializeField] private bool limpiarNoRecogidosAlTerminarFase = true;

    [Header("Duración antes del Fénix (opcional en fases con jefe)")]
    [SerializeField] private float duracionAntesDelJefe = 120f;
    [SerializeField] private bool detenerAlAparecerJefe = true;

    [Header("Reparto de plátanos en el tiempo")]
    [SerializeField] private float tiempoEntreApariciones = 2.6f;
    [SerializeField] private bool esperarQueDesaparezcaElAnterior = false;

    [Header("Posición relativa a la cámara")]
    [SerializeField] private Transform camara;
    [SerializeField] private float offsetXSpawn = 10.5f;
    [SerializeField] private float yMin = -3.0f;
    [SerializeField] private float yMax = 2.8f;

    public event Action OnTiempoJefeAlcanzado;

    private int valorPlatanosGenerados;
    private int monedasGeneradas;
    private bool[] monedasProgramadasDisparadas;
    private float tiempoTranscurridoFase;
    private float timerAparicion;
    private bool eventoJefeLanzado;
    private bool spawnerDetenidoPorJefe;
    private bool coleccionablesLimpiadosAlFinal;
    private GameObject coleccionableActualEnPantalla;
    private readonly List<GameObject> coleccionablesActivos = new List<GameObject>();

    void Start()
    {
        if (camara == null && Camera.main != null)
        {
            camara = Camera.main.transform;
        }

        if (temporizadorFase == null)
        {
            temporizadorFase = FindFirstObjectByType<TemporizadorFaseShootEmUp>();
        }

        InicializarProgramacionMonedas();
    }

    private void InicializarProgramacionMonedas()
    {
        int cantidadProgramada = segundosAparicionMonedas != null ? segundosAparicionMonedas.Length : 0;
        monedasProgramadasDisparadas = new bool[cantidadProgramada];
    }

    void Update()
    {
        if (camara == null) return;

        if (temporizadorFase != null && temporizadorFase.TiempoCompletado)
        {
            if (limpiarNoRecogidosAlTerminarFase && !coleccionablesLimpiadosAlFinal)
            {
                coleccionablesLimpiadosAlFinal = true;
                LimpiarColeccionablesRestantes();
            }
            return;
        }

        if (temporizadorFase != null)
        {
            if (!temporizadorFase.EstaActivo) return;
            tiempoTranscurridoFase = temporizadorFase.TiempoTranscurrido;
        }
        else
        {
            tiempoTranscurridoFase += Time.deltaTime;
        }

        if (!eventoJefeLanzado && tiempoTranscurridoFase >= duracionAntesDelJefe)
        {
            eventoJefeLanzado = true;
            if (detenerAlAparecerJefe)
            {
                spawnerDetenidoPorJefe = true;
            }
            OnTiempoJefeAlcanzado?.Invoke();
        }

        if (spawnerDetenidoPorJefe) return;

        // 1) Comprobar si toca spawnear alguna moneda en su segundo fijo (ej: 35s y 65s)
        ComprobarMonedasProgramadas();

        int faltanPlatanos = Mathf.Max(0, platanosObjetivoEnFase - valorPlatanosGenerados);
        int faltanMonedas = Mathf.Max(0, monedasObjetivoEnFase - monedasGeneradas);

        if (faltanPlatanos <= 0 && faltanMonedas <= 0) return;
        if (tiempoTranscurridoFase >= segundoLimiteAparicionColeccionables) return;
        if (esperarQueDesaparezcaElAnterior && coleccionableActualEnPantalla != null) return;

        // 2) Reparto de plátanos en el tiempo restante
        if (faltanPlatanos > 0)
        {
            int platanosPendientesEstimados = Mathf.Max(1, Mathf.CeilToInt(faltanPlatanos / 2.0f));
            float tiempoRestante = Mathf.Max(0.2f, segundoLimiteAparicionColeccionables - tiempoTranscurridoFase);
            float intervaloRepartido = tiempoRestante / platanosPendientesEstimados;
            float intervaloActual = Mathf.Clamp(Mathf.Min(tiempoEntreApariciones, intervaloRepartido), 0.6f, 4.5f);

            timerAparicion += Time.deltaTime;
            if (timerAparicion >= intervaloActual)
            {
                timerAparicion = 0f;
                SpawnearPlatano(faltanPlatanos);
            }
        }
    }

    private void ComprobarMonedasProgramadas()
    {
        if (prefabMoneda == null || monedasGeneradas >= monedasObjetivoEnFase) return;
        if (segundosAparicionMonedas == null || monedasProgramadasDisparadas == null) return;

        for (int i = 0; i < segundosAparicionMonedas.Length; i++)
        {
            if (monedasProgramadasDisparadas[i]) continue;

            if (tiempoTranscurridoFase >= segundosAparicionMonedas[i])
            {
                monedasProgramadasDisparadas[i] = true;
                if (monedasGeneradas < monedasObjetivoEnFase)
                {
                    monedasGeneradas++;
                    InstanciarEnPantalla(prefabMoneda);
                }
            }
        }
    }

    private void SpawnearPlatano(int faltanPlatanos)
    {
        if (faltanPlatanos <= 0) return;

        bool usarCinco = prefabPlatano5 != null &&
                         faltanPlatanos >= 5 &&
                         UnityEngine.Random.value < probabilidadPlatano5;

        if (usarCinco)
        {
            valorPlatanosGenerados += 5;
            InstanciarEnPantalla(prefabPlatano5);
        }
        else if (prefabPlatano != null)
        {
            valorPlatanosGenerados += 1;
            InstanciarEnPantalla(prefabPlatano);
        }
    }

    private void InstanciarEnPantalla(GameObject prefab)
    {
        if (prefab == null || camara == null) return;

        float yAleatoria = UnityEngine.Random.Range(yMin, yMax);
        Vector3 posicion = new Vector3(camara.position.x + offsetXSpawn, yAleatoria, 0f);
        coleccionableActualEnPantalla = Instantiate(prefab, posicion, Quaternion.identity);

        if (coleccionableActualEnPantalla != null)
        {
            coleccionablesActivos.Add(coleccionableActualEnPantalla);
        }
    }

    public void CortarPorAparicionDelJefe()
    {
        spawnerDetenidoPorJefe = true;
    }

    public void LimpiarColeccionablesRestantes()
    {
        for (int i = coleccionablesActivos.Count - 1; i >= 0; i--)
        {
            if (coleccionablesActivos[i] != null)
            {
                Destroy(coleccionablesActivos[i]);
            }
        }
        coleccionablesActivos.Clear();
        coleccionableActualEnPantalla = null;
    }
}