using UnityEngine;

public class BalanceoGorilaUI : MonoBehaviour
{
    public float anguloMaximo = 12f;
    public float velocidad = 2f;
    public float desfase = 0f;

    private float anguloBaseZ;

    private void Start()
    {
        float z = transform.localEulerAngles.z;
        anguloBaseZ = (z > 180f) ? z - 360f : z;
    }

    private void Update()
    {
        float giro = Mathf.Sin((Time.time + desfase) * velocidad) * anguloMaximo;
        transform.localEulerAngles = new Vector3(0f, 0f, anguloBaseZ + giro);
    }
}