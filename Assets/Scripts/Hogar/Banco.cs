using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Un banco del mapa. Si estás al lado y pulsas E, el personaje se sienta (con animación).
// Para levantarse: E otra vez o cualquier tecla de movimiento.
public class Banco : MonoBehaviour
{
    // static: las herramientas lo miran para no usarse mientras estás sentado
    public static bool sentado = false;

    private bool jugadorCerca = false;
    private bool enEsteBanco = false;   // true si el jugador está sentado en ESTE banco
    private bool moviendose = false;    // true mientras dura la animación de sentarse o levantarse
    private GameObject aviso;

    private Transform jugador;
    private SpriteRenderer srJugador;
    private Rigidbody2D rb;
    private PlayerMovement movimiento;
    private PlayerAnimacion animacion;

    void Start()
    {
        sentado = false;
        GameObject objJugador = GameObject.FindWithTag("Player");
        jugador = objJugador.transform;
        srJugador = objJugador.GetComponent<SpriteRenderer>();
        rb = objJugador.GetComponent<Rigidbody2D>();
        movimiento = objJugador.GetComponent<PlayerMovement>();
        animacion = objJugador.GetComponent<PlayerAnimacion>();
        aviso = AyudaUI.CrearAviso(transform, "E: sentarse");
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // juego en pausa

        aviso.SetActive(jugadorCerca && !sentado);
        if (moviendose) return;
        Keyboard teclado = Keyboard.current;

        if (enEsteBanco)
        {
            // Levantarse con E o al intentar moverse
            bool moverse = teclado.wKey.wasPressedThisFrame || teclado.aKey.wasPressedThisFrame || teclado.sKey.wasPressedThisFrame ||
                           teclado.dKey.wasPressedThisFrame || teclado.upArrowKey.wasPressedThisFrame || teclado.downArrowKey.wasPressedThisFrame ||
                           teclado.leftArrowKey.wasPressedThisFrame || teclado.rightArrowKey.wasPressedThisFrame;
            if (teclado.eKey.wasPressedThisFrame || moverse) StartCoroutine(Levantarse());
        }
        else if (jugadorCerca && !sentado && !InterfazAbierta.Alguna() && teclado.eKey.wasPressedThisFrame)
        {
            StartCoroutine(Sentarse());
        }
    }

    IEnumerator Sentarse()
    {
        moviendose = true;
        sentado = true;
        enEsteBanco = true;

        // El jugador deja de moverse solo y de chocar (va a ponerse encima del banco)
        movimiento.bloqueado = true;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        animacion.enabled = false;   // si no, PlayerAnimacion le volvería a poner el dibujo de pie
        srJugador.flipX = false;

        // Los dibujos de sentado del personaje elegido (Resources/Personajes/<carpeta>/sentado_0 y _1)
        string ruta = "Personajes/" + InstaladorHerramientas.carpetaPersonaje + "/";
        Sprite medio = Resources.Load<Sprite>(ruta + "sentado_0");
        Sprite sentadoDel = Resources.Load<Sprite>(ruta + "sentado_1");

        // 1. Va andando hasta el banco (0,25 segundos)
        // Un poquito por delante del banco, así se dibuja encima de él
        Vector3 inicio = jugador.position;
        Vector3 asiento = transform.position + new Vector3(0f, -0.05f, 0f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.25f;
            jugador.position = Vector3.Lerp(inicio, asiento, t);
            yield return null;
        }

        // 2. Se sienta: primero a medias y luego del todo
        srJugador.sprite = medio;
        yield return new WaitForSeconds(0.12f);
        srJugador.sprite = sentadoDel;

        moviendose = false;
    }

    IEnumerator Levantarse()
    {
        moviendose = true;
        string ruta = "Personajes/" + InstaladorHerramientas.carpetaPersonaje + "/";

        // 1. Se levanta (la animación al revés)
        srJugador.sprite = Resources.Load<Sprite>(ruta + "sentado_0");
        yield return new WaitForSeconds(0.12f);

        // 2. Se pone delante del banco y vuelve a moverse normal
        jugador.position = transform.position + new Vector3(0f, -0.7f, 0f);
        rb.simulated = true;
        animacion.enabled = true;
        movimiento.bloqueado = false;

        enEsteBanco = false;
        sentado = false;
        moviendose = false;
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
