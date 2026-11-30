using UnityEngine;
using UnityEngine.InputSystem;

// Un vecino que pasea por el pueblo. Camina a sitios al azar cerca de su casa, se para un rato y vuelve a andar.
// Si te acercas y pulsas E, se para, te mira y tenéis una conversación (cada vez una distinta).
public class NPC : MonoBehaviour
{
    public string nombre;
    public string carpeta;                  // sus dibujos están en Resources/NPCs/<carpeta>/
    public string[][] conversaciones;       // cada conversación es una lista de frases
    public float radio = 3f;                // lo lejos que se va de su sitio
    public float velocidad = 1.2f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Sprite[] abajo, arriba, lado;   // [0] quieto, [1] y [2] andando
    private Sprite[] actuales;

    private Vector3 casa;                   // el sitio alrededor del que pasea
    private Vector3 destino;
    private bool andando = false;
    private float espera;                   // segundos que le quedan parado
    private float tiempoAndando;
    private Vector3 posicionAntes;          // para saber si se ha quedado atascado
    private float contadorAtasco;

    private float contadorPasos;
    private int paso = 1;

    private bool jugadorCerca = false;
    private bool hablando = false;
    private int siguienteConversacion = 0;
    private GameObject aviso;
    private Transform jugador;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        jugador = GameObject.FindWithTag("Player").transform;

        abajo = Cuadros("abajo");
        arriba = Cuadros("arriba");
        lado = Cuadros("lado");
        actuales = abajo;
        sr.sprite = abajo[0];

        casa = transform.position;
        espera = Random.Range(0.5f, 3f);
        aviso = AyudaUI.CrearAviso(transform, "E: hablar con " + nombre);
    }

    Sprite[] Cuadros(string direccion)
    {
        string ruta = "NPCs/" + carpeta + "/" + direccion + "_";
        return new Sprite[] { Resources.Load<Sprite>(ruta + "0"), Resources.Load<Sprite>(ruta + "1"), Resources.Load<Sprite>(ruta + "2") };
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // juego en pausa

        // Cuando la conversación se cierra, vuelve a pasear
        if (hablando && !CajaDialogo.abierta)
        {
            hablando = false;
            espera = Random.Range(1f, 2f);
        }

        aviso.SetActive(jugadorCerca && !hablando && !InterfazAbierta.Alguna());
        if (jugadorCerca && !hablando && !InterfazAbierta.Alguna() && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Hablar();
        }

        Pasear();
        Animar();
    }

    void Hablar()
    {
        hablando = true;
        andando = false;
        rb.linearVelocity = Vector2.zero;

        // Se gira hacia el jugador
        Vector2 haciaJugador = jugador.position - transform.position;
        MirarHacia(haciaJugador);

        CajaDialogo.Abrir(nombre, abajo[0], conversaciones[siguienteConversacion]);
        siguienteConversacion = (siguienteConversacion + 1) % conversaciones.Length; // la próxima vez, otra
    }

    void Pasear()
    {
        if (hablando)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (!andando)
        {
            // Parado: cuando termina la espera, elige un sitio al azar cerca de su casa
            rb.linearVelocity = Vector2.zero;
            espera -= Time.deltaTime;
            if (espera <= 0f)
            {
                destino = casa + (Vector3)(Random.insideUnitCircle * radio);
                andando = true;
                tiempoAndando = 0f;
                contadorAtasco = 0f;
                posicionAntes = transform.position;
            }
            return;
        }

        Vector2 camino = destino - transform.position;
        tiempoAndando += Time.deltaTime;

        // Si se ha atascado contra algo (un árbol, una valla...), se para y luego elige otro sitio
        contadorAtasco += Time.deltaTime;
        if (contadorAtasco >= 0.5f)
        {
            bool atascado = Vector3.Distance(transform.position, posicionAntes) < 0.1f;
            posicionAntes = transform.position;
            contadorAtasco = 0f;
            if (atascado) camino = Vector2.zero;
        }

        if (camino.magnitude < 0.1f || tiempoAndando > 6f)
        {
            andando = false;
            espera = Random.Range(1.5f, 4f);
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = camino.normalized * velocidad;
    }

    void MirarHacia(Vector2 direccion)
    {
        if (Mathf.Abs(direccion.x) > Mathf.Abs(direccion.y))
        {
            actuales = lado;
            sr.flipX = direccion.x > 0; // el dibujo de lado mira a la izquierda
        }
        else if (direccion.y > 0)
        {
            actuales = arriba;
            sr.flipX = false;
        }
        else
        {
            actuales = abajo;
            sr.flipX = false;
        }
    }

    // Igual que PlayerAnimacion: quieto = dibujo 0; andando = se alternan el 1 y el 2
    void Animar()
    {
        Vector2 velocidadActual = rb.linearVelocity;
        if (velocidadActual.sqrMagnitude < 0.01f)
        {
            sr.sprite = actuales[0];
            return;
        }

        MirarHacia(velocidadActual);
        contadorPasos += Time.deltaTime;
        if (contadorPasos >= 0.2f)
        {
            contadorPasos = 0f;
            paso = (paso == 1) ? 2 : 1;
        }
        sr.sprite = actuales[paso];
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
