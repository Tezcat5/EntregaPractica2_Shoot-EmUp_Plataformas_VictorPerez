using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorPrologo : MonoBehaviour
{
    [Header("Resumen inicial")]
    public TextMeshProUGUI textoResumen;
    public GameObject botonContinuar;
    public float velocidadLetra = 0.04f;

    [Header("Pantalla de Diálogo (Makelele y DK)")]
    public GameObject fondoDialogo;
    public GameObject bocadillo;
    public TextMeshProUGUI textoDialogo;
    public float retrasoBocadillo = 1.2f;

    [Header("Animaciones de Personajes")]
    public Animator animatorDonkey;
    public string clipDkIdle = "DK idle menu";
    public string clipDkSi = "DK Si";
    public string clipDkNo = "DK no";

    public Animator animatorMakelele;
    public string clipMakeleleLlorar = "MakeleleLlorar";
    public string clipMakeleleContento = "MakeleleContento";

    [Header("Botones de respuesta")]
    public GameObject botonSi;
    public GameObject botonNo;

    [Header("Cuenta atrás final y movimiento")]
    public GameObject pantallaCuentaAtras;
    public RectTransform contenedorMovilCuentaAtras;
    public TextMeshProUGUI textoCuentaAtras;
    public float tiempoEntreNumeros = 0.75f;
    public string textoFinalCuentaAtras = "¡YAA!";
    public float distanciaFueraPantalla = 1400f;
    public float duracionDesplazamiento = 0.45f;

    [Header("Frases y siguiente escena")]
    [TextArea(3, 5)]
    public string fraseInicialMakelele = "Como te iba contando, necesito tu ayuda para recuperarlo antes que los monos de la aldea lo averiguen y me echen la culpa. Podrias ayudarme?";

    [TextArea(2, 4)]
    public string fraseInsistenciaMakelele = "Porfi, porfi... no me dejes tirado ahora. Me ayudaras?";

    [TextArea(2, 5)]
    public string fraseAlAceptar = "Sabia que podia contar contigo! Vamos a por ellos! Te dejare mi nave de cosechar para llegar a la isla de esos maleantes.";

    public string nombreEscenaSiguiente = "FasePlataformas";
    public float esperaTrasAceptar = 1.2f;

    private string textoCompletoResumen;
    private Coroutine rutinaActual;
    private bool escribiendoResumen = false;
    private bool aceptado = false;

    void Start()
    {
        if (botonContinuar != null) botonContinuar.SetActive(false);
        if (fondoDialogo != null) fondoDialogo.SetActive(false);
        if (bocadillo != null) bocadillo.SetActive(false);
        if (textoDialogo != null) textoDialogo.text = "";
        if (pantallaCuentaAtras != null) pantallaCuentaAtras.SetActive(false);
        OcultarBotonesRespuesta();

        if (textoResumen != null)
        {
            textoCompletoResumen = textoResumen.text;
            rutinaActual = StartCoroutine(EscribirTexto(textoResumen, textoCompletoResumen, alTerminar: () =>
            {
                escribiendoResumen = false;
                if (botonContinuar != null) botonContinuar.SetActive(true);
            }));
            escribiendoResumen = true;
        }
    }

    void Update()
    {
        if (escribiendoResumen && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
        {
            if (rutinaActual != null) StopCoroutine(rutinaActual);
            if (textoResumen != null) textoResumen.text = textoCompletoResumen;
            escribiendoResumen = false;
            if (botonContinuar != null) botonContinuar.SetActive(true);
        }
    }

    public void AlPulsarContinuar()
    {
        if (textoResumen != null) textoResumen.gameObject.SetActive(false);
        if (botonContinuar != null) botonContinuar.SetActive(false);
        OcultarBotonesRespuesta();

        if (fondoDialogo != null) fondoDialogo.SetActive(true);
        if (bocadillo != null) bocadillo.SetActive(false);
        if (textoDialogo != null) textoDialogo.text = "";

        ReproducirAnimacion(animatorDonkey, clipDkIdle);
        ReproducirAnimacion(animatorMakelele, clipMakeleleLlorar);

        if (rutinaActual != null) StopCoroutine(rutinaActual);
        rutinaActual = StartCoroutine(SecuenciaDialogo(fraseInicialMakelele, volverDkAIdleAlFinal: false, clipGestoDk: null));
    }

    public void AlPulsarSi()
    {
        if (aceptado) return;
        aceptado = true;
        OcultarBotonesRespuesta();

        ReproducirAnimacion(animatorDonkey, clipDkSi);
        ReproducirAnimacion(animatorMakelele, clipMakeleleContento);

        if (rutinaActual != null) StopCoroutine(rutinaActual);
        rutinaActual = StartCoroutine(SecuenciaAceptar());
    }

    public void AlPulsarNo()
    {
        if (aceptado) return;
        OcultarBotonesRespuesta();

        ReproducirAnimacion(animatorDonkey, clipDkNo);
        ReproducirAnimacion(animatorMakelele, clipMakeleleLlorar);

        if (rutinaActual != null) StopCoroutine(rutinaActual);
        rutinaActual = StartCoroutine(SecuenciaDialogo(fraseInsistenciaMakelele, volverDkAIdleAlFinal: true, clipGestoDk: clipDkNo));
    }

    private void ReproducirAnimacion(Animator anim, string nombreClip)
    {
        if (anim != null && !string.IsNullOrEmpty(nombreClip))
        {
            anim.Play(nombreClip, 0, 0f);
        }
    }

    private float ObtenerDuracionClip(Animator anim, string nombreClip)
    {
        if (anim == null || anim.runtimeAnimatorController == null || string.IsNullOrEmpty(nombreClip))
            return 0f;

        foreach (AnimationClip clip in anim.runtimeAnimatorController.animationClips)
        {
            if (clip != null && clip.name == nombreClip)
            {
                return clip.length;
            }
        }
        return 0f;
    }

    private IEnumerator SecuenciaDialogo(string frase, bool volverDkAIdleAlFinal, string clipGestoDk)
    {
        if (!bocadillo.activeSelf)
        {
            yield return new WaitForSeconds(retrasoBocadillo);
            if (bocadillo != null) bocadillo.SetActive(true);
        }

        if (textoDialogo != null)
        {
            yield return StartCoroutine(EscribirTexto(textoDialogo, frase));
        }

        if (volverDkAIdleAlFinal)
        {
            float duracionGesto = ObtenerDuracionClip(animatorDonkey, clipGestoDk);
            if (duracionGesto > 0f)
            {
                yield return new WaitForSeconds(duracionGesto);
            }
            ReproducirAnimacion(animatorDonkey, clipDkIdle);
        }

        ReproducirAnimacion(animatorMakelele, clipMakeleleLlorar);
        MostrarBotonesRespuesta();
    }

    private IEnumerator SecuenciaAceptar()
    {
        if (bocadillo != null) bocadillo.SetActive(true);

        float duracionSi = ObtenerDuracionClip(animatorDonkey, clipDkSi);
        float esperaPrevia = Mathf.Max(esperaTrasAceptar, duracionSi);

        if (textoDialogo != null)
        {
            yield return StartCoroutine(EscribirTexto(textoDialogo, fraseAlAceptar));
        }

        if (esperaPrevia > 0f)
        {
            yield return new WaitForSeconds(esperaPrevia);
        }

        if (pantallaCuentaAtras != null)
        {
            pantallaCuentaAtras.SetActive(true);

            if (contenedorMovilCuentaAtras != null)
            {
                Vector2 posInicial = contenedorMovilCuentaAtras.anchoredPosition;
                posInicial.x = -distanciaFueraPantalla;
                contenedorMovilCuentaAtras.anchoredPosition = posInicial;

                if (textoCuentaAtras != null) textoCuentaAtras.text = "";

                yield return StartCoroutine(MoverHorizontal(contenedorMovilCuentaAtras, -distanciaFueraPantalla, 0f, duracionDesplazamiento));
            }

            if (textoCuentaAtras != null)
            {
                string[] pasos = { "3", "2", "1", textoFinalCuentaAtras };
                foreach (string paso in pasos)
                {
                    textoCuentaAtras.text = paso;
                    yield return new WaitForSeconds(tiempoEntreNumeros);
                }
            }

            if (contenedorMovilCuentaAtras != null)
            {
                yield return StartCoroutine(MoverHorizontal(contenedorMovilCuentaAtras, 0f, distanciaFueraPantalla, duracionDesplazamiento));
            }

            pantallaCuentaAtras.SetActive(false);
        }

        SceneManager.LoadScene(nombreEscenaSiguiente);
    }

    private IEnumerator MoverHorizontal(RectTransform rect, float origenX, float destinoX, float duracion)
    {
        if (duracion <= 0f)
        {
            Vector2 posDirecta = rect.anchoredPosition;
            posDirecta.x = destinoX;
            rect.anchoredPosition = posDirecta;
            yield break;
        }

        float tiempo = 0f;
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracion);
            float suave = Mathf.SmoothStep(0f, 1f, t);
            Vector2 pos = rect.anchoredPosition;
            pos.x = Mathf.Lerp(origenX, destinoX, suave);
            rect.anchoredPosition = pos;
            yield return null;
        }

        Vector2 posFinal = rect.anchoredPosition;
        posFinal.x = destinoX;
        rect.anchoredPosition = posFinal;
    }

    private IEnumerator EscribirTexto(TextMeshProUGUI destino, string frase, System.Action alTerminar = null)
    {
        destino.text = "";
        foreach (char letra in frase)
        {
            destino.text += letra;
            yield return new WaitForSeconds(velocidadLetra);
        }
        alTerminar?.Invoke();
    }

    private void MostrarBotonesRespuesta()
    {
        if (botonSi != null) botonSi.SetActive(true);
        if (botonNo != null) botonNo.SetActive(true);
    }

    private void OcultarBotonesRespuesta()
    {
        if (botonSi != null) botonSi.SetActive(false);
        if (botonNo != null) botonNo.SetActive(false);
    }
}