using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class ControladorIntroVideo : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string nombreEscenaMenuPrincipal = "MenuPrincipal";
    public bool permitirSaltar = true;

    private bool yaCargando = false;

    void Start()
    {
        if (videoPlayer == null)
        {
            videoPlayer = GetComponent<VideoPlayer>();
        }

        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached += AlTerminarVideo;
        }
    }

    void Update()
    {
        if (yaCargando || !permitirSaltar) return;

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape))
        {
            CargarMenuPrincipal();
        }
    }

    private void AlTerminarVideo(VideoPlayer vp)
    {
        CargarMenuPrincipal();
    }

    public void CargarMenuPrincipal()
    {
        if (yaCargando) return;
        yaCargando = true;

        if (!string.IsNullOrEmpty(nombreEscenaMenuPrincipal))
        {
            SceneManager.LoadScene(nombreEscenaMenuPrincipal);
        }
    }

    void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= AlTerminarVideo;
        }
    }
}