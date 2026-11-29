using UnityEngine;

public class MovimientoCamaraInfinito : MonoBehaviour
{
    [SerializeField] private float velocidadScroll = 2f;

    public float VelocidadScroll => velocidadScroll;

    void Update()
    {
        transform.position += Vector3.right * velocidadScroll * Time.deltaTime;
    }
}