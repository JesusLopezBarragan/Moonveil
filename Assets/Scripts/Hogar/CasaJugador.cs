using UnityEngine;

// La casa del jugador por dentro: guarda qué huecos están ocupados y coloca los muebles
// que se compran en la mueblería o se fabrican en el arcón.
public static class CasaJugador
{
    private static Vector3 esquina;   // esquina de abajo a la izquierda de la sala (12 x 9 casillas)

    // Huecos para muebles, contados desde la esquina. Se rellenan en este orden.
    private static Vector2[] huecosSuelo =
    {
        new Vector2(3f, 5.3f), new Vector2(5f, 5.3f), new Vector2(7f, 5.3f), new Vector2(9f, 5.3f), new Vector2(10.6f, 5.3f),
        new Vector2(1.6f, 3.3f), new Vector2(3.6f, 3.3f), new Vector2(8.4f, 3.3f), new Vector2(10.4f, 3.3f),
        new Vector2(1.6f, 1.3f), new Vector2(3.4f, 1.3f), new Vector2(8.6f, 1.3f), new Vector2(10.4f, 1.3f)
    };
    private static Vector2[] huecosPared =
    {
        new Vector2(2f, 7.6f), new Vector2(3.8f, 7.6f), new Vector2(8.2f, 7.6f), new Vector2(10f, 7.6f) // en lo alto de la pared
    };
    private static bool[] sueloOcupado;
    private static bool[] paredOcupada;

    // NUEVO (guardar partida): dibujos de los muebles puestos, en orden
    public static System.Collections.Generic.List<string> colocados = new System.Collections.Generic.List<string>();

    // La llama MontarCasa al crear la sala
    public static void Preparar(Vector3 esquinaSala)
    {
        esquina = esquinaSala;
        sueloOcupado = new bool[huecosSuelo.Length];
        paredOcupada = new bool[huecosPared.Length];
        colocados.Clear();
    }

    // ¿Queda sitio para este mueble?
    public static bool HayHueco(Mueble mueble)
    {
        if (sueloOcupado == null) return false; // la casa no está montada
        if (mueble.pared) return BuscarLibre(paredOcupada) >= 0;
        return BuscarLibre(sueloOcupado) >= 0;
    }

    // Pone el mueble en el primer hueco libre (antes hay que mirar HayHueco)
    public static void Colocar(Mueble mueble)
    {
        Vector2 hueco;
        if (mueble.pared)
        {
            int i = BuscarLibre(paredOcupada);
            paredOcupada[i] = true;
            hueco = huecosPared[i];
        }
        else
        {
            int i = BuscarLibre(sueloOcupado);
            sueloOcupado[i] = true;
            hueco = huecosSuelo[i];
        }

        CrearMueble(mueble.dibujo, esquina + new Vector3(hueco.x, hueco.y, 0f));
        colocados.Add(mueble.dibujo);
    }

    static int BuscarLibre(bool[] ocupados)
    {
        for (int i = 0; i < ocupados.Length; i++)
        {
            if (!ocupados[i]) return i;
        }
        return -1; // no hay sitio
    }

    // Crea un mueble con su dibujo. Lo usa también la mueblería para los muebles de exposición.
    public static GameObject CrearMueble(string dibujo, Vector3 posicion)
    {
        GameObject obj = new GameObject("Mueble_" + dibujo);
        obj.transform.position = posicion;
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = Resources.Load<Sprite>("Hogar/muebles/" + dibujo);

        if (dibujo == "alfombra")
        {
            sr.sortingOrder = -5; // en el suelo, por debajo de todo lo demás (y sin collider: se pisa)
        }
        else
        {
            // Collider en la base, como los árboles: no se atraviesa pero se puede pasar por detrás
            BoxCollider2D col = obj.AddComponent<BoxCollider2D>();
            col.size = new Vector2(sr.sprite.bounds.size.x * 0.8f, 0.3f);
            col.offset = new Vector2(0f, 0.15f);
        }

        // La chimenea y el acuario tienen un segundo dibujo: se van alternando
        Sprite segundo = Resources.Load<Sprite>("Hogar/muebles/" + dibujo + "_1");
        if (segundo != null)
        {
            AnimacionSencilla animacion = obj.AddComponent<AnimacionSencilla>();
            animacion.fotogramas = new Sprite[] { sr.sprite, segundo };
            animacion.tiempoPorFotograma = 0.25f;
        }
        return obj;
    }
}
