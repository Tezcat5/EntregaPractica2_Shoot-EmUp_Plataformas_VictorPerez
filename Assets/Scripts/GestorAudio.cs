using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorAudio : MonoBehaviour
{
    [Serializable]
    public class EntradaSonido
    {
        public string nombre;
        public AudioClip clip;
        [Range(0f, 1.5f)] public float volumen = 1f;
    }

    [Serializable]
    public class MusicaPorEscena
    {
        public string nombreEscena;
        public AudioClip musica;
        [Range(0f, 1f)] public float volumen = 0.65f;
    }

    public static GestorAudio Instancia { get; private set; }

    [Header("Fuentes de audio (se crean solas si las dejas vacías)")]
    [SerializeField] private AudioSource fuenteMusica;
    [SerializeField] private AudioSource fuenteSFX;

    [Header("Música automática por escena")]
    [SerializeField] private List<MusicaPorEscena> musicasEscenas = new List<MusicaPorEscena>();

    [Header("Catálogo global de SFX (menús, balas, jefe, plataformas...)")]
    [SerializeField] private List<EntradaSonido> catalogoSFX = new List<EntradaSonido>();

    private readonly Dictionary<string, EntradaSonido> mapaSFX = new Dictionary<string, EntradaSonido>(StringComparer.OrdinalIgnoreCase);

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);

        ConfigurarFuentes();
        ConstruirMapaSFX();
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
    }

    void Start()
    {
        AplicarMusicaDeEscena(SceneManager.GetActiveScene().name);
    }

    private void ConfigurarFuentes()
    {
        if (fuenteMusica == null)
        {
            fuenteMusica = gameObject.AddComponent<AudioSource>();
            fuenteMusica.loop = true;
            fuenteMusica.playOnAwake = false;
        }

        if (fuenteSFX == null)
        {
            fuenteSFX = gameObject.AddComponent<AudioSource>();
            fuenteSFX.loop = false;
            fuenteSFX.playOnAwake = false;
        }
    }

    private void ConstruirMapaSFX()
    {
        mapaSFX.Clear();
        for (int i = 0; i < catalogoSFX.Count; i++)
        {
            EntradaSonido entrada = catalogoSFX[i];
            if (entrada != null && !string.IsNullOrWhiteSpace(entrada.nombre) && entrada.clip != null)
            {
                mapaSFX[entrada.nombre.Trim()] = entrada;
            }
        }
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        AplicarMusicaDeEscena(escena.name);
    }

    public void AplicarMusicaDeEscena(string nombreEscena)
    {
        for (int i = 0; i < musicasEscenas.Count; i++)
        {
            if (string.Equals(musicasEscenas[i].nombreEscena, nombreEscena, StringComparison.OrdinalIgnoreCase))
            {
                ReproducirMusica(musicasEscenas[i].musica, musicasEscenas[i].volumen);
                return;
            }
        }
    }

    public void ReproducirMusica(AudioClip clip, float volumen = 0.65f)
    {
        if (fuenteMusica == null || clip == null) return;
        if (fuenteMusica.clip == clip && fuenteMusica.isPlaying) return;

        fuenteMusica.clip = clip;
        fuenteMusica.volume = volumen;
        fuenteMusica.loop = true;
        fuenteMusica.Play();
    }

    public void DetenerMusica()
    {
        if (fuenteMusica != null)
        {
            fuenteMusica.Stop();
            fuenteMusica.clip = null;
        }
    }

    public void ReproducirSFX(string nombreSonido, float multiplicadorVolumen = 1f)
    {
        if (fuenteSFX == null || string.IsNullOrWhiteSpace(nombreSonido)) return;

        if (mapaSFX.TryGetValue(nombreSonido.Trim(), out EntradaSonido entrada) && entrada.clip != null)
        {
            fuenteSFX.PlayOneShot(entrada.clip, entrada.volumen * multiplicadorVolumen);
        }
    }

    public void ReproducirClipDirecto(AudioClip clip, float volumen = 1f)
    {
        if (fuenteSFX != null && clip != null)
        {
            fuenteSFX.PlayOneShot(clip, volumen);
        }
    }
}