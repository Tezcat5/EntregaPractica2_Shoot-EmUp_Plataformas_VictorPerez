using UnityEngine;

public class ProyectilEnemigo : MonoBehaviour
{
    [SerializeField] private float tiempoVida = 5f;

    void Start()
    {
        Destroy(gameObject, tiempoVida);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.GetComponentInParent<ControlNave>() != null)
        {
            Destroy(gameObject);
        }
    }
}