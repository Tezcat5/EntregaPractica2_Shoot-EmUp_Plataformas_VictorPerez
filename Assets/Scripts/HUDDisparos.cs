using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class HUDDisparos : MonoBehaviour
{
    [Header("Referencia al Jugador")]
    [SerializeField] private DisparoJugador disparoJugador;

    [Header("Ajuste de destello al usar ataque válido")]
    [SerializeField] private float duracionDestello = 0.12f;

    [Header("UI Barra Especial (Diddy Kong - Tecla E)")]
    [SerializeField] private Image rellenoBarraDiddy;
    [SerializeField] private TextMeshProUGUI textoDiddyListo;
    [SerializeField] private Color colorCargando = Color.yellow;
    [SerializeField] private Color colorListo = Color.green;
    [SerializeField] private Image imagenTeclaDiddy;
    [SerializeField] private Sprite spriteEAzul;
    [SerializeField] private Sprite spriteERoja;

    [Header("UI Timer y Tecla de la Bomba (Tecla Q)")]
    [SerializeField] private TextMeshProUGUI textoTimerBomba;
    [SerializeField] private Image iconoBomba;
    [SerializeField] private Image imagenTeclaBomba;
    [SerializeField] private Sprite spriteQAzul;
    [SerializeField] private Sprite spriteQRoja;

    [Header("UI Tecla Disparo Ligero (Space - Opcional)")]
    [SerializeField] private Image imagenTeclaFuego;
    [SerializeField] private Sprite spriteSpaceNormal;
    [SerializeField] private Sprite spriteSpaceColor;

    private float timerDestelloDiddy;
    private float timerDestelloBomba;
    private float timerDestelloFuego;

    void OnEnable()
    {
        if (disparoJugador == null) return;
        disparoJugador.OnDisparoLigeroEjecutado += ActivarDestelloFuego;
        disparoJugador.OnBombaEjecutada += ActivarDestelloBomba;
        disparoJugador.OnEspecialEjecutado += ActivarDestelloDiddy;
    }

    void OnDisable()
    {
        if (disparoJugador == null) return;
        disparoJugador.OnDisparoLigeroEjecutado -= ActivarDestelloFuego;
        disparoJugador.OnBombaEjecutada -= ActivarDestelloBomba;
        disparoJugador.OnEspecialEjecutado -= ActivarDestelloDiddy;
    }

    private void ActivarDestelloFuego() => timerDestelloFuego = duracionDestello;
    private void ActivarDestelloBomba() => timerDestelloBomba = duracionDestello;
    private void ActivarDestelloDiddy() => timerDestelloDiddy = duracionDestello;

    void Update()
    {
        if (disparoJugador == null) return;

        if (timerDestelloDiddy > 0f) timerDestelloDiddy -= Time.deltaTime;
        if (timerDestelloBomba > 0f) timerDestelloBomba -= Time.deltaTime;
        if (timerDestelloFuego > 0f) timerDestelloFuego -= Time.deltaTime;

        bool pulsandoDiddy =
            (Keyboard.current != null && Keyboard.current.eKey.isPressed) ||
            Input.GetKey(KeyCode.E);

        bool pulsandoBomba =
            (Keyboard.current != null && Keyboard.current.qKey.isPressed) ||
            (Mouse.current != null && Mouse.current.rightButton.isPressed) ||
            Input.GetKey(KeyCode.Q) ||
            Input.GetMouseButton(1);

        bool pulsandoFuego =
            (Keyboard.current != null && Keyboard.current.spaceKey.isPressed) ||
            (Mouse.current != null && Mouse.current.leftButton.isPressed) ||
            Input.GetKey(KeyCode.Space) ||
            Input.GetMouseButton(0);

        // 1. Actualizar barra y tecla de Diddy Kong (E)
        if (rellenoBarraDiddy != null)
        {
            rellenoBarraDiddy.fillAmount = disparoJugador.PorcentajeCargaEspecial;
            if (rellenoBarraDiddy.type == Image.Type.Simple)
            {
                rellenoBarraDiddy.color = disparoJugador.EspecialListo ? colorListo : colorCargando;
            }
        }

        if (textoDiddyListo != null)
        {
            textoDiddyListo.text = disparoJugador.EspecialListo ? "¡DIDDY LISTO! [E]" : "Cargando...";
        }

        if (imagenTeclaDiddy != null)
        {
            // Se enciende en roja solo si está listo y estás pulsando E (o justo al lanzarlo), y vuelve a azul al soltar/gastarlo
            bool encenderE = (pulsandoDiddy && disparoJugador.EspecialListo) || timerDestelloDiddy > 0f;
            imagenTeclaDiddy.sprite = encenderE ? spriteERoja : spriteEAzul;
        }

        // 2. Actualizar Bomba (timer, icono opcional Filled y tecla Q)
        if (textoTimerBomba != null)
        {
            if (disparoJugador.BombaLista)
            {
                textoTimerBomba.text = "BOMBA [Q]";
                textoTimerBomba.color = Color.green;
            }
            else
            {
                textoTimerBomba.text = disparoJugador.TiempoRestanteBomba.ToString("F1") + "s";
                textoTimerBomba.color = Color.red;
            }
        }

        if (iconoBomba != null)
        {
            if (iconoBomba.type == Image.Type.Filled)
            {
                iconoBomba.fillAmount = disparoJugador.PorcentajeCargaBomba;
            }
            iconoBomba.color = disparoJugador.BombaLista ? Color.white : new Color(1f, 1f, 1f, 0.45f);
        }

        if (imagenTeclaBomba != null)
        {
            // Se enciende en roja solo si estás pulsando Q y se puede usar (o justo al lanzarla), y se apaga al soltar/en cooldown
            bool encenderQ = (pulsandoBomba && disparoJugador.BombaLista) || timerDestelloBomba > 0f;
            imagenTeclaBomba.sprite = encenderQ ? spriteQRoja : spriteQAzul;
        }

        // 3. Disparo ligero (Space): se enciende solo al disparar válido y vuelve al soltar/terminar destello
        if (imagenTeclaFuego != null && spriteSpaceNormal != null && spriteSpaceColor != null)
        {
            bool encenderSpace = pulsandoFuego && timerDestelloFuego > 0f;
            imagenTeclaFuego.sprite = encenderSpace ? spriteSpaceColor : spriteSpaceNormal;
        }
    }
}