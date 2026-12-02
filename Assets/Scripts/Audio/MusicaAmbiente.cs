using UnityEngine;

public sealed class MusicaAmbiente : MonoBehaviour
{
    private const string RutaMusica = "Audio/Moonveil_Exploracion";
    private static MusicaAmbiente instancia;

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

        AudioClip musica = Resources.Load<AudioClip>(RutaMusica);
        if (musica == null)
        {
            Debug.LogError("No se ha encontrado la musica ambiente en Resources/" + RutaMusica + ".", this);
            return;
        }

        AudioSource fuente = gameObject.AddComponent<AudioSource>();
        fuente.clip = musica;
        fuente.loop = true;
        fuente.playOnAwake = false;
        fuente.spatialBlend = 0f;
        fuente.volume = 0.45f;
        fuente.Play();
    }

    private void OnDestroy()
    {
        if (instancia == this)
        {
            instancia = null;
        }
    }
}
