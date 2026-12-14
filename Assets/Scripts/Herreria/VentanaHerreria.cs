using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Ventana del herrero: lista las herramientas del jugador (estén en la barra o en la mochila)
// y lo que cuesta subir cada una al siguiente nivel (ver Mejoras).
//   W / S o flechas: elegir     E: mejorar     Esc: salir
// DefaultExecutionOrder(10): igual que VentanaCompra, para que Esc no abra también la pausa.
[DefaultExecutionOrder(10)]
public class VentanaHerreria : MonoBehaviour
{
    public static bool abierta = false;
    private static VentanaHerreria instancia;

    private const int FILAS = 5; // hay 5 herramientas que se pueden mejorar (con la espada)
    private List<Herramienta> lista = new List<Herramienta>();
    private int elegido = 0;
    private int frameApertura;

    private GameObject ventana;
    private Text textoMateriales, textoMensaje;
    private Image[] fondos = new Image[FILAS];
    private Image[] iconos = new Image[FILAS];
    private Text[] nombres = new Text[FILAS];
    private Text[] detalles = new Text[FILAS];
    private Text[] costes = new Text[FILAS];
    private Sprite spriteFila, spriteFilaElegida;
    private PlayerMovement jugador;

    // Lo llama el herrero
    public static void Abrir()
    {
        if (instancia == null) instancia = new GameObject("VentanaHerreria").AddComponent<VentanaHerreria>();
        instancia.Mostrar();
    }

    void Awake()
    {
        abierta = false;
        spriteFila = Resources.Load<Sprite>("UI/ranura");
        spriteFilaElegida = Resources.Load<Sprite>("UI/ranura_seleccionada");
        CrearInterfaz();
    }

    void Mostrar()
    {
        // Las herramientas que se pueden mejorar (las semillas no)
        lista.Clear();
        InventarioHerramientas inventario = Object.FindAnyObjectByType<InventarioHerramientas>();
        foreach (Herramienta herramienta in inventario.Todas())
        {
            if (Mejoras.SePuedeMejorar(herramienta)) lista.Add(herramienta);
        }
        elegido = 0;
        textoMensaje.text = "¡Hola! Tráeme minerales de la mina y te dejo las herramientas como nuevas.";

        jugador = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
        if (jugador != null) jugador.bloqueado = true;

        abierta = true;
        ventana.SetActive(true);
        frameApertura = Time.frameCount; // la E que la ha abierto no debe mejorar nada
        Pintar();
    }

    void Update()
    {
        if (!abierta || Time.frameCount == frameApertura) return;
        Keyboard teclado = Keyboard.current;

        if (teclado.wKey.wasPressedThisFrame || teclado.upArrowKey.wasPressedThisFrame) Mover(-1);
        if (teclado.sKey.wasPressedThisFrame || teclado.downArrowKey.wasPressedThisFrame) Mover(1);
        if (teclado.eKey.wasPressedThisFrame) Mejorar();
        if (teclado.escapeKey.wasPressedThisFrame) Cerrar();
    }

    void Mover(int cambio)
    {
        elegido = Mathf.Clamp(elegido + cambio, 0, lista.Count - 1);
        Pintar();
    }

    void Mejorar()
    {
        if (lista.Count == 0) return;
        Herramienta herramienta = lista[elegido];

        if (herramienta.nivel >= Mejoras.NIVEL_MAXIMO)
        {
            textoMensaje.text = "Esa herramienta ya es lunar: ¡no se puede mejorar más!";
            return;
        }

        // 1. ¿Tiene todo lo que hace falta?
        int n = herramienta.nivel + 1;
        Inventario mochila = Inventario.instancia;
        if (mochila.Contar(Mejoras.mineral1[n]) < Mejoras.cantidad1[n] || mochila.Contar(Mejoras.mineral2[n]) < Mejoras.cantidad2[n])
        {
            textoMensaje.text = "Te faltan minerales: " + Mejoras.Coste(herramienta) + ".";
            return;
        }
        if (ControladorJuego.monedas < Mejoras.monedas[n])
        {
            textoMensaje.text = "Te faltan monedas: necesitas " + Mejoras.monedas[n] + ".";
            return;
        }

        // 2. Se paga y se mejora
        mochila.Quitar(Mejoras.mineral1[n], Mejoras.cantidad1[n]);
        mochila.Quitar(Mejoras.mineral2[n], Mejoras.cantidad2[n]);
        ControladorJuego.monedas -= Mejoras.monedas[n];
        Mejoras.Mejorar(herramienta);

        textoMensaje.text = "¡Clang, clang! Aquí tienes tu " + Mejoras.Nombre(herramienta) + ".";
        Pintar();
    }

    void Cerrar()
    {
        abierta = false;
        ventana.SetActive(false);
        if (jugador != null) jugador.bloqueado = false;
    }

    void Pintar()
    {
        Inventario mochila = Inventario.instancia;
        textoMateriales.text = "Piedra " + mochila.Contar("Piedra") + "   Cobre " + mochila.Contar("Cobre") + "   Hierro " + mochila.Contar("Hierro")
                             + "   Oro " + mochila.Contar("Oro") + "   Monedas " + ControladorJuego.monedas;

        for (int f = 0; f < FILAS; f++)
        {
            bool hay = f < lista.Count;
            fondos[f].gameObject.SetActive(hay);
            if (!hay) continue;

            Herramienta herramienta = lista[f];
            fondos[f].sprite = (f == elegido) ? spriteFilaElegida : spriteFila;
            iconos[f].sprite = herramienta.icono;
            nombres[f].text = Mejoras.Nombre(herramienta);

            if (herramienta.nivel >= Mejoras.NIVEL_MAXIMO)
            {
                detalles[f].text = "Nivel máximo: golpe muy rápido, fuerza " + Mejoras.fuerza[herramienta.nivel] + ", suerte " + Mejoras.suerte[herramienta.nivel] + "%";
                costes[f].text = "¡Al máximo!";
            }
            else
            {
                // Lo que se gana con el siguiente nivel
                int n = herramienta.nivel + 1;
                Herramienta siguiente = new Herramienta(herramienta.nombre, herramienta.tipo, null);
                siguiente.nivel = n;
                detalles[f].text = "→ " + Mejoras.Nombre(siguiente) + ": más rápida, fuerza " + Mejoras.fuerza[n] + ", suerte " + Mejoras.suerte[n] + "%";
                costes[f].text = Mejoras.cantidad1[n] + " " + Mejoras.mineral1[n] + "\n" + Mejoras.cantidad2[n] + " " + Mejoras.mineral2[n] + "\n" + Mejoras.monedas[n] + " monedas";
            }
        }
    }

    // ---------------- Interfaz ----------------

    void CrearInterfaz()
    {
        Color crema = new Color32(255, 243, 214, 255);
        Color marron = new Color32(59, 36, 22, 255);
        Color dorado = new Color32(255, 214, 90, 255);
        Transform canvas = AyudaUI.CrearCanvas("CanvasHerreria", transform, 25);

        Image oscuro = AyudaUI.CrearImagen("Oscurecer", canvas, null, 0);
        oscuro.color = new Color(0f, 0f, 0f, 0.45f);
        oscuro.rectTransform.anchorMin = Vector2.zero;
        oscuro.rectTransform.anchorMax = Vector2.one;
        oscuro.rectTransform.offsetMin = Vector2.zero;
        oscuro.rectTransform.offsetMax = Vector2.zero;
        ventana = oscuro.gameObject;

        Image panel = AyudaUI.CrearImagen("Panel", ventana.transform, Resources.Load<Sprite>("UI/panel_liso"), 4);
        AyudaUI.Colocar(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(700f, 620f));

        Text titulo = AyudaUI.CrearTexto("Titulo", panel.transform, "Herrería de Bruno", 26, crema);
        titulo.gameObject.AddComponent<Shadow>().effectColor = marron;
        AyudaUI.Colocar(titulo.rectTransform, new Vector2(0f, 1f), new Vector2(34f, -22f), new Vector2(400f, 36f));

        textoMateriales = AyudaUI.CrearTexto("Materiales", panel.transform, "", 16, dorado);
        textoMateriales.alignment = TextAnchor.MiddleCenter;
        AyudaUI.Colocar(textoMateriales.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -62f), new Vector2(630f, 26f));

        for (int f = 0; f < FILAS; f++)
        {
            Image fondo = AyudaUI.CrearImagen("Fila" + f, panel.transform, spriteFila, 3);
            AyudaUI.Colocar(fondo.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -96f - f * 80f), new Vector2(630f, 76f));
            fondos[f] = fondo;

            Image icono = AyudaUI.CrearImagen("Icono", fondo.transform, null, 0);
            icono.preserveAspect = true;
            AyudaUI.Colocar(icono.rectTransform, new Vector2(0f, 0.5f), new Vector2(12f, 0f), new Vector2(48f, 48f));
            iconos[f] = icono;

            nombres[f] = AyudaUI.CrearTexto("Nombre", fondo.transform, "", 20, marron);
            nombres[f].alignment = TextAnchor.MiddleLeft;
            AyudaUI.Colocar(nombres[f].rectTransform, new Vector2(0f, 1f), new Vector2(72f, -8f), new Vector2(400f, 28f));

            detalles[f] = AyudaUI.CrearTexto("Detalle", fondo.transform, "", 14, marron);
            detalles[f].alignment = TextAnchor.UpperLeft;
            AyudaUI.Colocar(detalles[f].rectTransform, new Vector2(0f, 1f), new Vector2(72f, -38f), new Vector2(420f, 34f));

            costes[f] = AyudaUI.CrearTexto("Coste", fondo.transform, "", 14, marron);
            costes[f].alignment = TextAnchor.MiddleRight;
            AyudaUI.Colocar(costes[f].rectTransform, new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(130f, 66f));
        }

        textoMensaje = AyudaUI.CrearTexto("Mensaje", panel.transform, "", 17, dorado);
        textoMensaje.alignment = TextAnchor.MiddleCenter;
        textoMensaje.gameObject.AddComponent<Shadow>().effectColor = marron;
        AyudaUI.Colocar(textoMensaje.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 58f), new Vector2(630f, 30f));

        Text ayuda = AyudaUI.CrearTexto("Ayuda", panel.transform, "W / S: elegir      E: mejorar      Esc: salir", 15, crema);
        ayuda.alignment = TextAnchor.MiddleCenter;
        AyudaUI.Colocar(ayuda.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 28f), new Vector2(630f, 26f));

        ventana.SetActive(false);
    }
}
