using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicaAlActivar : MonoBehaviour
{
    [Header("Música al mostrarse este objeto")]
    [SerializeField] private AudioClip musicaAlActivar;
    [SerializeField] [Range(0f, 1f)] private float volumen = 0.75f;

    [Header("Opcional al desactivarse")]
    [SerializeField] private bool restaurarMusicaEscenaAlOcultar = false;

    void OnEnable()
    {
        if (musicaAlActivar != null && GestorAudio.Instancia != null)
        {
            GestorAudio.Instancia.ReproducirMusica(musicaAlActivar, volumen);
        }
    }

    void OnDisable()
    {
        if (restaurarMusicaEscenaAlOcultar && GestorAudio.Instancia != null)
        {
            GestorAudio.Instancia.AplicarMusicaDeEscena(SceneManager.GetActiveScene().name);
        }
    }
}