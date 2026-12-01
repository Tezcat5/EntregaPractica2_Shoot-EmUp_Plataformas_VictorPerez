using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FondoParallaxPlataformas : MonoBehaviour
{
    [Header("Cámara de referencia (si queda vacío busca automáticamente)")]
    [SerializeField] private Transform camaraObjetivo;

    [Header("Parallax horizontal (0 = acompaña a la cámara, 1 = fijo en el mundo)")]
    [SerializeField] [Range(0f, 1f)] private float factorParallaxX = 0.25f;

    [Header("Seguimiento vertical")]
    [SerializeField] private bool seguirCamaraEnY = true;
    [SerializeField] [Range(0f, 1f)] private float factorParallaxY = 0f;

    private SpriteRenderer spriteRendererBase;
    private float anchoPieza;
    private Vector3 posicionInicialBase;
    private Vector3 posicionCamaraInicial;
    private Transform[] piezasCarrusel = new Transform[3];
    private bool inicializado;

    void Start()
    {
        if (camaraObjetivo == null)
        {
            if (Camera.main != null)
            {
                camaraObjetivo = Camera.main.transform;
            }
            else
            {
                Camera camEncontrada = FindFirstObjectByType<Camera>();
                if (camEncontrada != null) camaraObjetivo = camEncontrada.transform;
            }
        }

        spriteRendererBase = GetComponent<SpriteRenderer>();
        if (spriteRendererBase == null || spriteRendererBase.sprite == null || camaraObjetivo == null)
        {
            enabled = false;
            return;
        }

        anchoPieza = spriteRendererBase.bounds.size.x;
        if (anchoPieza <= 0.0001f)
        {
            enabled = false;
            return;
        }

        posicionInicialBase = transform.position;
        posicionCamaraInicial = camaraObjetivo.position;

        piezasCarrusel[1] = transform;
        piezasCarrusel[0] = CrearCopiaLateral(name + "_Plataformas_Izq", Vector3.left * anchoPieza);
        piezasCarrusel[2] = CrearCopiaLateral(name + "_Plataformas_Der", Vector3.right * anchoPieza);

        inicializado = true;
    }

    void LateUpdate()
    {
        if (!inicializado || camaraObjetivo == null) return;

        Vector3 deltaCamara = camaraObjetivo.position - posicionCamaraInicial;

        // Cuanto menor es factorParallaxX, más acompaña el fondo a la cámara (sensación de lejanía)
        float offsetParallaxX = deltaCamara.x * (1f - factorParallaxX);
        float offsetY = seguirCamaraEnY ? deltaCamara.y * (1f - factorParallaxY) : 0f;

        Vector3 nuevaPosCentro = new Vector3(
            posicionInicialBase.x + offsetParallaxX,
            posicionInicialBase.y + offsetY,
            posicionInicialBase.z
        );

        Vector3 diferenciaCentro = nuevaPosCentro - piezasCarrusel[1].position;

        for (int i = 0; i < piezasCarrusel.Length; i++)
        {
            if (piezasCarrusel[i] != null)
            {
                piezasCarrusel[i].position += diferenciaCentro;
            }
        }

        // Reciclaje continuo de las 3 piezas alrededor de la cámara
        for (int i = 0; i < piezasCarrusel.Length; i++)
        {
            Transform pieza = piezasCarrusel[i];
            if (pieza == null) continue;

            float distanciaX = camaraObjetivo.position.x - pieza.position.x;

            if (distanciaX > anchoPieza * 1.5f)
            {
                pieza.position += Vector3.right * (anchoPieza * 3f);
            }
            else if (distanciaX < -anchoPieza * 1.5f)
            {
                pieza.position -= Vector3.right * (anchoPieza * 3f);
            }
        }
    }

    private Transform CrearCopiaLateral(string nombreCopia, Vector3 offsetInicial)
    {
        GameObject copia = new GameObject(nombreCopia);
        copia.transform.SetParent(transform.parent);
        copia.transform.localScale = transform.localScale;
        copia.transform.position = transform.position + offsetInicial;

        SpriteRenderer srCopia = copia.AddComponent<SpriteRenderer>();
        srCopia.sprite = spriteRendererBase.sprite;
        srCopia.color = spriteRendererBase.color;
        srCopia.flipX = spriteRendererBase.flipX;
        srCopia.flipY = spriteRendererBase.flipY;
        srCopia.sortingLayerID = spriteRendererBase.sortingLayerID;
        srCopia.sortingOrder = spriteRendererBase.sortingOrder;
        srCopia.sharedMaterial = spriteRendererBase.sharedMaterial;

        return copia.transform;
    }
}