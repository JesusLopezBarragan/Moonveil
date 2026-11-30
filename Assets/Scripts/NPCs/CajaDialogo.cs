using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// La caja de conversación de los NPCs: abajo en la pantalla, con la cara y el nombre del que habla.
// E pasa a la frase siguiente (y en la última, termina). Esc termina.
// DefaultExecutionOrder(10): su Update va después del menú de pausa, así Esc no abre la pausa al cerrarla.
[DefaultExecutionOrder(10)]
public class CajaDialogo : MonoBehaviour
{
    public static bool abierta = false;
    private static CajaDialogo instancia;

    private string[] lineas;
    private int actual;
    private int frameApertura;
    private PlayerMovement jugador;

    private GameObject ventana;
    private Image cara;
    private Text textoNombre, textoLinea, textoAyuda;

    public static void Abrir(string nombre, Sprite retrato, string[] lineas)
    {
        if (instancia == null) instancia = new GameObject("CajaDialogo").AddComponent<CajaDialogo>();
        instancia.Mostrar(nombre, retrato, lineas);
    }

    void Awake()
    {
        abierta = false;
        CrearInterfaz();
    }

    void Mostrar(string nombre, Sprite retrato, string[] nuevasLineas)
    {
        lineas = nuevasLineas;
        actual = 0;
        textoNombre.text = nombre;
        cara.sprite = retrato;

        jugador = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
        if (jugador != null) jugador.bloqueado = true; // quieto mientras habla

        abierta = true;
        ventana.SetActive(true);
        frameApertura = Time.frameCount; // la E que la ha abierto no cuenta
        Pintar();
    }

    void Update()
    {
        if (!abierta || Time.frameCount == frameApertura) return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            actual++;
            if (actual >= lineas.Length) Cerrar();   // era la última frase
            else Pintar();
        }
        else if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cerrar();
        }
    }

    void Pintar()
    {
        textoLinea.text = lineas[actual];
        textoAyuda.text = (actual < lineas.Length - 1) ? "E: seguir      Esc: salir" : "E: terminar";
    }

    void Cerrar()
    {
        abierta = false;
        ventana.SetActive(false);
        if (jugador != null) jugador.bloqueado = false;
    }

    void CrearInterfaz()
    {
        Color crema = new Color32(255, 243, 214, 255);
        Color marron = new Color32(59, 36, 22, 255);
        Transform canvas = AyudaUI.CrearCanvas("CanvasDialogo", transform, 22);

        Image fondo = AyudaUI.CrearImagen("Dialogo", canvas, Resources.Load<Sprite>("UI/panel_liso"), 4);
        AyudaUI.Colocar(fondo.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 110f), new Vector2(760f, 190f));
        ventana = fondo.gameObject;

        Image hueco = AyudaUI.CrearImagen("Hueco", ventana.transform, Resources.Load<Sprite>("UI/ranura"), 3);
        AyudaUI.Colocar(hueco.rectTransform, new Vector2(0f, 0.5f), new Vector2(30f, 10f), new Vector2(110f, 110f));
        cara = AyudaUI.CrearImagen("Cara", hueco.transform, null, 0);
        cara.preserveAspect = true;
        AyudaUI.Colocar(cara.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(80f, 96f));

        textoNombre = AyudaUI.CrearTexto("Nombre", ventana.transform, "", 20, crema);
        textoNombre.alignment = TextAnchor.MiddleCenter;
        textoNombre.gameObject.AddComponent<Shadow>().effectColor = marron;
        AyudaUI.Colocar(textoNombre.rectTransform, new Vector2(0f, 0f), new Vector2(20f, 18f), new Vector2(130f, 30f));

        textoLinea = AyudaUI.CrearTexto("Frase", ventana.transform, "", 21, crema);
        textoLinea.alignment = TextAnchor.UpperLeft;
        textoLinea.gameObject.AddComponent<Shadow>().effectColor = marron;
        AyudaUI.Colocar(textoLinea.rectTransform, new Vector2(0f, 1f), new Vector2(170f, -34f), new Vector2(555f, 100f));

        textoAyuda = AyudaUI.CrearTexto("Ayuda", ventana.transform, "", 15, new Color32(255, 214, 90, 255));
        textoAyuda.alignment = TextAnchor.MiddleRight;
        AyudaUI.Colocar(textoAyuda.rectTransform, new Vector2(1f, 0f), new Vector2(-34f, 26f), new Vector2(300f, 26f));

        ventana.SetActive(false);
    }
}
