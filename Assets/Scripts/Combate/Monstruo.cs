using System.Collections.Generic;
using UnityEngine;

// Un monstruo de la mina. Hay cuatro tipos (ver Crear): las babosas avanzan a saltos y el murciélago vuela.
// Pasea al azar y, si el jugador se acerca, lo persigue. Si lo toca, le quita vida.
// Cuanto más hondo es el nivel de la mina, más vida, más daño y más velocidad tiene.
public class Monstruo : MonoBehaviour
{
    // NUEVO: lista con todos los monstruos (para saber si alguno persigue al jugador)
    public static List<Monstruo> todos = new List<Monstruo>();

    public int vidaMaxima = 4;
    public int vida = 4;
    public int dano = 1;
    public float velocidad = 2f;
    public float vision = 5f;          // a esta distancia empieza a perseguir
    public int monedas = 2;            // las que da al morir
    public bool vuela = false;         // murciélago: se mueve sin parar haciendo ondas
    public Sprite[] fotogramas;        // [0] normal, [1] saltando / alas abajo
    public Vector3 centroSala;         // solo se mueve si el jugador está dentro de la mina

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Transform jugador;
    private bool persiguiendo = false;
    private float reloj = 0f;          // tiempo hasta el siguiente salto o cambio de dirección
    private float aturdido = 0f;       // después de un golpe sale despedido y no se mueve
    private float destello = 0f;       // se pone rojo un momento al recibir un golpe
    private Vector2 direccion;
    private bool muerto = false;

    private Transform barraVida;       // barrita encima de la cabeza (sale al recibir un golpe)
    private Transform rellenoVida;

    // ---------------- Crear un monstruo ----------------

    // tipo: "babosa_verde", "babosa_azul", "babosa_roja" o "murcielago". nivel: el nivel de la mina.
    public static Monstruo Crear(string tipo, Vector3 posicion, int nivel, Vector3 centroSala)
    {
        GameObject obj = new GameObject("Monstruo_" + tipo);
        obj.transform.position = posicion;
        Monstruo m = obj.AddComponent<Monstruo>();
        m.centroSala = centroSala;
        m.fotogramas = new Sprite[] { Resources.Load<Sprite>("Combate/" + tipo + "_0"), Resources.Load<Sprite>("Combate/" + tipo + "_1") };

        // Valores de cada tipo en el nivel 1
        switch (tipo)
        {
            case "babosa_verde": m.vidaMaxima = 4;  m.dano = 1; m.velocidad = 2.2f; m.monedas = 2; break;
            case "babosa_azul":  m.vidaMaxima = 7;  m.dano = 1; m.velocidad = 2.6f; m.monedas = 4; break;
            case "babosa_roja":  m.vidaMaxima = 12; m.dano = 2; m.velocidad = 3.0f; m.monedas = 7; break;
            case "murcielago":   m.vidaMaxima = 5;  m.dano = 1; m.velocidad = 3.2f; m.monedas = 5; m.vuela = true; m.vision = 6f; break;
        }

        // Cuanto más hondo, más duro: +15 % de vida por nivel, +1 de daño cada 6 niveles y un poco más rápido
        m.vidaMaxima = Mathf.RoundToInt(m.vidaMaxima * (1f + (nivel - 1) * 0.15f));
        m.vida = m.vidaMaxima;
        m.dano += (nivel - 1) / 6;
        m.velocidad *= 1f + Mathf.Min(nivel, 10) * 0.03f;
        m.monedas += nivel / 2;
        return m;
    }

    void Start()
    {
        sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = fotogramas[0];

        rb = gameObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.linearDamping = 4f;   // al dejar de empujarlo se frena solo

        // Collider en los pies (como el jugador): choca con las rocas, las paredes y el jugador
        CircleCollider2D col = gameObject.AddComponent<CircleCollider2D>();
        col.radius = 0.32f;
        col.offset = new Vector2(0f, vuela ? 0.4f : 0.3f);

        jugador = GameObject.FindWithTag("Player").transform;
        reloj = Random.Range(0.3f, 1.2f);
        CrearBarraVida();
    }

    void OnEnable() { todos.Add(this); }
    void OnDisable() { todos.Remove(this); }

    public static bool AlguienPersigue()
    {
        foreach (Monstruo m in todos) if (m.persiguiendo) return true;
        return false;
    }

    // ---------------- Moverse ----------------

    void Update()
    {
        if (Time.timeScale == 0f || muerto) return;

        // El color rojo del golpe se va pasando
        destello = Mathf.MoveTowards(destello, 0f, Time.deltaTime * 4f);
        sr.color = Color.Lerp(Color.white, new Color(1f, 0.3f, 0.3f), destello);

        // Solo hacen algo si el jugador está dentro de la mina (y no desmayado)
        bool jugadorDentro = Vector3.Distance(jugador.position, centroSala) < 12f && !Vida.desmayado;
        float distancia = Vector2.Distance(jugador.position, transform.position);
        persiguiendo = jugadorDentro && distancia < vision;
        if (!jugadorDentro) { rb.linearVelocity = Vector2.zero; return; }

        if (aturdido > 0f) { aturdido -= Time.deltaTime; return; }

        if (vuela) Volar(distancia);
        else Saltar();
    }

    // Babosa: salta un momento hacia su objetivo, descansa y vuelve a saltar
    void Saltar()
    {
        reloj -= Time.deltaTime;
        if (reloj > 0f) return;

        if (sr.sprite == fotogramas[1])
        {
            // Termina el salto: se aplasta y descansa
            sr.sprite = fotogramas[0];
            rb.linearVelocity = Vector2.zero;
            reloj = persiguiendo ? Random.Range(0.35f, 0.6f) : Random.Range(0.8f, 1.8f);
        }
        else
        {
            // Empieza un salto: hacia el jugador si lo persigue, si no hacia un lado al azar
            direccion = persiguiendo ? (Vector2)(jugador.position - transform.position).normalized : Random.insideUnitCircle.normalized;
            sr.sprite = fotogramas[1];
            sr.flipX = direccion.x < 0f;
            rb.linearVelocity = direccion * velocidad * (persiguiendo ? 1.6f : 0.8f);
            reloj = 0.35f;
        }
    }

    // Murciélago: va siempre moviendo las alas y hace ondas mientras persigue
    void Volar(float distancia)
    {
        sr.sprite = fotogramas[Mathf.Repeat(Time.time * 7f, 1f) < 0.5f ? 0 : 1];

        reloj -= Time.deltaTime;
        if (persiguiendo)
        {
            direccion = (jugador.position - transform.position).normalized;
            Vector2 lado = new Vector2(-direccion.y, direccion.x);
            rb.linearVelocity = (direccion + lado * Mathf.Sin(Time.time * 6f) * 0.8f) * velocidad;
        }
        else
        {
            if (reloj <= 0f) { direccion = Random.insideUnitCircle.normalized; reloj = Random.Range(0.8f, 1.6f); }
            rb.linearVelocity = direccion * velocidad * 0.5f;
        }
        sr.flipX = rb.linearVelocity.x < 0f;
    }

    // Si toca al jugador, le quita vida (Vida se encarga de que no sea en cada frame)
    void OnCollisionStay2D(Collision2D choque)
    {
        if (!muerto && aturdido <= 0f && choque.collider.CompareTag("Player") && Vida.instancia != null)
        {
            Vida.instancia.RecibirDano(dano, transform.position);
        }
    }

    // ---------------- Recibir golpes ----------------

    public void RecibirGolpe(int cantidad, Vector2 desde, bool critico)
    {
        if (muerto) return;

        vida -= cantidad;
        destello = 1f;
        aturdido = 0.3f;
        rb.linearVelocity = desde.normalized * 7f;   // sale despedido
        if (Vida.instancia != null) Vida.instancia.MarcarCombate();

        TextoFlotante.Crear(critico ? "¡Crítico! " + cantidad : cantidad.ToString(), transform.position + new Vector3(0f, 1.2f, 0f));

        barraVida.gameObject.SetActive(true);
        rellenoVida.localScale = new Vector3(Mathf.Max(0f, (float)vida / vidaMaxima), 1f, 1f);

        if (vida <= 0) Morir();
    }

    void Morir()
    {
        muerto = true;
        persiguiendo = false;
        GetComponent<Collider2D>().enabled = false;
        rb.linearVelocity = Vector2.zero;
        barraVida.gameObject.SetActive(false);

        // Recompensa: monedas directamente y, a veces, un mineral que vuela a la mochila
        ControladorJuego.monedas += monedas;
        TextoFlotante.Crear("+" + monedas + " monedas", transform.position + new Vector3(0f, 1.8f, 0f));
        if (Random.Range(0, 100) < 30)
        {
            string[] minerales = { "Piedra", "Cobre", "Hierro" };
            ObjetoRecogible.Soltar(minerales[Random.Range(0, minerales.Length)], 1, transform.position + new Vector3(0f, 0.3f, 0f));
        }

        // Se pone blanco, se encoge y desaparece
        sr.color = new Color(1f, 1f, 1f, 0.9f);
        Desvanecer d = gameObject.AddComponent<Desvanecer>();
        d.duracion = 0.35f;
        d.encoger = true;
        todos.Remove(this);
        enabled = false;
    }

    // Barra de vida: dos rectángulos (fondo oscuro y relleno rojo) hechos con un píxel blanco estirado
    void CrearBarraVida()
    {
        Texture2D textura = Texture2D.whiteTexture;
        Sprite pixel = Sprite.Create(textura, new Rect(0, 0, 1, 1), new Vector2(0f, 0.5f), 1f);

        barraVida = new GameObject("BarraVida").transform;
        barraVida.SetParent(transform, false);
        barraVida.localPosition = new Vector3(-0.4f, vuela ? 0.95f : 1.05f, 0f);

        SpriteRenderer fondo = barraVida.gameObject.AddComponent<SpriteRenderer>();
        fondo.sprite = pixel;
        fondo.color = new Color(0.23f, 0.14f, 0.09f);
        fondo.sortingOrder = 150;
        barraVida.localScale = new Vector3(0.8f, 0.1f, 1f);

        rellenoVida = new GameObject("Relleno").transform;
        rellenoVida.SetParent(barraVida, false);
        SpriteRenderer relleno = rellenoVida.gameObject.AddComponent<SpriteRenderer>();
        relleno.sprite = pixel;
        relleno.color = new Color(0.9f, 0.25f, 0.25f);
        relleno.sortingOrder = 151;

        barraVida.gameObject.SetActive(false); // sale al recibir el primer golpe
    }
}
