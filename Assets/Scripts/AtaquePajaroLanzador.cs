using UnityEngine;

public class AtaquePajaroLanzador : MonoBehaviour
{
    [Header("Huevo y punto de salida")]
    [SerializeField] private GameObject prefabHuevo;
    [SerializeField] private Transform puntoSalidaHuevo;

    [Header("Animator y ataque automático")]
    [SerializeField] private Animator animator;
    [SerializeField] private string parametroTriggerAtaque = "Atacar";
    [SerializeField] private bool atacarAutomaticamente = true;
    [SerializeField] private float intervaloAtaque = 3.5f;

    private Transform jugador;
    private float timer;

    void Start()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        BuscarJugador();
    }

    private void BuscarJugador()
    {
        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador != null)
        {
            jugador = objJugador.transform;
            return;
        }

        DisparoJugador disp = FindFirstObjectByType<DisparoJugador>();
        if (disp != null)
        {
            jugador = disp.transform;
        }
    }

    void Update()
    {
        if (!atacarAutomaticamente) return;

        timer += Time.deltaTime;
        if (timer >= intervaloAtaque)
        {
            timer = 0f;
            if (animator != null && !string.IsNullOrEmpty(parametroTriggerAtaque))
            {
                animator.SetTrigger(parametroTriggerAtaque);
            }
            else
            {
                EventoLanzarHuevo();
            }
        }
    }

    // Llamado desde el Animation Event en el clip AtaquePajaro
    public void EventoLanzarHuevo()
    {
        if (prefabHuevo == null) return;

        if (jugador == null)
        {
            BuscarJugador();
        }

        Vector3 origen = puntoSalidaHuevo != null ? puntoSalidaHuevo.position : transform.position;
        Vector3 destino = jugador != null ? jugador.position : origen + Vector3.left * 5f;

        GameObject huevoInstancia = Instantiate(prefabHuevo, origen, Quaternion.identity);
        ProyectilHuevo scriptHuevo = huevoInstancia.GetComponent<ProyectilHuevo>();
        if (scriptHuevo != null)
        {
            scriptHuevo.LanzarHacia(destino);
        }
    }
}