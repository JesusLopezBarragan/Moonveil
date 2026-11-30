// Datos que se leen del archivo Resources/Mapas/<mapa>/extras.json con JsonUtility.
// Cada ObjetoExtra es un árbol, roca, etc. que se añade a ese mapa.
[System.Serializable]
public class ObjetoExtra
{
    public string tipo;   // nombre del objeto que se copia: "Pino", "Roca", "Arce"...
    public float x;
    public float y;
}

// Un objeto de fiesta (árbol de Navidad, calabaza de Halloween, seta gigante...).
// Su dibujo está en Resources/Mapas/<mapa>/fiesta/<dibujo>.png
// (o <dibujo>_0.png, <dibujo>_1.png... si tiene animación).
[System.Serializable]
public class ObjetoFiesta
{
    public string dibujo;
    public float x;
    public float y;
    public string efecto;   // "" (nada), "parpadeo", "flotar" o "luciernaga" (parpadea y flota)
    public bool solido;     // si tiene collider para no atravesarlo
    public bool encima;     // si se dibuja por encima de todo (fantasmas, luciérnagas)
}

// JsonUtility no sabe leer un array suelto, así que lo metemos dentro de una clase
[System.Serializable]
public class ListaExtras
{
    public ObjetoExtra[] extras;
    public ObjetoFiesta[] fiesta;
}
