using UnityEngine;

public class SeguidorCamara : MonoBehaviour
{
    [SerializeField] private Camera camaraObjetivo;
    [SerializeField] private Vector3 offset = Vector3.zero;
    [SerializeField] private bool seguirEnX = true;
    [SerializeField] private bool seguirEnY = true;

    void Start()
    {
        if (camaraObjetivo == null)
        {
            camaraObjetivo = Camera.main;
        }
    }

    void LateUpdate()
    {
        if (camaraObjetivo == null) return;

        Vector3 posCamara = camaraObjetivo.transform.position;
        Vector3 nuevaPos = transform.position;

        if (seguirEnX) nuevaPos.x = posCamara.x + offset.x;
        if (seguirEnY) nuevaPos.y = posCamara.y + offset.y;
        nuevaPos.z = posCamara.z + offset.z;

        transform.position = nuevaPos;
    }
}