using UnityEngine;

// La mochila del jugador: 5 filas x 5 columnas = 25 huecos.
// En cada hueco caben hasta 99 objetos iguales (como en Stardew Valley).
public class Inventario : MonoBehaviour
{
    // static: así cualquier script puede hacer Inventario.instancia.Guardar(...)
    public static Inventario instancia;

    public const int FILAS = 5;
    public const int COLUMNAS = 5;
    public int maximoPorRanura = 99;

    public Ranura[] ranuras = new Ranura[FILAS * COLUMNAS];

    void Awake()
    {
        instancia = this;

        // Al principio todos los huecos están vacíos
        for (int i = 0; i < ranuras.Length; i++)
        {
            ranuras[i] = new Ranura();
        }
    }

    // Mete objetos en la mochila. Devuelve false si no caben todos.
    public bool Guardar(string nombre, int cantidad)
    {
        while (cantidad > 0)
        {
            int i = BuscarRanura(nombre);
            if (i == -1)
            {
                Debug.Log("La mochila está llena");
                return false;
            }

            ranuras[i].nombre = nombre;

            // Metemos lo que quepa en ese hueco; si sobra, la vuelta siguiente busca otro hueco
            int cabe = maximoPorRanura - ranuras[i].cantidad;
            int meter = Mathf.Min(cabe, cantidad);
            ranuras[i].cantidad += meter;
            cantidad -= meter;
        }
        return true;
    }

    // Busca dónde meter un objeto: primero un hueco con el mismo objeto que no esté lleno,
    // y si no hay, el primer hueco vacío. Si no hay ninguno devuelve -1.
    int BuscarRanura(string nombre)
    {
        for (int i = 0; i < ranuras.Length; i++)
        {
            // (los huecos con herramienta no se apilan)
            if (ranuras[i].herramienta == null && ranuras[i].mueble == "" && ranuras[i].nombre == nombre && ranuras[i].cantidad < maximoPorRanura) return i;
        }
        for (int i = 0; i < ranuras.Length; i++)
        {
            if (ranuras[i].EstaVacia()) return i;
        }
        return -1;
    }

    // Cuenta cuántos objetos de un tipo hay en total en la mochila
    public int Contar(string nombre)
    {
        int total = 0;
        for (int i = 0; i < ranuras.Length; i++)
        {
            if (ranuras[i].nombre == nombre) total += ranuras[i].cantidad;
        }
        return total;
    }

    // NUEVO (arcón): saca "cantidad" objetos de un tipo. Devuelve false si no hay suficientes (y no saca nada).
    public bool Quitar(string nombre, int cantidad)
    {
        if (Contar(nombre) < cantidad) return false;

        // Vamos vaciando huecos de ese objeto hasta quitar todo lo que hace falta
        for (int i = 0; i < ranuras.Length && cantidad > 0; i++)
        {
            if (ranuras[i].nombre != nombre) continue;

            int quitar = Mathf.Min(ranuras[i].cantidad, cantidad);
            ranuras[i].cantidad -= quitar;
            cantidad -= quitar;
            if (ranuras[i].cantidad == 0) ranuras[i] = new Ranura(); // el hueco se queda vacío
        }
        return true;
    }

    // ---------------- NUEVO: muebles en la mochila ----------------

    // Hueco donde cabe un mueble más: uno con el mismo mueble que no esté lleno, o uno vacío (-1 = no cabe)
    int BuscarRanuraMueble(Mueble mueble)
    {
        for (int i = 0; i < ranuras.Length; i++)
        {
            if (ranuras[i].mueble == mueble.dibujo && ranuras[i].cantidad < maximoPorRanura) return i;
        }
        for (int i = 0; i < ranuras.Length; i++)
        {
            if (ranuras[i].EstaVacia()) return i;
        }
        return -1;
    }

    public bool CabeMueble(Mueble mueble)
    {
        return BuscarRanuraMueble(mueble) != -1;
    }

    // Mete un mueble en la mochila. Devuelve false si no cabe.
    public bool GuardarMueble(Mueble mueble)
    {
        int i = BuscarRanuraMueble(mueble);
        if (i == -1) return false;

        ranuras[i].nombre = mueble.nombre;
        ranuras[i].mueble = mueble.dibujo;
        ranuras[i].cantidad++;
        return true;
    }

    // Quita uno de lo que haya en un hueco concreto (al colocar un mueble)
    public void QuitarUnoDe(int i)
    {
        ranuras[i].cantidad--;
        if (ranuras[i].cantidad <= 0) ranuras[i] = new Ranura(); // el hueco se queda vacío
    }

    // NUEVO (tienda): saca de la mochila todos los objetos de un tipo y devuelve cuántos había
    public int QuitarTodos(string nombre)
    {
        int total = 0;
        for (int i = 0; i < ranuras.Length; i++)
        {
            if (ranuras[i].nombre == nombre)
            {
                total += ranuras[i].cantidad;
                ranuras[i] = new Ranura(); // el hueco se queda vacío
            }
        }
        return total;
    }
}
