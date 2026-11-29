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

    [Header("Frases y siguiente escena")]
    [TextArea(3, 5)]
    public string fraseInicialMakelele = "Como te iba contando, necesito tu ayuda para recuperarlo antes que los monos de la aldea lo averiguen y me echen la culpa. Podrias ayudarme?";

    [TextArea(2, 4)]
    public string fraseInsistenciaMakelele = "Porfi, porfi... no me dejes tirado ahora. Me ayudaras?";

    [TextArea(2, 4)]
    public string fraseAlAceptar = "Sabia que podia contar contigo! Vamos a por ellos!";

    public string nombreEscenaSiguiente = "FasePlataformas";
    public float esperaTrasAceptar = 1.5f;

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
        rutinaActual = StartCoroutine(SecuenciaDialogo(fraseInicialMakelele));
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
        rutinaActual = StartCoroutine(SecuenciaDialogo(fraseInsistenciaMakelele));
    }

    private void ReproducirAnimacion(Animator anim, string nombreClip)
    {
        if (anim != null && !string.IsNullOrEmpty(nombreClip))
        {
            anim.Play(nombreClip, 0, 0f);
        }
    }

    private IEnumerator SecuenciaDialogo(string frase)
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

        MostrarBotonesRespuesta();
    }

    private IEnumerator SecuenciaAceptar()
    {
        if (bocadillo != null) bocadillo.SetActive(true);
        if (textoDialogo != null)
        {
            yield return StartCoroutine(EscribirTexto(textoDialogo, fraseAlAceptar));
        }

        yield return new WaitForSeconds(esperaTrasAceptar);
        SceneManager.LoadScene(nombreEscenaSiguiente);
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