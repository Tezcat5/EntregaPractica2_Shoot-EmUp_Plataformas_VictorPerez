using UnityEngine;

public class FlotarEnCamara : MonoBehaviour
{
    [Header("Velocidad relativa en pantalla (más bajo = más lento)")]
    [SerializeField] private float velocidadRelativaIzquierda = 1.2f;
    [SerializeField] private float margenDestruccionIzquierda = 14f;

    private Transform camara;
    private float ultimaCamX;

    void Start()
    {
        if (Camera.main != null)
        {
            camara = Camera.main.transform;
            ultimaCamX = camara.position.x;
        }
    }

    void LateUpdate()
    {
        if (camara == null) return;

        // 1. Acompaña exactamente el avance de la cámara
        float deltaCamX = camara.position.x - ultimaCamX;
        ultimaCamX = camara.position.x;

        // 2. Se desplaza muy despacio hacia la izquierda en pantalla
        transform.position += new Vector3(deltaCamX - velocidadRelativaIzquierda * Time.deltaTime, 0f, 0f);

        // 3. Si ya salió por la izquierda de la cámara, se destruye solo
        if (transform.position.x < camara.position.x - margenDestruccionIzquierda)
        {
            Destroy(gameObject);
        }
    }
}