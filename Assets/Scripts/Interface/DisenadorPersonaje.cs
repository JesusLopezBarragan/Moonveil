using UnityEngine;
using UnityEngine.UIElements;

// La pantalla "DISEÑA TU PERSONAJE" del menú (UI Toolkit).
// Peinado, parte de arriba y de abajo se cambian con < >; los colores, con cuadraditos de color.
// La vista previa son varias imágenes una encima de otra (una por capa), cada una teñida de su color.
public class DisenadorPersonaje
{
    private VisualElement pantalla;
    private VisualElement vista;
    private Label valorPeinado, valorArriba, valorAbajo;
    private VisualElement coloresPelo, coloresOjos, coloresPiel, coloresArriba, coloresAbajo;
    private System.Action alTerminar;   // lo que hace el menú cuando se pulsa LISTO

    private string[] direcciones = { "abajo", "lado", "arriba" };
    private int direccion = 0;

    public DisenadorPersonaje(VisualElement raiz, System.Action alTerminar)
    {
        this.alTerminar = alTerminar;
        pantalla = raiz.Q<VisualElement>("design-screen");
        vista = raiz.Q<VisualElement>("design-preview");
        valorPeinado = raiz.Q<Label>("valor-pelo");
        valorArriba = raiz.Q<Label>("valor-arriba");
        valorAbajo = raiz.Q<Label>("valor-abajo");
        coloresPelo = raiz.Q<VisualElement>("colores-pelo");
        coloresOjos = raiz.Q<VisualElement>("colores-ojos");
        coloresPiel = raiz.Q<VisualElement>("colores-piel");
        coloresArriba = raiz.Q<VisualElement>("colores-arriba");
        coloresAbajo = raiz.Q<VisualElement>("colores-abajo");
        if (pantalla == null || vista == null || valorPeinado == null || coloresPelo == null)
        {
            Debug.LogError("Faltan elementos de la pantalla de diseño en MainMenu.uxml.");
            return;
        }

        DisenoPersonaje.Cargar();

        // Botones < > : cambian la opción y dan la vuelta al llegar al final (con % se vuelve al principio)
        raiz.Q<Button>("btn-pelo-ant").clicked += () => { DisenoPersonaje.peinado = Anterior(DisenoPersonaje.peinado, DisenoPersonaje.peinados.Length); Pintar(); };
        raiz.Q<Button>("btn-pelo-sig").clicked += () => { DisenoPersonaje.peinado = (DisenoPersonaje.peinado + 1) % DisenoPersonaje.peinados.Length; Pintar(); };
        raiz.Q<Button>("btn-arriba-ant").clicked += () => { DisenoPersonaje.arriba = Anterior(DisenoPersonaje.arriba, DisenoPersonaje.arribas.Length); Pintar(); };
        raiz.Q<Button>("btn-arriba-sig").clicked += () => { DisenoPersonaje.arriba = (DisenoPersonaje.arriba + 1) % DisenoPersonaje.arribas.Length; Pintar(); };
        raiz.Q<Button>("btn-abajo-ant").clicked += () => { DisenoPersonaje.abajo = Anterior(DisenoPersonaje.abajo, DisenoPersonaje.abajos.Length); Pintar(); };
        raiz.Q<Button>("btn-abajo-sig").clicked += () => { DisenoPersonaje.abajo = (DisenoPersonaje.abajo + 1) % DisenoPersonaje.abajos.Length; Pintar(); };

        // Girar la vista previa: de frente, de lado y de espaldas
        raiz.Q<Button>("btn-girar-izq").clicked += () => { direccion = Anterior(direccion, direcciones.Length); Pintar(); };
        raiz.Q<Button>("btn-girar-der").clicked += () => { direccion = (direccion + 1) % direcciones.Length; Pintar(); };

        raiz.Q<Button>("btn-aleatorio").clicked += () => { DisenoPersonaje.Aleatorio(); Pintar(); };
        raiz.Q<Button>("btn-diseno-listo").clicked += () =>
        {
            DisenoPersonaje.Guardar();
            pantalla.style.display = DisplayStyle.None;
            alTerminar();
        };

        // Los cuadraditos de color de cada fila
        CrearMuestras(coloresPelo, DisenoPersonaje.coloresPelo, i => DisenoPersonaje.colorPelo = i);
        CrearMuestras(coloresOjos, DisenoPersonaje.coloresOjos, i => DisenoPersonaje.ojos = i);
        CrearMuestras(coloresPiel, DisenoPersonaje.coloresPiel, i => DisenoPersonaje.piel = i);
        CrearMuestras(coloresArriba, DisenoPersonaje.coloresRopa, i => DisenoPersonaje.colorArriba = i);
        CrearMuestras(coloresAbajo, DisenoPersonaje.coloresPantalon, i => DisenoPersonaje.colorAbajo = i);
        Pintar();
    }

    public void Mostrar()
    {
        pantalla.style.display = DisplayStyle.Flex;
        Pintar();
    }

    int Anterior(int valor, int total)
    {
        valor--;
        if (valor < 0) valor = total - 1;
        return valor;
    }

    // Un botón por color. "elegir" es lo que se hace al pulsarlo (guardar la posición del color)
    void CrearMuestras(VisualElement fila, Color32[] colores, System.Action<int> elegir)
    {
        fila.Clear();
        for (int i = 0; i < colores.Length; i++)
        {
            int indice = i; // copia para que cada botón recuerde su número
            Button muestra = new Button();
            muestra.AddToClassList("muestra-color");
            muestra.style.backgroundColor = (Color)colores[i];
            muestra.clicked += () => { elegir(indice); Pintar(); };
            fila.Add(muestra);
        }
    }

    // Marca el cuadradito elegido de una fila
    void MarcarMuestra(VisualElement fila, int elegida)
    {
        int i = 0;
        foreach (VisualElement muestra in fila.Children())
        {
            muestra.EnableInClassList("muestra-color--elegida", i == elegida);
            i++;
        }
    }

    void Pintar()
    {
        valorPeinado.text = DisenoPersonaje.nombresPeinados[DisenoPersonaje.peinado];
        valorArriba.text = DisenoPersonaje.nombresArribas[DisenoPersonaje.arriba];
        valorAbajo.text = DisenoPersonaje.nombresAbajos[DisenoPersonaje.abajo];
        MarcarMuestra(coloresPelo, DisenoPersonaje.colorPelo);
        MarcarMuestra(coloresOjos, DisenoPersonaje.ojos);
        MarcarMuestra(coloresPiel, DisenoPersonaje.piel);
        MarcarMuestra(coloresArriba, DisenoPersonaje.colorArriba);
        MarcarMuestra(coloresAbajo, DisenoPersonaje.colorAbajo);
        PintarCapas(vista, direcciones[direccion] + "_0");
    }

    // Pone en "contenedor" una imagen por capa, una encima de otra. La usa también la vista previa de la creación.
    public static void PintarCapas(VisualElement contenedor, string dibujo)
    {
        contenedor.Clear();
        AnadirCapa(contenedor, "Personajes/personalizado/" + dibujo, Color.white); // la base: contorno, zapatos...

        string[] carpetas = DisenoPersonaje.CarpetasCapas();
        Color[] colores = DisenoPersonaje.ColoresCapas();
        for (int i = 0; i < carpetas.Length; i++)
        {
            AnadirCapa(contenedor, "Personajes/personalizado/" + carpetas[i] + "/" + dibujo, colores[i]);
        }
    }

    static void AnadirCapa(VisualElement contenedor, string ruta, Color color)
    {
        Sprite dibujo = Resources.Load<Sprite>(ruta);
        if (dibujo == null) return;
        VisualElement capa = new VisualElement();
        capa.AddToClassList("capa-personaje");   // ocupa todo el contenedor (ver MainMenu.uss)
        capa.pickingMode = PickingMode.Ignore;    // que no tape los clics
        capa.style.backgroundImage = new StyleBackground(dibujo);
        capa.style.unityBackgroundImageTintColor = color;
        contenedor.Add(capa);
    }
}
