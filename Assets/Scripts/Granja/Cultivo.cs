using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Una zanahoria que crece sola y se cosecha pulsando E cuando el jugador está al lado.
public class Cultivo : MonoBehaviour
{
    // NUEVO: lista con todas las zanahorias de la escena (la usan las herramientas para encontrarlas)
    public static List<Cultivo> todos = new List<Cultivo>();

    public Sprite[] fases;          // 0 semilla, 1 brote, 2 creciendo, 3 madura
    public int faseActual = 0;
    public float tiempoPorFase = 5f;

    private SpriteRenderer sr;
    private float contador = 0f;
    private bool jugadorCerca = false;
    private float tiempoRegado = 0f;  // NUEVO: segundos que le quedan regada

    void OnEnable()
    {
        todos.Add(this);
    }

    void OnDisable()
    {
        todos.Remove(this);
    }

    // NUEVO: la regadera llama a este método. Mientras está regada crece el doble de rápido.
    public void Regar(float segundos)
    {
        tiempoRegado = segundos;
    }

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = fases[faseActual];
    }

    // NUEVO (cargar partida): deja la zanahoria en la fase guardada
    public void PonerFase(int fase)
    {
        faseActual = Mathf.Clamp(fase, 0, fases.Length - 1);
        contador = 0f;
        GetComponent<SpriteRenderer>().sprite = fases[faseActual];
    }

    void Update()
    {
        // Crecer: cada cierto tiempo pasa a la siguiente fase
        if (tiempoRegado > 0f) tiempoRegado -= Time.deltaTime;

        if (faseActual < fases.Length - 1)
        {
            if (tiempoRegado > 0f) contador += Time.deltaTime * 2f; // NUEVO: regada crece x2
            else contador += Time.deltaTime;
            if (contador >= tiempoPorFase)
            {
                contador = 0f;
                faseActual++;
                sr.sprite = fases[faseActual];
            }
        }

        // Cosechar: solo si está madura y el jugador está cerca
        if (Time.timeScale > 0f && jugadorCerca && faseActual == fases.Length - 1 &&
            Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            ControladorJuego.zanahorias++;
            ControladorJuego.semillas++;  // NUEVO: al cosechar recuperamos una semilla
            ObjetoRecogible.Soltar("Zanahoria", 1, transform.position + new Vector3(0f, 0.3f, 0f)); // NUEVO: salta y vuela a la mochila
            faseActual = 0;           // se vuelve a plantar
            sr.sprite = fases[0];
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
