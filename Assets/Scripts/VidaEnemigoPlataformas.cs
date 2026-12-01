using System.Collections;
using UnityEngine;

public class VidaEnemigoPlataformas : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private int vidaMaxima = 1;
    [SerializeField] private GameObject efectoMuerte;

    [Header("Flash rojo al recibir daño")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color colorFlashRojo = new Color(1f, 0.22f, 0.22f, 1f);
    [SerializeField] private float duracionFlash = 0.12f;

    private int vidaActual;
    private bool muerto;
    private Color colorOriginal;
    private Coroutine rutinaFlash;

    void Awake()
    {
        vidaActual = Mathf.Max(1, vidaMaxima);

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
            colorOriginal = spriteRenderer.color;
    }

    public void RecibirDano(int cantidad)
    {
        if (muerto || cantidad <= 0) return;

        vidaActual -= cantidad;

        if (spriteRenderer != null)
        {
            if (rutinaFlash != null)
                StopCoroutine(rutinaFlash);

            rutinaFlash = StartCoroutine(FlashRojo());
        }

        if (vidaActual <= 0)
        {
            vidaActual = 0;
            Morir();
        }
    }

    private IEnumerator FlashRojo()
    {
        spriteRenderer.color = colorFlashRojo;
        yield return new WaitForSeconds(duracionFlash);

        if (spriteRenderer != null && !muerto)
            spriteRenderer.color = colorOriginal;

        rutinaFlash = null;
    }

    public void Morir()
    {
        if (muerto) return;
        muerto = true;

        if (efectoMuerte != null)
            Instantiate(efectoMuerte, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}