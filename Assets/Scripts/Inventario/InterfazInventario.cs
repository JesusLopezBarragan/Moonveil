using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Ventana de la mochila: una cuadrícula de 5x5 que se abre y se cierra con la tecla I (o Tab).
// Al pasar el ratón por encima de un hueco se ve el nombre del objeto en el título.
// NUEVO: con el ratón se mueven cosas: un clic coge lo de un hueco y otro clic lo deja en otro.
// Las herramientas pueden ir y venir entre la barra de herramientas y la mochila;
// en la barra solo caben herramientas.
public class InterfazInventario : MonoBehaviour
{
    public Inventario inventario;

    // static: UsarHerramienta lo mira para no usar herramientas con la mochila abierta
    public static bool abierto = false;

    public float tamRanura = 64f;
    public float separacion = 6f;
    public float margen = 20f;
    public float altoTitulo = 44f;

    private Color colorMarron = new Color32(59, 36, 22, 255);
    private Color colorCrema = new Color32(255, 243, 214, 255);

    private GameObject ventana;
    private Text titulo;
    private Image[] fondos;   // el hueco de color crema
    private Image[] iconos;   // el dibujo del objeto
    private Text[] cantidades;

    private Sprite spriteRanura;
    private Sprite spriteRanuraEncima;

    // NUEVO: lo que se ha cogido con el ratón (-1 = nada). Solo uno de los dos puede valer algo.
    private int cogidoBarra = -1;
    private int cogidoMochila = -1;
    private Image enMano;           // el dibujo que sigue al ratón
    private string mensaje = "";
    private float tiempoMensaje = 0f;

    void Start()
    {
        abierto = false;
        spriteRanura = Resources.Load<Sprite>("UI/ranura");
        spriteRanuraEncima = Resources.Load<Sprite>("UI/ranura_seleccionada");

        Transform canvas = AyudaUI.CrearCanvas("CanvasInventario", transform, 20); // encima de la barra (10)
        CrearVentana(canvas);
        ventana.SetActive(false); // empieza cerrada
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // el juego está en pausa: no se hace nada

        // 1. Abrir / cerrar con I o Tab
        Keyboard teclado = Keyboard.current;
        if (teclado != null && (teclado.iKey.wasPressedThisFrame || teclado.tabKey.wasPressedThisFrame))
        {
            abierto = !abierto;   // si estaba abierto se cierra y al revés
            ventana.SetActive(abierto);
            Soltar(); // al abrir o cerrar no se queda nada cogido
        }

        if (!abierto) return; // si está cerrada no hace falta actualizar nada

        // 2. Pintar cada hueco con lo que tiene la mochila
        string nombreEncima = "";
        for (int i = 0; i < inventario.ranuras.Length; i++)
        {
            Ranura ranura = inventario.ranuras[i];

            if (ranura.EstaVacia())
            {
                iconos[i].enabled = false;
                cantidades[i].text = "";
            }
            else if (ranura.herramienta != null)
            {
                // NUEVO: una herramienta guardada en la mochila (sin número, no se apilan)
                iconos[i].enabled = true;
                iconos[i].sprite = ranura.herramienta.icono;
                cantidades[i].text = "";
            }
            else if (ranura.mueble != "")
            {
                // NUEVO: muebles comprados o fabricados (su dibujo está en Hogar/muebles)
                iconos[i].enabled = true;
                iconos[i].sprite = Resources.Load<Sprite>("Hogar/muebles/" + ranura.mueble);
                cantidades[i].text = ranura.cantidad.ToString();
            }
            else
            {
                iconos[i].enabled = true;
                iconos[i].sprite = Resources.Load<Sprite>("Objetos/" + ranura.nombre.ToLower());
                cantidades[i].text = ranura.cantidad.ToString();
            }

            // 3. Si el ratón está encima del hueco, marco dorado y guardamos el nombre
            if (RatonEncima(fondos[i].rectTransform) || i == cogidoMochila)
            {
                fondos[i].sprite = spriteRanuraEncima;
                if (ranura.herramienta != null) nombreEncima = Mejoras.Nombre(ranura.herramienta);
                else if (ranura.mueble != "") nombreEncima = ranura.nombre + "  x" + ranura.cantidad + "  (clic derecho: colocar)";
                else if (!ranura.EstaVacia()) nombreEncima = ranura.nombre + "  x" + ranura.cantidad;
            }
            else
            {
                fondos[i].sprite = spriteRanura;
            }
        }

        // NUEVO: el ratón encima de un hueco de la barra también dice qué herramienta es
        InventarioHerramientas barra = InterfazHerramientas.instancia.inventario;
        int huecoBarra = HuecoBarraEncima();
        if (huecoBarra != -1 && barra.herramientas[huecoBarra] != null) nombreEncima = Mejoras.Nombre(barra.herramientas[huecoBarra]);

        // 4. El título enseña un aviso, el objeto que señala el ratón, o "Mochila" si no señala nada
        tiempoMensaje -= Time.deltaTime;
        if (tiempoMensaje > 0f) titulo.text = mensaje;
        else if (nombreEncima != "") titulo.text = nombreEncima;
        else titulo.text = "Mochila";

        // 5. NUEVO: coger y dejar con el clic izquierdo
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) Clic(huecoBarra, HuecoMochilaEncima());

        // NUEVO: clic derecho en un mueble: se cierra la mochila para colocarlo donde quieras (ColocarMueble)
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            int hueco = HuecoMochilaEncima();
            if (hueco != -1 && inventario.ranuras[hueco].mueble != "")
            {
                abierto = false;
                ventana.SetActive(false);
                Soltar();
                ColocarMueble.Empezar(hueco);
                return;
            }
        }

        // El dibujo de lo cogido sigue al ratón (en un Canvas "Overlay" la posición es la de la pantalla)
        enMano.enabled = cogidoBarra != -1 || cogidoMochila != -1;
        if (enMano.enabled && Mouse.current != null) enMano.rectTransform.position = Mouse.current.position.ReadValue();
    }

    // ---------------- NUEVO: mover herramientas y objetos ----------------

    void Clic(int barra, int mochila)
    {
        InventarioHerramientas herramientas = InterfazHerramientas.instancia.inventario;

        // Clic fuera de los huecos: se suelta lo que había cogido
        if (barra == -1 && mochila == -1)
        {
            Soltar();
            return;
        }

        // 1. No había nada cogido: coger lo del hueco (si no está vacío)
        if (cogidoBarra == -1 && cogidoMochila == -1)
        {
            if (barra != -1 && herramientas.herramientas[barra] != null)
            {
                cogidoBarra = barra;
                enMano.sprite = herramientas.herramientas[barra].icono;
                InterfazHerramientas.instancia.Marcar(barra, true);
            }
            else if (mochila != -1 && !inventario.ranuras[mochila].EstaVacia())
            {
                cogidoMochila = mochila;
                enMano.sprite = iconos[mochila].sprite;
            }
            return;
        }

        // 2. Ya había algo cogido: dejarlo en el hueco del clic
        if (cogidoBarra != -1)
        {
            if (barra != -1) IntercambiarEnBarra(cogidoBarra, barra);
            else DeBarraAMochila(cogidoBarra, mochila);
        }
        else
        {
            if (mochila != -1) IntercambiarEnMochila(cogidoMochila, mochila);
            else DeMochilaABarra(cogidoMochila, barra);
        }
        Soltar();
    }

    void Soltar()
    {
        if (cogidoBarra != -1 && InterfazHerramientas.instancia != null) InterfazHerramientas.instancia.Marcar(cogidoBarra, false);
        cogidoBarra = -1;
        cogidoMochila = -1;
    }

    void IntercambiarEnBarra(int a, int b)
    {
        List<Herramienta> lista = InterfazHerramientas.instancia.inventario.herramientas;
        Herramienta aux = lista[a];
        lista[a] = lista[b];
        lista[b] = aux;
    }

    void IntercambiarEnMochila(int a, int b)
    {
        Ranura aux = inventario.ranuras[a];
        inventario.ranuras[a] = inventario.ranuras[b];
        inventario.ranuras[b] = aux;
    }

    void DeBarraAMochila(int barra, int mochila)
    {
        List<Herramienta> lista = InterfazHerramientas.instancia.inventario.herramientas;
        Ranura destino = inventario.ranuras[mochila];

        if (destino.EstaVacia())
        {
            // Hueco libre: la herramienta pasa a la mochila y en la barra queda un hueco vacío
            inventario.ranuras[mochila] = Ranura.ConHerramienta(lista[barra]);
            lista[barra] = null;
        }
        else if (destino.herramienta != null)
        {
            // Había otra herramienta: se cambian de sitio
            Herramienta deLaMochila = destino.herramienta;
            inventario.ranuras[mochila] = Ranura.ConHerramienta(lista[barra]);
            lista[barra] = deLaMochila;
        }
        else
        {
            Avisar("Ahí hay objetos: déjala en un hueco libre");
        }
    }

    void DeMochilaABarra(int mochila, int barra)
    {
        List<Herramienta> lista = InterfazHerramientas.instancia.inventario.herramientas;
        Ranura origen = inventario.ranuras[mochila];

        if (origen.herramienta == null)
        {
            Avisar("En la barra solo caben herramientas");
            return;
        }

        // Si en la barra había otra herramienta, va a la mochila en su lugar
        Herramienta deLaBarra = lista[barra];
        lista[barra] = origen.herramienta;
        if (deLaBarra == null) inventario.ranuras[mochila] = new Ranura();
        else inventario.ranuras[mochila] = Ranura.ConHerramienta(deLaBarra);
    }

    void Avisar(string texto)
    {
        mensaje = texto;
        tiempoMensaje = 2f;
    }

    // Qué hueco hay debajo del ratón (-1 = ninguno)
    int HuecoMochilaEncima()
    {
        for (int i = 0; i < fondos.Length; i++)
        {
            if (RatonEncima(fondos[i].rectTransform)) return i;
        }
        return -1;
    }

    int HuecoBarraEncima()
    {
        InterfazHerramientas barra = InterfazHerramientas.instancia;
        for (int i = 0; i < barra.NumeroHuecos(); i++)
        {
            if (RatonEncima(barra.Hueco(i))) return i;
        }
        return -1;
    }

    bool RatonEncima(RectTransform rt)
    {
        if (Mouse.current == null) return false;
        Vector2 posicionRaton = Mouse.current.position.ReadValue();
        return RectTransformUtility.RectangleContainsScreenPoint(rt, posicionRaton);
    }

    void CrearVentana(Transform canvas)
    {
        // Fondo negro semitransparente que oscurece el juego detrás de la mochila
        Image oscuro = AyudaUI.CrearImagen("Oscurecer", canvas, null, 0);
        oscuro.color = new Color(0f, 0f, 0f, 0.4f);
        RectTransform rtOscuro = oscuro.rectTransform;
        rtOscuro.anchorMin = Vector2.zero;
        rtOscuro.anchorMax = Vector2.one;
        rtOscuro.offsetMin = Vector2.zero;
        rtOscuro.offsetMax = Vector2.zero;
        ventana = oscuro.gameObject;

        // Panel de madera en el centro
        float ancho = Inventario.COLUMNAS * tamRanura + (Inventario.COLUMNAS - 1) * separacion + margen * 2;
        float alto = Inventario.FILAS * tamRanura + (Inventario.FILAS - 1) * separacion + margen * 2 + altoTitulo;
        Image panel = AyudaUI.CrearImagen("Mochila", ventana.transform, Resources.Load<Sprite>("UI/panel_madera"), 4);
        AyudaUI.Colocar(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(ancho, alto));

        // Título arriba
        titulo = AyudaUI.CrearTexto("Titulo", panel.transform, "Mochila", 24, colorCrema);
        titulo.alignment = TextAnchor.MiddleCenter;
        titulo.gameObject.AddComponent<Shadow>().effectColor = colorMarron;
        AyudaUI.Colocar(titulo.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -12f), new Vector2(ancho - 40f, altoTitulo));

        // Los 25 huecos
        int total = Inventario.FILAS * Inventario.COLUMNAS;
        fondos = new Image[total];
        iconos = new Image[total];
        cantidades = new Text[total];

        for (int fila = 0; fila < Inventario.FILAS; fila++)
        {
            for (int columna = 0; columna < Inventario.COLUMNAS; columna++)
            {
                int i = fila * Inventario.COLUMNAS + columna; // pasar de (fila, columna) a posición del array

                float x = margen + columna * (tamRanura + separacion);
                float y = -(margen + altoTitulo + fila * (tamRanura + separacion)); // hacia abajo es negativo

                Image fondo = AyudaUI.CrearImagen("Hueco" + i, panel.transform, spriteRanura, 3);
                AyudaUI.Colocar(fondo.rectTransform, new Vector2(0f, 1f), new Vector2(x, y), new Vector2(tamRanura, tamRanura));
                fondos[i] = fondo;

                Image icono = AyudaUI.CrearImagen("Icono", fondo.transform, null, 0);
                AyudaUI.Colocar(icono.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(48f, 48f));
                icono.enabled = false;
                iconos[i] = icono;

                Text cantidad = AyudaUI.CrearTexto("Cantidad", fondo.transform, "", 16, Color.white);
                cantidad.alignment = TextAnchor.LowerRight;
                cantidad.gameObject.AddComponent<Outline>().effectColor = colorMarron;
                AyudaUI.Colocar(cantidad.rectTransform, new Vector2(1f, 0f), new Vector2(-5f, 3f), new Vector2(50f, 22f));
                cantidades[i] = cantidad;
            }
        }

        // NUEVO: explicación debajo de la mochila y el dibujo que sigue al ratón
        Text ayuda = AyudaUI.CrearTexto("Ayuda", ventana.transform, "Clic: coger y dejar (también entre la barra y la mochila).   Clic derecho en un mueble: colocarlo.", 16, colorCrema);
        ayuda.alignment = TextAnchor.MiddleCenter;
        ayuda.gameObject.AddComponent<Outline>().effectColor = colorMarron;
        AyudaUI.Colocar(ayuda.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 40f - alto / 2f - 20f), new Vector2(760f, 24f));

        enMano = AyudaUI.CrearImagen("EnMano", ventana.transform, null, 0);
        enMano.preserveAspect = true;
        enMano.raycastTarget = false;
        AyudaUI.Colocar(enMano.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(52f, 52f));
        enMano.enabled = false;
    }
}
