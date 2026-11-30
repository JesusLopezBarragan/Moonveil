// Los datos de un mueble: cómo se llama, qué dibujo tiene y cuánto cuesta.
// Su dibujo está en Resources/Hogar/muebles/<dibujo>.png
[System.Serializable]
public class Mueble
{
    public string nombre;   // lo que se ve en la lista ("Sofá azul")
    public string dibujo;   // nombre del archivo ("sofa")
    public int precio;      // monedas que cuesta en la mueblería (0 si se fabrica)
    public int madera;      // madera que hace falta en el arcón (0 si se compra)
    public bool pared;      // true = se cuelga en la pared (cuadros, espejos...)

    public Mueble(string nombre, string dibujo, int precio, int madera, bool pared)
    {
        this.nombre = nombre;
        this.dibujo = dibujo;
        this.precio = precio;
        this.madera = madera;
        this.pared = pared;
    }
}
