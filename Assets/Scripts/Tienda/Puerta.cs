using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Una puerta de la tienda. Si el jugador está delante y pulsa E, pasa al otro lado.
// Se usa dos veces: la puerta de fuera (para entrar) y la de dentro (para salir).
public class Puerta : MonoBehaviour
{
    public Vector3 destino;           // dónde aparece el jugador al cruzar
    public bool entrar = true;        // true = entra en la tienda, false = sale
    public string textoAviso = "E: entrar";
    public string musicaAlEntrar;

    // static: las dos puertas comparten este dato (el color de fondo de fuera)
    private static Color colorFondo;

    private Transform jugador;
    private bool jugadorCerca = false;
    private GameObject aviso;

    void Start()
    {
        jugador = GameObject.FindWithTag("Player").transform;

        // Cartel "E: entrar" abajo en la pantalla (empieza escondido)
        Color crema = new Color32(255, 243, 214, 255);
        Transform canvas = AyudaUI.CrearCanvas("CanvasPuerta", transform, 15);
        Image fondo = AyudaUI.CrearImagen("Aviso", canvas, Resources.Load<Sprite>("UI/panel_liso"), 3);
        AyudaUI.Colocar(fondo.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(220f, 50f));
        Text texto = AyudaUI.CrearTexto("Texto", fondo.transform, textoAviso, 18, crema);
        texto.alignment = TextAnchor.MiddleCenter;
        AyudaUI.Colocar(texto.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(220f, 50f));
        aviso = fondo.gameObject;
        aviso.SetActive(false);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // el juego está en pausa: no se hace nada

        aviso.SetActive(jugadorCerca);

        if (jugadorCerca && !InterfazAbierta.Alguna() && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Cruzar();
        }
    }

    // NUEVO (cargar partida): si se guardó dentro de un edificio, se entra por la puerta
    // cuyo destino está más cerca de donde estaba el jugador
    public static void EntrarCerca(Vector3 posicion)
    {
        Puerta mejor = null;
        foreach (Puerta puerta in FindObjectsByType<Puerta>(FindObjectsSortMode.None))
        {
            if (!puerta.entrar) continue;
            if (mejor == null || Vector3.Distance(puerta.destino, posicion) < Vector3.Distance(mejor.destino, posicion)) mejor = puerta;
        }
        if (mejor != null)
        {
            if (mejor.jugador == null) mejor.jugador = GameObject.FindWithTag("Player").transform;
            mejor.Cruzar();
        }
    }

    // NUEVO (desmayo): sale del edificio por la puerta de salida más cercana al jugador
    public static void SalirCerca(Vector3 posicion)
    {
        Puerta mejor = null;
        foreach (Puerta puerta in FindObjectsByType<Puerta>(FindObjectsSortMode.None))
        {
            if (puerta.entrar) continue;
            if (mejor == null || Vector3.Distance(puerta.transform.position, posicion) < Vector3.Distance(mejor.transform.position, posicion)) mejor = puerta;
        }
        if (mejor != null)
        {
            if (mejor.jugador == null) mejor.jugador = GameObject.FindWithTag("Player").transform;
            mejor.Cruzar();
        }
    }

    void Cruzar()
    {
        jugadorCerca = false;
        jugador.position = destino;   // movemos al jugador al otro lado

        Camera camara = Camera.main;

        if (entrar)
        {
            // Guardamos el color de fondo de fuera y dentro lo ponemos negro (lo que hay alrededor de la sala se ve negro)
            colorFondo = camara.backgroundColor;
            camara.backgroundColor = Color.black;
        }
        else
        {
            camara.backgroundColor = colorFondo; // fuera: el color de antes
        }

        // Ponemos la cámara encima del jugador de golpe (si no, se iría deslizando por todo el mapa).
        // Después CameraFollow la sigue moviendo como siempre.
        camara.transform.position = new Vector3(destino.x, destino.y, -10f);

        if (entrar && !string.IsNullOrEmpty(musicaAlEntrar))
        {
            MusicaAmbiente.Reproducir(musicaAlEntrar);
        }
        else if (!entrar)
        {
            MusicaAmbiente.ReproducirMapa();
        }
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Player")) jugadorCerca = true;
    }

    void OnTriggerExit2D(Collider2D otro)
    {
        if (otro.CompareTag("Player")) jugadorCerca = false;
    }
}
