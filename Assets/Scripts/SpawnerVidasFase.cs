using System.Collections.Generic;
using UnityEngine;

public class SpawnerVidasFase : MonoBehaviour
{
    [Header("Prefab y límite por fase")]
    [SerializeField] private GameObject prefabVidaExtra;
    [SerializeField] private int maxVidasPorFase = 2;

    [Header("Aparición por tiempos de fase (0:30 y 1:00)")]
    [SerializeField] private TemporizadorFaseShootEmUp temporizadorFase;
    [SerializeField] private bool usarTiemposExactosFase = true;
    [SerializeField] private float segundoPrimeraVida = 30f; // 0:30
    [SerializeField] private float segundoSegundaVida = 60f; // 1:00

    [Header("Aparición por puntos o frente a cámara")]
    [SerializeField] private Transform[] puntosSpawnEnFase;
    [SerializeField] private float separacionEntreVidas = 18f;
    [SerializeField] private float offsetXFrenteCamara = 10f;
    [SerializeField] private float minY = -2.2f;
    [SerializeField] private float maxY = 2.2f;

    [Header("Limpieza al terminar la fase (1:30)")]
    [SerializeField] private bool limpiarVidasAlTerminarFase = true;

    private int vidasGeneradasEnFase;
    private float ultimaXGenerada = float.NegativeInfinity;
    private bool primeraVidaGenerada;
    private bool segundaVidaGenerada;
    private bool vidasLimpiadasAlFinal;
    private Transform camara;
    private readonly List<GameObject> vidasActivasEnEscena = new List<GameObject>();

    void Start()
    {
        if (Camera.main != null)
        {
            camara = Camera.main.transform;
        }

        if (temporizadorFase == null)
        {
            temporizadorFase = FindFirstObjectByType<TemporizadorFaseShootEmUp>();
        }
    }

    void Update()
    {
        if (temporizadorFase != null && temporizadorFase.TiempoCompletado)
        {
            if (limpiarVidasAlTerminarFase && !vidasLimpiadasAlFinal)
            {
                vidasLimpiadasAlFinal = true;
                LimpiarVidasRestantes();
            }
            return;
        }

        if (vidasGeneradasEnFase >= maxVidasPorFase) return;
        if (prefabVidaExtra == null) return;

        // Modo por tiempos de fase: 0:30 (30s) y 1:00 (60s) desde que arranca el temporizador tras el ¡YA!
        if (usarTiemposExactosFase)
        {
            if (temporizadorFase == null || !temporizadorFase.EstaActivo) return;

            float tiempo = temporizadorFase.TiempoTranscurrido;

            if (!primeraVidaGenerada && tiempo >= segundoPrimeraVida && vidasGeneradasEnFase < maxVidasPorFase)
            {
                primeraVidaGenerada = true;
                GenerarVidaFrenteACamara();
            }

            if (!segundaVidaGenerada && tiempo >= segundoSegundaVida && vidasGeneradasEnFase < maxVidasPorFase)
            {
                segundaVidaGenerada = true;
                GenerarVidaFrenteACamara();
            }

            return;
        }

        // Si definiste puntos fijos en la fase, genera en orden hasta llegar a maxVidasPorFase
        if (puntosSpawnEnFase != null && puntosSpawnEnFase.Length > 0)
        {
            if (camara == null) return;

            for (int i = 0; i < puntosSpawnEnFase.Length && vidasGeneradasEnFase < maxVidasPorFase; i++)
            {
                Transform punto = puntosSpawnEnFase[i];
                if (punto == null) continue;

                if (camara.position.x + offsetXFrenteCamara >= punto.position.x && punto.position.x > ultimaXGenerada)
                {
                    RegistrarVida(Instantiate(prefabVidaExtra, punto.position, Quaternion.identity));
                    ultimaXGenerada = punto.position.x;
                    vidasGeneradasEnFase++;
                }
            }
        }
        else
        {
            // Modo automático espaciado durante la fase (máximo maxVidasPorFase)
            if (camara == null) return;

            float xSpawn = camara.position.x + offsetXFrenteCamara;
            if (float.IsNegativeInfinity(ultimaXGenerada) || xSpawn - ultimaXGenerada >= separacionEntreVidas)
            {
                float yAleatoria = Random.Range(minY, maxY);
                RegistrarVida(Instantiate(prefabVidaExtra, new Vector3(xSpawn, yAleatoria, 0f), Quaternion.identity));
                ultimaXGenerada = xSpawn;
                vidasGeneradasEnFase++;
            }
        }
    }

    private void GenerarVidaFrenteACamara()
    {
        float xSpawn = camara != null
            ? camara.position.x + offsetXFrenteCamara
            : transform.position.x;

        float yAleatoria = Random.Range(minY, maxY);
        RegistrarVida(Instantiate(prefabVidaExtra, new Vector3(xSpawn, yAleatoria, 0f), Quaternion.identity));
        ultimaXGenerada = xSpawn;
        vidasGeneradasEnFase++;
    }

    private void RegistrarVida(GameObject instancia)
    {
        if (instancia != null)
        {
            vidasActivasEnEscena.Add(instancia);
        }
    }

    public void LimpiarVidasRestantes()
    {
        for (int i = vidasActivasEnEscena.Count - 1; i >= 0; i--)
        {
            if (vidasActivasEnEscena[i] != null)
            {
                Destroy(vidasActivasEnEscena[i]);
            }
        }
        vidasActivasEnEscena.Clear();
    }
}