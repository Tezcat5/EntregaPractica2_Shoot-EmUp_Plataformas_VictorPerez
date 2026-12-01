using System.Collections.Generic;
using UnityEngine;

public class SpawnerEnemigos : MonoBehaviour
{
    [Header("Prefabs de los 4 enemigos comunes")]
    [SerializeField] private GameObject enemigo1;
    [SerializeField] private GameObject enemigo2;
    [SerializeField] private GameObject enemigo3;
    [SerializeField] private GameObject enemigo4;

    [Header("Configuración de fase (Fase 1 = 2 enemigos, Fase 2 = 4)")]
    [SerializeField] private bool incluirEnemigosExtraFase2 = false;

    [Header("Sincronización con la fase y limpieza al terminar (1:30)")]
    [SerializeField] private TemporizadorFaseShootEmUp temporizadorFase;
    [SerializeField] private bool limpiarEnemigosAlTerminarFase = true;

    [Header("Ritmo de aparición y duración antes del jefe")]
    [SerializeField] private float intervaloAparicion = 2.5f;
    [SerializeField] private float duracionAntesDelJefe = 120f;

    [Header("Posición relativa a la cámara")]
    [SerializeField] private Transform camara;
    [SerializeField] private float offsetXSpawn = 11f;
    [SerializeField] private float yMin = -3.0f;
    [SerializeField] private float yMax = 2.8f;

    private float timer;
    private float tiempoFase;
    private bool detenidoPorJefe;
    private bool enemigosLimpiadosAlFinal;
    private readonly List<GameObject> enemigosActivos = new List<GameObject>();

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
    }

    void Update()
    {
        if (camara == null) return;

        // Si se cumple el 1:30 de la fase: limpia enemigos en pantalla y detiene el spawner
        if (temporizadorFase != null && temporizadorFase.TiempoCompletado)
        {
            if (limpiarEnemigosAlTerminarFase && !enemigosLimpiadosAlFinal)
            {
                enemigosLimpiadosAlFinal = true;
                LimpiarEnemigosRestantes();
            }
            return;
        }

        // Si hay temporizador de fase, usa su tiempo tras el ¡YA!; si no, usa el contador local
        if (temporizadorFase != null)
        {
            if (!temporizadorFase.EstaActivo) return;
            tiempoFase = temporizadorFase.TiempoTranscurrido;
        }
        else
        {
            tiempoFase += Time.deltaTime;
        }

        if (detenidoPorJefe) return;

        if (tiempoFase >= duracionAntesDelJefe)
        {
            detenidoPorJefe = true;
            return;
        }

        timer += Time.deltaTime;
        if (timer < intervaloAparicion) return;
        timer = 0f;

        SpawnearEnemigo();
    }

    public void DetenerPorJefe()
    {
        detenidoPorJefe = true;
    }

    public void LimpiarEnemigosRestantes()
    {
        for (int i = enemigosActivos.Count - 1; i >= 0; i--)
        {
            if (enemigosActivos[i] != null)
            {
                Destroy(enemigosActivos[i]);
            }
        }
        enemigosActivos.Clear();
    }

    private void SpawnearEnemigo()
    {
        int cantidadDisponibles = incluirEnemigosExtraFase2 ? 4 : 2;
        GameObject elegido = null;

        for (int intento = 0; intento < cantidadDisponibles; intento++)
        {
            int idx = Random.Range(0, cantidadDisponibles);
            elegido = idx switch
            {
                0 => enemigo1,
                1 => enemigo2,
                2 => enemigo3,
                _ => enemigo4
            };
            if (elegido != null) break;
        }

        if (elegido == null) return;

        float yAleatoria = Random.Range(yMin, yMax);
        Vector3 pos = new Vector3(camara.position.x + offsetXSpawn, yAleatoria, 0f);
        GameObject instancia = Instantiate(elegido, pos, Quaternion.identity);

        if (instancia != null)
        {
            enemigosActivos.Add(instancia);
        }
    }
}