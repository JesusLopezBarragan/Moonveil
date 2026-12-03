using UnityEngine;
using UnityEngine.SceneManagement;

// La mueblería: otra tienda, al lado de la casa azul, con la puerta mirando al camino del puente del este.
// Dentro, en vez de estanterías, hay muebles de exposición, y detrás del mostrador está Rosa,
// que vende muebles para la casa del jugador. Se monta igual que la tienda (ver MontarTienda).
public static class MontarMuebleria
{
    static Vector3 baseOriginal = new Vector3(59.5f, 56f, 0f);  // centro de abajo del edificio en el mapa original
    static Vector3 centroSala = new Vector3(500f, 0f, 0f);      // la sala mide 15 x 10 casillas

    // Muebles de exposición: dibujo y posición contada desde la esquina de la sala
    static string[] exposicion = { "reloj", "armario", "estanteria", "piano", "chimenea", "cama", "sofa", "lampara", "mesa", "silla", "silla", "planta", "acuario", "oso_gigante", "tocadiscos", "barril", "globo_terraqueo" };
    static Vector2[] posiciones =
    {
        new Vector2(1.3f, 7.3f), new Vector2(2.9f, 7.3f), new Vector2(4.8f, 7.3f), new Vector2(10.1f, 7.3f), new Vector2(13.3f, 7.3f),
        new Vector2(2.1f, 2.6f), new Vector2(4.8f, 4.4f), new Vector2(6.4f, 4.6f), new Vector2(9.8f, 2.2f), new Vector2(8.7f, 2.1f),
        new Vector2(10.9f, 2.1f), new Vector2(1.1f, 4.9f), new Vector2(13.4f, 2.6f), new Vector2(12.3f, 0.7f), new Vector2(4.8f, 1.0f),
        new Vector2(1.0f, 0.8f), new Vector2(7.6f, 7.3f)
    };

    public static void Montar(Scene escena)
    {
        // Mapas.Mover refleja la posición si el mapa elegido está dado la vuelta
        Vector3 baseEdificio = Mapas.Mover(baseOriginal);
        MontarTienda.LimpiarZona(escena, Mapas.Mover(new Vector3(56.2f, 55.4f, 0f)), Mapas.Mover(new Vector3(62.8f, 62.6f, 0f)));
        Vector3 esquina = centroSala + new Vector3(-7.5f, -5f, 0f);

        // ---------- FUERA ----------
        GameObject edificio = MontarTienda.CrearSprite("Muebleria", "Hogar/muebleria_exterior", baseEdificio);
        BoxCollider2D pared = edificio.AddComponent<BoxCollider2D>();
        pared.size = new Vector2(5.8f, 4f);
        pared.offset = new Vector2(0f, 2.4f);

        Puerta puerta = MontarTienda.CrearPuerta("PuertaMuebleria", baseEdificio + new Vector3(0f, -0.4f, 0f), new Vector2(1.4f, 0.8f));
        puerta.entrar = true;
        puerta.destino = esquina + new Vector3(7.5f, 1.8f, 0f);
        puerta.textoAviso = "E: entrar en la mueblería";
        puerta.musicaAlEntrar = MusicaAmbiente.MUSICA_TIENDA;

        // ---------- DENTRO ----------
        GameObject sala = MontarTienda.CrearSprite("MuebleriaDentro", "Hogar/muebleria_interior", centroSala);
        sala.GetComponent<SpriteRenderer>().sortingOrder = -10;

        MontarTienda.CrearPared(esquina + new Vector3(7.5f, 8.9f, 0f), 15f, 2.2f);    // fondo
        MontarTienda.CrearPared(esquina + new Vector3(0.2f, 5f, 0f), 0.5f, 10f);      // izquierda
        MontarTienda.CrearPared(esquina + new Vector3(14.8f, 5f, 0f), 0.5f, 10f);     // derecha
        MontarTienda.CrearPared(esquina + new Vector3(3.25f, 0.25f, 0f), 6.5f, 0.5f); // abajo izquierda
        MontarTienda.CrearPared(esquina + new Vector3(11.75f, 0.25f, 0f), 6.5f, 0.5f);// abajo derecha
        MontarTienda.CrearPared(esquina + new Vector3(7.5f, -0.25f, 0f), 2f, 0.5f);   // debajo de la salida

        // Muebles de exposición (los mismos dibujos que se compran)
        for (int i = 0; i < exposicion.Length; i++)
        {
            CasaJugador.CrearMueble(exposicion[i], esquina + new Vector3(posiciones[i].x, posiciones[i].y, 0f));
        }

        // El mostrador (el mismo de la tienda) y Rosa detrás. Su zona para hablar está delante del mostrador.
        GameObject mostrador = MontarTienda.CrearSprite("MostradorMuebles", "Tienda/mostrador", esquina + new Vector3(11.5f, 4.6f, 0f));
        BoxCollider2D colMostrador = mostrador.AddComponent<BoxCollider2D>();
        colMostrador.size = new Vector2(2.8f, 0.8f);
        colMostrador.offset = new Vector2(0f, 0.4f);

        GameObject vendedora = MontarTienda.CrearSprite("Rosa", "Hogar/vendedora", esquina + new Vector3(11.5f, 5.6f, 0f));
        CircleCollider2D zona = vendedora.AddComponent<CircleCollider2D>();
        zona.isTrigger = true;
        zona.radius = 1.3f;
        zona.offset = new Vector2(0f, -1.3f);
        vendedora.AddComponent<VendedorMuebles>();

        Puerta salida = MontarTienda.CrearPuerta("SalidaMuebleria", esquina + new Vector3(7.5f, 0.6f, 0f), new Vector2(2f, 1f));
        salida.entrar = false;
        salida.destino = baseEdificio + new Vector3(0f, -1.4f, 0f);
        salida.textoAviso = "E: salir de la mueblería";
    }
}
