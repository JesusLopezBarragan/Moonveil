// Un hueco del inventario: qué objeto hay y cuántos.
// Si nombre está vacío ("") es que el hueco está libre.
[System.Serializable]
public class Ranura
{
    public string nombre = "";
    public int cantidad = 0;

    // NUEVO: si el hueco tiene una herramienta (movida desde la barra), está aquí.
    // Las herramientas no se apilan: cantidad = 1.
    public Herramienta herramienta = null;

    // NUEVO: si el hueco tiene muebles (comprados o fabricados), aquí va su dibujo ("sofa", "cuadro"...).
    // Los muebles iguales sí se apilan.
    public string mueble = "";

    public bool EstaVacia()
    {
        return nombre == "";
    }

    // NUEVO: crea un hueco con una herramienta dentro
    public static Ranura ConHerramienta(Herramienta herramienta)
    {
        Ranura ranura = new Ranura();
        ranura.nombre = herramienta.nombre;
        ranura.cantidad = 1;
        ranura.herramienta = herramienta;
        return ranura;
    }
}
