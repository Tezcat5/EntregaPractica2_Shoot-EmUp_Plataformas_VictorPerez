using UnityEngine;

public class ControlNave : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 6f;
    [SerializeField] private float velocidadAvanceCamara = 2f;

    [Header("Disparos")]
    [SerializeField] private GameObject proyectilNormalPrefab;
    [SerializeField] private GameObject proyectilExplosivoPrefab;
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private float velocidadProyectil = 12f;
    [SerializeField] private float cadenciaDisparo = 0.2f;

    [Header("Energía")]
    [SerializeField] private float energiaActual = 0f;
    [SerializeField] private float energiaMaxima = 100f;

    private float tiempoUltimoDisparo = 0f;

    void Update()
    {
        MovimientoNave();
        GestionarDisparo();
    }

    void MovimientoNave()
    {
        float moverX = 0f;
        float moverY = 0f;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) moverY = 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) moverY = -1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) moverX = -1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) moverX = 1f;

        Vector2 desplazamientoJugador = new Vector2(moverX, moverY).normalized * velocidad * Time.deltaTime;
        Vector2 arrastreCamara = Vector2.right * velocidadAvanceCamara * Time.deltaTime;

        transform.Translate(desplazamientoJugador + arrastreCamara);
    }

    void GestionarDisparo()
    {
        if (Time.time < tiempoUltimoDisparo + cadenciaDisparo) return;

        if (Input.GetKey(KeyCode.Space))
        {
            Disparar(proyectilNormalPrefab, velocidadProyectil);
            tiempoUltimoDisparo = Time.time;
        }
        else if (Input.GetKeyDown(KeyCode.F) && energiaActual >= energiaMaxima)
        {
            Disparar(proyectilExplosivoPrefab, velocidadProyectil * 1.2f);
            energiaActual = 0f;
            tiempoUltimoDisparo = Time.time;
        }
    }

    void Disparar(GameObject prefabBala, float velBala)
    {
        if (prefabBala == null || puntoDisparo == null) return;

        GameObject proyectil = Instantiate(prefabBala, puntoDisparo.position, puntoDisparo.rotation);
        Rigidbody2D rb = proyectil.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(velBala, 0f);
        }
    }

    public void SumarEnergia(float cantidad)
    {
        energiaActual = Mathf.Clamp(energiaActual + cantidad, 0f, energiaMaxima);
    }
}