using System;
using UnityEngine;

public class SpawnerColeccionables : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject prefabPlatano;
    [SerializeField] private GameObject prefabPlatano5;
    [SerializeField] private GameObject prefabMoneda;

    [Header("Probabilidad de Plátano de 5 (0 a 1)")]
    [Range(0f, 1f)]
    [SerializeField] private float probabilidadPlatano5 = 0.15f;

    [Header("Límites de ESTA escena (ej. 25/25 plátanos y 3/2 monedas)")]
    [SerializeField] private int maxPlatanosEnFase = 25;
    [SerializeField] private int maxMonedasEnFase = 2;

    [Header("Duración antes del Fénix (2 minutos = 120s)")]
    [SerializeField] private float duracionAntesDelJefe = 120f;
    [SerializeField] private bool detenerAlAparecerJefe = true;

    [Header("Control de aparición (nunca 2 a la vez)")]
    [SerializeField] private float tiempoEntreApariciones = 4.2f;
    [SerializeField] private bool esperarQueDesaparezcaElAnterior = true;

    [Header("Posición relativa a la cámara")]
    [SerializeField] private Transform camara;
    [SerializeField] private float offsetXSpawn = 10.5f;
    [SerializeField] private float yMin = -3.0f;
    [SerializeField] private float yMax = 2.8f;

    public event Action OnTiempoJefeAlcanzado;

    private int platanosGenerados;
    private int monedasGeneradas;
    private float tiempoTranscurridoFase;
    private float timerAparicion;
    private bool eventoJefeLanzado;
    private bool spawnerDetenidoPorJefe;
    private GameObject coleccionableActualEnPantalla;

    void Start()
    {
        if (camara == null && Camera.main != null)
        {
            camara = Camera.main.transform;
        }
    }

    void Update()
    {
        if (camara == null) return;

        tiempoTranscurridoFase += Time.deltaTime;

        // Al llegar a los 2 minutos (120s): avisa para sacar al Fénix y corta coleccionables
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

        if (platanosGenerados >= maxPlatanosEnFase && monedasGeneradas >= maxMonedasEnFase)
        {
            return;
        }

        if (esperarQueDesaparezcaElAnterior && coleccionableActualEnPantalla != null)
        {
            return;
        }

        timerAparicion += Time.deltaTime;
        if (timerAparicion < tiempoEntreApariciones) return;
        timerAparicion = 0f;

        SpawnearSiguiente();
    }

    // Puedes llamar a este método desde el script del Fénix cuando entre en escena
    public void CortarPorAparicionDelJefe()
    {
        spawnerDetenidoPorJefe = true;
    }

    private void SpawnearSiguiente()
    {
        int restantesPlatanos = maxPlatanosEnFase - platanosGenerados;
        int restantesMonedas = maxMonedasEnFase - monedasGeneradas;
        int totalRestantes = restantesPlatanos + restantesMonedas;
        if (totalRestantes <= 0) return;

        bool tocaMoneda = UnityEngine.Random.Range(0, totalRestantes) < restantesMonedas;

        GameObject prefabElegido;
        if (tocaMoneda && prefabMoneda != null)
        {
            prefabElegido = prefabMoneda;
            monedasGeneradas++;
        }
        else
        {
            prefabElegido = (prefabPlatano5 != null && UnityEngine.Random.value < probabilidadPlatano5)
                ? prefabPlatano5
                : prefabPlatano;
            platanosGenerados++;
        }

        if (prefabElegido == null) return;

        float yAleatoria = UnityEngine.Random.Range(yMin, yMax);
        Vector3 posicion = new Vector3(camara.position.x + offsetXSpawn, yAleatoria, 0f);
        coleccionableActualEnPantalla = Instantiate(prefabElegido, posicion, Quaternion.identity);
    }
}