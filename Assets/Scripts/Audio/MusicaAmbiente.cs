using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class MusicaAmbiente : MonoBehaviour
{
    public const string MUSICA_MENU = "Audio/musica_menu";
    public const string MUSICA_TIENDA = "Audio/musica_tienda";
    public const string MUSICA_CUEVA = "Audio/musica_cueva";
    private static MusicaAmbiente instancia;
    private AudioSource fuente;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void IniciarMusica()
    {
        if (instancia == null)
        {
            new GameObject("Musica ambiente").AddComponent<MusicaAmbiente>();
        }
    }

    private void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);

        fuente = gameObject.AddComponent<AudioSource>();
        fuente.loop = true;
        fuente.playOnAwake = false;
        fuente.spatialBlend = 0f;
        fuente.volume = 0.45f;

        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        if (escena.name == "MenuScene")
        {
            Reproducir(MUSICA_MENU);
        }
        else if (escena.name == "Granja")
        {
            ReproducirMapa();
        }
    }

    public static void ReproducirMapa()
    {
        string ruta;
        switch (Mapas.elegido)
        {
            case -1:
                ruta = "Audio/Moonveil_Exploracion";
                break;
            case 0:
                ruta = "Audio/musica_navidad_trineo";
                break;
            case 1:
                ruta = "Audio/musica_fiesta";
                break;
            case 2:
                ruta = "Audio/musica_bosque_encantado";
                break;
            case 3:
                ruta = "Audio/musica_otono";
                break;
            default:
                Debug.LogWarning("No hay una música asignada al mapa " + Mapas.elegido + ".");
                ruta = "Audio/Moonveil_Exploracion";
                break;
        }

        Reproducir(ruta);
    }

    public static void Reproducir(string ruta)
    {
        if (instancia == null)
        {
            IniciarMusica();
        }

        if (instancia == null || instancia.fuente == null) return;

        AudioClip pista = Resources.Load<AudioClip>(ruta);
        if (pista == null)
        {
            Debug.LogError("No se ha encontrado la música en Resources/" + ruta + ".");
            return;
        }

        if (instancia.fuente.clip == pista && instancia.fuente.isPlaying) return;

        instancia.fuente.clip = pista;
        instancia.fuente.Play();
    }

    private void OnDestroy()
    {
        if (instancia == this)
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            instancia = null;
        }
    }
}
