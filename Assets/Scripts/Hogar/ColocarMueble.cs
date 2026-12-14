using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Poner los muebles de la mochila donde quiera el jugador, y volver a guardarlos.
//   - En la mochila, clic derecho en un mueble: se cierra la mochila y el mueble sigue al ratón
//     (verde = se puede poner ahí, rojo = no). Clic izquierdo lo pone; clic derecho o Esc cancela.
//   - Sin nada abierto, clic derecho en un mueble que hayas puesto: vuelve a la mochila.
// Solo llega a 3,5 casillas del jugador. No se puede poner encima de paredes, árboles, otros muebles...
// (las alfombras y los cuadros sí, porque se pisan o van colgados).
// DefaultExecutionOrder(10): igual que las ventanas, para que Esc cancele sin abrir la pausa.
[DefaultExecutionOrder(10)]
public class ColocarMueble : MonoBehaviour
{
    public static bool activo = false;     // true mientras se está colocando un mueble
    private static ColocarMueble instancia;

    public float alcance = 3.5f;

    private int hueco = -1;                // hueco de la mochila del que sale el mueble
    private string dibujo = "";
    private bool sinChoque;                // alfombras y muebles de pared: no miran si choca
    private SpriteRenderer fantasma;       // el mueble transparente que sigue al ratón
    private GameObject aviso;
    private Text textoAviso;
    private Transform jugador;
    private int frameInicio;               // el clic derecho que lo empieza no debe cancelarlo

    void Start()
    {
        instancia = this;
        activo = false;
        jugador = transform;

        GameObject obj = new GameObject("MuebleFantasma");
        fantasma = obj.AddComponent<SpriteRenderer>();
        fantasma.sortingOrder = 100;
        fantasma.enabled = false;

        // Cartel de ayuda abajo (como el de las puertas)
        Color crema = new Color32(255, 243, 214, 255);
        Transform canvas = AyudaUI.CrearCanvas("CanvasColocar", transform, 15);
        Image fondo = AyudaUI.CrearImagen("Aviso", canvas, Resources.Load<Sprite>("UI/panel_liso"), 3);
        AyudaUI.Colocar(fondo.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 185f), new Vector2(460f, 50f));
        textoAviso = AyudaUI.CrearTexto("Texto", fondo.transform, "", 17, crema);
        textoAviso.alignment = TextAnchor.MiddleCenter;
        AyudaUI.Colocar(textoAviso.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(460f, 50f));
        aviso = fondo.gameObject;
        aviso.SetActive(false);
    }

    // La mochila lo llama al hacer clic derecho en un hueco con muebles
    public static void Empezar(int huecoMochila)
    {
        if (instancia == null) return;
        Ranura ranura = Inventario.instancia.ranuras[huecoMochila];
        Mueble mueble = Catalogo.Buscar(ranura.mueble);
        if (mueble == null) return;

        instancia.hueco = huecoMochila;
        instancia.dibujo = ranura.mueble;
        instancia.sinChoque = mueble.pared || mueble.dibujo == "alfombra";
        instancia.fantasma.sprite = Resources.Load<Sprite>("Hogar/muebles/" + ranura.mueble);
        instancia.fantasma.enabled = true;
        instancia.frameInicio = Time.frameCount;
        activo = true;
    }

    void Update()
    {
        if (Time.timeScale == 0f || Mouse.current == null) return;

        Vector3 raton = PosicionRaton();
        if (activo) Colocando(raton);
        else Recoger(raton);
    }

    // ---------------- Colocando un mueble ----------------

    void Colocando(Vector3 raton)
    {
        // Si el hueco de la mochila ya no tiene ese mueble (se ha movido), se cancela
        Ranura ranura = Inventario.instancia.ranuras[hueco];
        if (ranura.mueble != dibujo || Vida.desmayado || InterfazInventario.abierto)
        {
            Terminar();
            return;
        }

        // Posición en una cuadrícula de media casilla, con la base un poco por debajo del ratón
        Vector3 posicion = new Vector3(Mathf.Round(raton.x * 2f) / 2f, Mathf.Round((raton.y - 0.3f) * 2f) / 2f, 0f);
        bool cerca = Vector2.Distance(posicion, jugador.position) <= alcance;
        bool libre = sinChoque || SitioLibre(posicion);
        bool sePuede = cerca && libre;

        fantasma.transform.position = posicion;
        fantasma.color = sePuede ? new Color(0.6f, 1f, 0.6f, 0.7f) : new Color(1f, 0.45f, 0.45f, 0.55f);

        if (!cerca) Mostrar("Demasiado lejos: acércate más");
        else if (!libre) Mostrar("Ahí no cabe: busca un sitio libre");
        else Mostrar("Clic: poner " + ranura.nombre + "     Clic derecho o Esc: cancelar");

        if (Time.frameCount == frameInicio) return;

        if (Mouse.current.leftButton.wasPressedThisFrame && sePuede)
        {
            MuebleColocado.Crear(dibujo, posicion);
            Inventario.instancia.QuitarUnoDe(hueco);
            Terminar();
        }
        else if (Mouse.current.rightButton.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Terminar();
        }
    }

    // ¿Hay algo sólido donde iría la base del mueble? (los "trigger" como puertas y zonas no cuentan)
    bool SitioLibre(Vector3 posicion)
    {
        float ancho = fantasma.sprite.bounds.size.x * 0.8f;
        Collider2D[] choques = Physics2D.OverlapBoxAll(posicion + new Vector3(0f, 0.15f, 0f), new Vector2(ancho, 0.3f), 0f);
        foreach (Collider2D col in choques)
        {
            if (!col.isTrigger) return false;
        }
        return true;
    }

    void Terminar()
    {
        activo = false;
        hueco = -1;
        fantasma.enabled = false;
        aviso.SetActive(false);
    }

    // ---------------- Recoger un mueble puesto ----------------

    void Recoger(Vector3 raton)
    {
        MuebleColocado encima = null;
        if (!InterfazAbierta.Alguna() && !Banco.sentado && !Vida.desmayado)
        {
            foreach (MuebleColocado mueble in MuebleColocado.todos)
            {
                Bounds b = mueble.sr.bounds;
                bool dentro = raton.x >= b.min.x && raton.x <= b.max.x && raton.y >= b.min.y && raton.y <= b.max.y;
                if (dentro && Vector2.Distance(mueble.transform.position, jugador.position) <= alcance) { encima = mueble; break; }
            }
        }

        if (encima == null)
        {
            aviso.SetActive(false);
            return;
        }

        Mueble datos = Catalogo.Buscar(encima.dibujo);
        Mostrar("Clic derecho: guardar " + (datos != null ? datos.nombre : "el mueble") + " en la mochila");

        if (Mouse.current.rightButton.wasPressedThisFrame && datos != null)
        {
            if (Inventario.instancia.GuardarMueble(datos))
            {
                TextoFlotante.Crear("+1 " + datos.nombre, encima.transform.position + new Vector3(0f, 1.2f, 0f));
                Destroy(encima.gameObject);
            }
            else
            {
                Mostrar("La mochila está llena");
            }
        }
    }

    // ---------------- Ayudas ----------------

    Vector3 PosicionRaton()
    {
        Camera camara = Camera.main;
        Vector2 pantalla = Mouse.current.position.ReadValue();
        Vector3 mundo = camara.ScreenToWorldPoint(new Vector3(pantalla.x, pantalla.y, -camara.transform.position.z));
        mundo.z = 0f;
        return mundo;
    }

    void Mostrar(string texto)
    {
        textoAviso.text = texto;
        aviso.SetActive(true);
    }
}
