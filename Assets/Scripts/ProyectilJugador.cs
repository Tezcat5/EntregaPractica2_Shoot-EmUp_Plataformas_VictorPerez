using UnityEngine;

public class ProyectilJugador : MonoBehaviour
{
    [SerializeField] private int danio = 1;
    [SerializeField] private float cargaEnergiaAlImpactar = 20f;
    [SerializeField] private float tiempoVida = 4f;

    private ControlNave nave;

    void Start()
    {
        nave = FindFirstObjectByType<ControlNave>();
        Destroy(gameObject, tiempoVida);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        EnemigoDisparo enemigo = otro.GetComponentInParent<EnemigoDisparo>();
        if (enemigo != null)
        {
            enemigo.RecibirDanio(danio);

            if (nave != null)
            {
                nave.SumarEnergia(cargaEnergiaAlImpactar);
            }

            Destroy(gameObject);
        }
    }
}