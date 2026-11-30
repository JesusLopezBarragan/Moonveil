using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Ventana con una lista de muebles para comprar (mueblería) o fabricar (arcón).
//   W / S o flechas: elegir     E: comprar o fabricar     Esc: salir
// Lo comprado o fabricado va a la mochila; desde ella se coloca donde quieras (ColocarMueble).
// DefaultExecutionOrder(10): su Update va después del menú de pausa (igual que el Vendedor),
// así la pausa ve que la ventana está abierta y no se abre al pulsar Esc para cerrarla.
[DefaultExecutionOrder(10)]
public class VentanaCompra : MonoBehaviour
{
    // static: la pausa y las herramientas lo miran para no hacer nada mientras está abierta
    public static bool abierta = false;
    private static VentanaCompra instancia;

    private const int FILAS = 7;           // filas que se ven a la vez
    private Mueble[] lista;
    private bool conMadera;                // true = arcón (se paga con madera), false = tienda (monedas)
    private int elegido = 0;
    private int primeraFila = 0;           // para desplazar la lista cuando es más larga que la ventana
    private int frameApertura;

    private GameObject ventana;
    private Text textoTitulo, textoDinero, textoMensaje, textoAyuda, flechaArriba, flechaAbajo;
    private Image[] fondos = new Image[FILAS];
    private Image[] iconos = new Image[FILAS];
    private Text[] nombres = new Text[FILAS];
    private Text[] precios = new Text[FILAS];
    private Sprite spriteFila, spriteFilaElegida;
    private PlayerMovement jugador;

    // Lo llaman el arcón y la vendedora
    public static void Abrir(string titulo, Mueble[] lista, bool conMadera)
    {
        if (instancia == null) instancia = new GameObject("VentanaCompra").AddComponent<VentanaCompra>();
        instancia.Mostrar(titulo, lista, conMadera);
    }

    void Awake()
    {
        abierta = false;
        spriteFila = Resources.Load<Sprite>("UI/ranura");
        spriteFilaElegida = Resources.Load<Sprite>("UI/ranura_seleccionada");
        CrearInterfaz();
    }

    void Mostrar(string titulo, Mueble[] nuevaLista, bool madera)
    {
        lista = nuevaLista;
        conMadera = madera;
        elegido = 0;
        primeraFila = 0;
        textoTitulo.text = titulo;
        textoAyuda.text = "W / S: elegir      E: " + (conMadera ? "fabricar" : "comprar") + "      Esc: salir";
        textoMensaje.text = conMadera ? "¿Qué quieres fabricar?" : "¡Bienvenido! ¿Qué te llevas para tu casa?";

        // El jugador se queda quieto mientras la ventana está abierta
        jugador = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
        if (jugador != null) jugador.bloqueado = true;

        abierta = true;
        ventana.SetActive(true);
        frameApertura = Time.frameCount; // la E que la ha abierto no debe comprar nada
        Pintar();
    }

    void Update()
    {
        if (!abierta || Time.frameCount == frameApertura) return;
        Keyboard teclado = Keyboard.current;

        if (teclado.wKey.wasPressedThisFrame || teclado.upArrowKey.wasPressedThisFrame) Mover(-1);
        if (teclado.sKey.wasPressedThisFrame || teclado.downArrowKey.wasPressedThisFrame) Mover(1);
        if (teclado.eKey.wasPressedThisFrame) Elegir();
        if (teclado.escapeKey.wasPressedThisFrame) Cerrar();
    }

    void Mover(int cambio)
    {
        elegido = Mathf.Clamp(elegido + cambio, 0, lista.Length - 1);
        // Si el elegido se sale de lo que se ve, movemos la lista
        if (elegido < primeraFila) primeraFila = elegido;
        if (elegido >= primeraFila + FILAS) primeraFila = elegido - FILAS + 1;
        Pintar();
    }

    void Elegir()
    {
        Mueble mueble = lista[elegido];

        // 1. ¿Tiene con qué pagar?
        if (conMadera && Inventario.instancia.Contar("Madera") < mueble.madera)
        {
            textoMensaje.text = "Te falta madera: necesitas " + mueble.madera + ". ¡Tala algún árbol!";
            return;
        }
        if (!conMadera && ControladorJuego.monedas < mueble.precio)
        {
            textoMensaje.text = "No tienes bastantes monedas para " + mueble.nombre + ".";
            return;
        }

        // 2. NUEVO: ¿cabe en la mochila? (antes se ponía solo en casa; ahora lo colocas tú)
        if (!Inventario.instancia.CabeMueble(mueble))
        {
            textoMensaje.text = "Tu mochila está llena: haz sitio para llevártelo.";
            return;
        }

        // 3. Se paga y va a la mochila
        if (conMadera) Inventario.instancia.Quitar("Madera", mueble.madera);
        else ControladorJuego.monedas -= mueble.precio;
        Inventario.instancia.GuardarMueble(mueble);

        textoMensaje.text = (conMadera ? "¡Has fabricado: " : "¡Gracias! Te llevas: ") + mueble.nombre + ". Está en la mochila (clic derecho para colocarlo).";
        Pintar();
    }

    void Cerrar()
    {
        abierta = false;
        ventana.SetActive(false);
        if (jugador != null) jugador.bloqueado = false;
    }

    // Pone en cada fila el mueble que le toca
    void Pintar()
    {
        if (conMadera) textoDinero.text = "Madera: " + Inventario.instancia.Contar("Madera");
        else textoDinero.text = "Monedas: " + ControladorJuego.monedas;

        for (int f = 0; f < FILAS; f++)
        {
            int i = primeraFila + f;
            bool hay = i < lista.Length;
            fondos[f].gameObject.SetActive(hay);
            if (!hay) continue;

            Mueble mueble = lista[i];
            fondos[f].sprite = (i == elegido) ? spriteFilaElegida : spriteFila;
            iconos[f].sprite = Resources.Load<Sprite>("Hogar/muebles/" + mueble.dibujo);
            nombres[f].text = mueble.nombre + (mueble.pared ? "  (pared)" : "");
            precios[f].text = conMadera ? mueble.madera + " madera" : mueble.precio + " monedas";
        }

        // Flechas para saber que hay más muebles arriba o abajo
        flechaArriba.text = primeraFila > 0 ? "▲ más" : "";
        flechaAbajo.text = primeraFila + FILAS < lista.Length ? "▼ más" : "";
    }

    // ---------------- Interfaz ----------------

    void CrearInterfaz()
    {
        Color crema = new Color32(255, 243, 214, 255);
        Color marron = new Color32(59, 36, 22, 255);
        Transform canvas = AyudaUI.CrearCanvas("CanvasCompra", transform, 25);

        Image oscuro = AyudaUI.CrearImagen("Oscurecer", canvas, null, 0);
        oscuro.color = new Color(0f, 0f, 0f, 0.45f);
        oscuro.rectTransform.anchorMin = Vector2.zero;
        oscuro.rectTransform.anchorMax = Vector2.one;
        oscuro.rectTransform.offsetMin = Vector2.zero;
        oscuro.rectTransform.offsetMax = Vector2.zero;
        ventana = oscuro.gameObject;

        Image panel = AyudaUI.CrearImagen("Panel", ventana.transform, Resources.Load<Sprite>("UI/panel_liso"), 4);
        AyudaUI.Colocar(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(640f, 520f));

        textoTitulo = AyudaUI.CrearTexto("Titulo", panel.transform, "", 26, crema);
        textoTitulo.gameObject.AddComponent<Shadow>().effectColor = marron;
        AyudaUI.Colocar(textoTitulo.rectTransform, new Vector2(0f, 1f), new Vector2(34f, -22f), new Vector2(400f, 36f));

        textoDinero = AyudaUI.CrearTexto("Dinero", panel.transform, "", 18, new Color32(255, 214, 90, 255));
        textoDinero.alignment = TextAnchor.MiddleRight;
        AyudaUI.Colocar(textoDinero.rectTransform, new Vector2(1f, 1f), new Vector2(-34f, -24f), new Vector2(200f, 32f));

        flechaArriba = AyudaUI.CrearTexto("MasArriba", panel.transform, "", 14, crema);
        flechaArriba.alignment = TextAnchor.MiddleRight;
        AyudaUI.Colocar(flechaArriba.rectTransform, new Vector2(1f, 1f), new Vector2(-40f, -58f), new Vector2(100f, 20f));

        for (int f = 0; f < FILAS; f++)
        {
            Image fondo = AyudaUI.CrearImagen("Fila" + f, panel.transform, spriteFila, 3);
            AyudaUI.Colocar(fondo.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -80f - f * 50f), new Vector2(570f, 46f));
            fondos[f] = fondo;

            Image icono = AyudaUI.CrearImagen("Icono", fondo.transform, null, 0);
            icono.preserveAspect = true;
            AyudaUI.Colocar(icono.rectTransform, new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(36f, 36f));
            iconos[f] = icono;

            nombres[f] = AyudaUI.CrearTexto("Nombre", fondo.transform, "", 18, marron);
            nombres[f].alignment = TextAnchor.MiddleLeft;
            AyudaUI.Colocar(nombres[f].rectTransform, new Vector2(0f, 0.5f), new Vector2(56f, 0f), new Vector2(340f, 40f));

            precios[f] = AyudaUI.CrearTexto("Precio", fondo.transform, "", 18, marron);
            precios[f].alignment = TextAnchor.MiddleRight;
            AyudaUI.Colocar(precios[f].rectTransform, new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(160f, 40f));
        }

        flechaAbajo = AyudaUI.CrearTexto("MasAbajo", panel.transform, "", 14, crema);
        flechaAbajo.alignment = TextAnchor.MiddleRight;
        AyudaUI.Colocar(flechaAbajo.rectTransform, new Vector2(1f, 0f), new Vector2(-40f, 98f), new Vector2(100f, 20f));

        textoMensaje = AyudaUI.CrearTexto("Mensaje", panel.transform, "", 18, new Color32(255, 214, 90, 255));
        textoMensaje.alignment = TextAnchor.MiddleCenter;
        textoMensaje.gameObject.AddComponent<Shadow>().effectColor = marron;
        AyudaUI.Colocar(textoMensaje.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 58f), new Vector2(570f, 30f));

        textoAyuda = AyudaUI.CrearTexto("Ayuda", panel.transform, "", 15, crema);
        textoAyuda.alignment = TextAnchor.MiddleCenter;
        AyudaUI.Colocar(textoAyuda.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 28f), new Vector2(570f, 26f));

        ventana.SetActive(false);
    }
}
