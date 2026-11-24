using UnityEngine;

public class ProyectilEnemigo : MonoBehaviour
{
    [SerializeField] private int danio = 1;
    [SerializeField] private float tiempoVida = 5f;

    void Start()
    {
        Destroy(gameObject, tiempoVida);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        ControlNave jugador = otro.GetComponent<ControlNave>();
        if (jugador != null)
        {
            Destroy(gameObject);
        }
    }
}