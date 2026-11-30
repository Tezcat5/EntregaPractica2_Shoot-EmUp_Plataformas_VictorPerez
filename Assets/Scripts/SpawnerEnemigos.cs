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

    void Start()
    {
        if (camara == null && Camera.main != null)
        {
            camara = Camera.main.transform;
        }
    }

    void Update()
    {
        if (detenidoPorJefe || camara == null) return;

        tiempoFase += Time.deltaTime;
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
        Instantiate(elegido, pos, Quaternion.identity);
    }
}