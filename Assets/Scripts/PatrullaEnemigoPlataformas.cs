using UnityEngine;

public class PatrullaEnemigoPlataformas : MonoBehaviour
{
    [Header("Patrulla horizontal en su plataforma")]
    [SerializeField] private float distanciaPatrulla = 2.2f;
    [SerializeField] private float velocidad = 2.0f;
    [SerializeField] private int direccionInicial = 1; // 1 = derecha, -1 = izquierda
    [SerializeField] private float pausaEnExtremos = 0.25f;

    [Header("Flote suave (opcional para bichos voladores)")]
    [SerializeField] private bool flotarSuave = true;
    [SerializeField] private float amplitudFlote = 0.25f;
    [SerializeField] private float frecuenciaFlote = 3.0f;

    [Header("Giro / Flip visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private bool invertirFlipX = false;

    private Vector3 posicionInicial;
    private int direccionActual;
    private float temporizadorPausa;
    private float faseFlote;

    void Awake()
    {
        posicionInicial = transform.position;
        direccionActual = direccionInicial >= 0 ? 1 : -1;

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        AplicarFlip();
    }

    void Update()
    {
        if (temporizadorPausa > 0f)
        {
            temporizadorPausa -= Time.deltaTime;
            ActualizarFlote();
            return;
        }

        float limiteDerecho = posicionInicial.x + distanciaPatrulla;
        float limiteIzquierdo = posicionInicial.x - distanciaPatrulla;

        float nuevaX = transform.position.x + direccionActual * velocidad * Time.deltaTime;

        if (nuevaX >= limiteDerecho)
        {
            nuevaX = limiteDerecho;
            direccionActual = -1;
            temporizadorPausa = pausaEnExtremos;
            AplicarFlip();
        }
        else if (nuevaX <= limiteIzquierdo)
        {
            nuevaX = limiteIzquierdo;
            direccionActual = 1;
            temporizadorPausa = pausaEnExtremos;
            AplicarFlip();
        }

        float nuevaY = posicionInicial.y;
        if (flotarSuave)
        {
            faseFlote += frecuenciaFlote * Time.deltaTime;
            nuevaY += Mathf.Sin(faseFlote) * amplitudFlote;
        }

        transform.position = new Vector3(nuevaX, nuevaY, transform.position.z);
    }

    private void ActualizarFlote()
    {
        if (!flotarSuave) return;

        faseFlote += frecuenciaFlote * Time.deltaTime;
        float nuevaY = posicionInicial.y + Mathf.Sin(faseFlote) * amplitudFlote;
        transform.position = new Vector3(transform.position.x, nuevaY, transform.position.z);
    }

    private void AplicarFlip()
    {
        if (spriteRenderer == null) return;

        bool miraIzquierda = direccionActual < 0;
        spriteRenderer.flipX = invertirFlipX ? !miraIzquierda : miraIzquierda;
    }

    void OnDrawGizmosSelected()
    {
        Vector3 basePos = Application.isPlaying ? posicionInicial : transform.position;
        Vector3 izq = new Vector3(basePos.x - distanciaPatrulla, basePos.y, basePos.z);
        Vector3 der = new Vector3(basePos.x + distanciaPatrulla, basePos.y, basePos.z);

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(izq, der);
        Gizmos.DrawSphere(izq, 0.12f);
        Gizmos.DrawSphere(der, 0.12f);
    }
}