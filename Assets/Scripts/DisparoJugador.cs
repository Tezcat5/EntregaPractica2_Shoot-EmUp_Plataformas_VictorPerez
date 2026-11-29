using UnityEngine;
using UnityEngine.InputSystem;

public class DisparoJugador : MonoBehaviour
{
    [Header("Punto de salida")]
    [SerializeField] private Transform puntoDisparo;

    [Header("Disparo 1: Rápido / Ligero")]
    [SerializeField] private GameObject prefabDisparoLigero;
    [SerializeField] private float velocidadLigero = 16f;
    [SerializeField] private float cadenciaLigero = 0.20f;
    [SerializeField] private int danoLigero = 1;

    [Header("Disparo 2: Pesado / Potente")]
    [SerializeField] private GameObject prefabDisparoPesado;
    [SerializeField] private float velocidadPesado = 12f;
    [SerializeField] private float cadenciaPesado = 0.65f;
    [SerializeField] private int danoPesado = 3;

    [Header("Ataque Especial (estilo Cuphead)")]
    [SerializeField] private GameObject prefabAtaqueEspecial;
    [SerializeField] private float velocidadEspecial = 14f;
    [SerializeField] private int danoEspecial = 8;
    [SerializeField] private bool especialAtraviesaEnemigos = true;
    [SerializeField] private float cargaMaxima = 100f;
    [SerializeField] private float recargaPasivaPorSegundo = 3f;
    [SerializeField] private float cargaAlMatarEnemigo = 25f;

    public float CargaActual { get; private set; }
    public float CargaMaxima => cargaMaxima;
    public bool EspecialListo => CargaActual >= cargaMaxima;

    private float siguienteDisparoLigero;
    private float siguienteDisparoPesado;

    void Update()
    {
        if (CargaActual < cargaMaxima && recargaPasivaPorSegundo > 0f)
        {
            CargaActual = Mathf.Min(cargaMaxima, CargaActual + recargaPasivaPorSegundo * Time.deltaTime);
        }

        if (PulsandoDisparoLigero() && Time.time >= siguienteDisparoLigero)
        {
            siguienteDisparoLigero = Time.time + cadenciaLigero;
            LanzarDisparo(prefabDisparoLigero, velocidadLigero, danoLigero, false, cargaAlMatarEnemigo);
        }

        if (PulsandoDisparoPesado() && Time.time >= siguienteDisparoPesado)
        {
            siguienteDisparoPesado = Time.time + cadenciaPesado;
            LanzarDisparo(prefabDisparoPesado, velocidadPesado, danoPesado, false, cargaAlMatarEnemigo);
        }

        if (PulsandoAtaqueEspecial() && EspecialListo)
        {
            CargaActual = 0f;
            LanzarDisparo(prefabAtaqueEspecial, velocidadEspecial, danoEspecial, especialAtraviesaEnemigos, 0f);
        }
    }

    public void SumarCargaEspecial(float cantidad)
    {
        CargaActual = Mathf.Clamp(CargaActual + cantidad, 0f, cargaMaxima);
    }

    private void LanzarDisparo(GameObject prefab, float vel, int dano, bool perfora, float cargaPorBaja)
    {
        if (prefab == null) return;

        Vector3 origen = puntoDisparo != null ? puntoDisparo.position : transform.position;
        GameObject obj = Instantiate(prefab, origen, Quaternion.identity);

        ProyectilJugador proyectil = obj.GetComponent<ProyectilJugador>();
        if (proyectil != null)
        {
            proyectil.Configurar(vel, dano, perfora, this, cargaPorBaja);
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
        if (Keyboard.current != null && Keyboard.current.eKey.isPressed) return true;
        if (Mouse.current != null && Mouse.current.rightButton.isPressed) return true;
        return Input.GetKey(KeyCode.E) || Input.GetMouseButton(1);
    }

    private bool PulsandoAtaqueEspecial()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.qKey.wasPressedThisFrame || Keyboard.current.fKey.wasPressedThisFrame)
            {
                return true;
            }
        }
        return Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.F);
    }
}