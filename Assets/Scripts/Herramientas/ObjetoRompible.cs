using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Algo del mapa que se puede romper con una herramienta (rocas, tocones, árboles, hierba...).
// Cada golpe le quita una "vida". Cuando llega a 0, desaparece con una pequeña animación
// y deja un objeto en la mochila.
// Los árboles tienen DOS fases: primero se quedan en un tronco cortado y después desaparecen.
public class ObjetoRompible : MonoBehaviour
{
    public TipoHerramienta herramientaNecesaria = TipoHerramienta.Pico;
    public int golpes = 3;

    [Header("Lo que se guarda en la mochila al romperlo")]
    public string objetoQueDa = "";   // por ejemplo "Madera" o "Piedra" ("" = nada)
    public int cantidadQueDa = 1;

    [Header("Solo para árboles")]
    public Sprite spriteTronco;      // si tiene sprite, primero se convierte en tronco
    public int golpesTronco = 2;     // golpes que aguanta el tronco

    private bool temblando = false;
    private bool roto = false;

    // NUEVO (guardar partida): lo que ha cambiado en el mapa. La clave es la posición del objeto
    // y el valor 1 = árbol cortado (tronco), 2 = roto del todo. Las salas (x > 150) no cuentan: la mina se rehace cada vez.
    public static Dictionary<string, int> cambios = new Dictionary<string, int>();
    public string Clave { get; private set; }

    void Awake()
    {
        // Se calcula al principio porque al temblar el objeto se mueve un poco
        Clave = Mathf.RoundToInt(transform.position.x * 10f) + "," + Mathf.RoundToInt(transform.position.y * 10f);
    }

    void Apuntar(int estado)
    {
        if (transform.position.x < 150f) cambios[Clave] = estado;
    }

    // NUEVO: al cargar partida se deja el objeto como estaba (sin dar objetos)
    public void Restaurar(int estado)
    {
        if (estado == 1 && spriteTronco != null)
        {
            GetComponent<SpriteRenderer>().sprite = spriteTronco;
            spriteTronco = null;
            golpes = golpesTronco;
        }
        else if (estado == 2)
        {
            roto = true;
            Destroy(gameObject);
        }
        Apuntar(estado);
    }

    private int suerte = 0; // NUEVO: % de dar el doble (lo pone la herramienta con la que se golpea)

    public void Golpear()
    {
        Golpear(null);
    }

    // NUEVO: con una herramienta mejorada se quitan más golpes de una vez y hay suerte de sacar el doble
    public void Golpear(Herramienta herramienta)
    {
        if (roto) return;

        int fuerza = 1;
        suerte = 0;
        if (herramienta != null)
        {
            fuerza = Mejoras.fuerza[herramienta.nivel];
            suerte = Mejoras.suerte[herramienta.nivel];
        }

        golpes -= fuerza;

        // Todavía le quedan golpes: solo tiembla
        if (golpes > 0)
        {
            if (!temblando) StartCoroutine(Temblar());
            return;
        }

        // Se ha quedado sin golpes y es un árbol entero -> FASE 1: se queda en tronco
        if (spriteTronco != null)
        {
            GetComponent<SpriteRenderer>().sprite = spriteTronco;
            spriteTronco = null;      // ya no es un árbol: la próxima vez se rompe del todo
            golpes = golpesTronco;
            Apuntar(1);
            DarObjeto();
            if (!temblando) StartCoroutine(Temblar());
            return;
        }

        // FASE FINAL: se rompe y desaparece
        roto = true;
        Apuntar(2);
        DarObjeto();
        StartCoroutine(Romper());
    }

    void DarObjeto()
    {
        if (objetoQueDa != "")
        {
            int cantidad = cantidadQueDa;

            // NUEVO: suerte de la herramienta. Random.Range(0, 100) da un número del 0 al 99:
            // con suerte 20, sale menos de 20 una de cada cinco veces
            if (Random.Range(0, 100) < suerte)
            {
                cantidad *= 2;
                TextoFlotante.Crear("¡Suerte! x2", transform.position + new Vector3(0f, 1.6f, 0f));
            }

            // Los objetos saltan al suelo y luego vuelan hacia el jugador (ObjetoRecogible los guarda en la mochila)
            ObjetoRecogible.Soltar(objetoQueDa, cantidad, transform.position + new Vector3(0f, 0.5f, 0f));
        }
    }

    // Una corrutina es una función que se puede repartir entre varios frames (yield return null = "espera al siguiente frame")
    IEnumerator Temblar()
    {
        temblando = true;
        Vector3 posicionInicial = transform.position;
        float tiempo = 0f;

        while (tiempo < 0.15f)
        {
            tiempo += Time.deltaTime;
            float desplazamiento = Mathf.Sin(tiempo * 80f) * 0.06f;
            transform.position = posicionInicial + new Vector3(desplazamiento, 0f, 0f);
            yield return null;
        }

        transform.position = posicionInicial;
        temblando = false;
    }

    IEnumerator Romper()
    {
        // Quitamos las colisiones para que el jugador pueda pasar al momento
        foreach (Collider2D c in GetComponentsInChildren<Collider2D>())
        {
            c.enabled = false;
        }

        // Se va haciendo pequeño hasta desaparecer
        Vector3 escalaInicial = transform.localScale;
        float tiempo = 0f;
        while (tiempo < 0.2f)
        {
            tiempo += Time.deltaTime;
            transform.localScale = escalaInicial * (1f - tiempo / 0.2f);
            yield return null;
        }

        Destroy(gameObject);
    }
}
