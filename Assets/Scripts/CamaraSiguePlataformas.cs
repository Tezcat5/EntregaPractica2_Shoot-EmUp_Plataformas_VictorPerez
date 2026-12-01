using UnityEngine;

public class CamaraSiguePlataformas : MonoBehaviour
{
    [Header("Objetivo a seguir")]
    [SerializeField] private Transform objetivo;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, -10f);
    [SerializeField] private float suavizado = 6f;

    [Header("Límites opcionales de la fase")]
    [SerializeField] private bool usarLimites = false;
    [SerializeField] private Vector2 limiteMinimo = new Vector2(-10f, -10f);
    [SerializeField] private Vector2 limiteMaximo = new Vector2(20f, 20f);

    void LateUpdate()
    {
        if (objetivo == null) return;

        Vector3 posicionDeseada = objetivo.position + offset;
        posicionDeseada.z = offset.z;

        if (usarLimites)
        {
            posicionDeseada.x = Mathf.Clamp(posicionDeseada.x, limiteMinimo.x, limiteMaximo.x);
            posicionDeseada.y = Mathf.Clamp(posicionDeseada.y, limiteMinimo.y, limiteMaximo.y);
        }

        transform.position = Vector3.Lerp(transform.position, posicionDeseada, suavizado * Time.deltaTime);
    }
}