using UnityEngine;

public class SpawnerEnemigos : MonoBehaviour
{
    [SerializeField] private GameObject enemigoPrefab;
    [SerializeField] private Camera camaraPrincipal;
    [SerializeField] private float intervaloMinimo = 1.5f;
    [SerializeField] private float intervaloMaximo = 3.5f;
    [SerializeField] private float margenX = 1.5f;
    [SerializeField] private float margenY = 1f;

    private float temporizador;

    void Start()
    {
        if (camaraPrincipal == null) camaraPrincipal = Camera.main;
        ReiniciarTemporizador();
    }

    void Update()
    {
        if (enemigoPrefab == null || camaraPrincipal == null) return;

        temporizador -= Time.deltaTime;
        if (temporizador <= 0f)
        {
            GenerarEnemigo();
            ReiniciarTemporizador();
        }
    }

    void GenerarEnemigo()
    {
        Vector3 bordeInferior = camaraPrincipal.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
        Vector3 bordeSuperior = camaraPrincipal.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));

        float posX = bordeSuperior.x + margenX;
        float posY = Random.Range(bordeInferior.y + margenY, bordeSuperior.y - margenY);

        Instantiate(enemigoPrefab, new Vector3(posX, posY, 0f), Quaternion.identity);
    }

    void ReiniciarTemporizador()
    {
        temporizador = Random.Range(intervaloMinimo, intervaloMaximo);
    }
}