using UnityEngine;
using UnityEngine.SceneManagement;

// La herrería: al lado de la mueblería, con la puerta al mismo camino.
// Dentro hay una fragua con fuego, un yunque y Bruno, el herrero, que mejora las herramientas.
// Se monta igual que la tienda y la mueblería (ver MontarTienda). La sala está en x = 600.
public static class MontarHerreria
{
    static Vector3 baseOriginal = new Vector3(67.5f, 56f, 0f);  // centro de abajo del edificio en el mapa original
    static Vector3 centroSala = new Vector3(600f, 0f, 0f);      // la sala mide 15 x 10 casillas

    public static void Montar(Scene escena)
    {
        // Mapas.Mover refleja la posición si el mapa elegido está dado la vuelta
        Vector3 baseEdificio = Mapas.Mover(baseOriginal);
        MontarTienda.LimpiarZona(escena, Mapas.Mover(new Vector3(64.2f, 55.4f, 0f)), Mapas.Mover(new Vector3(70.8f, 62.6f, 0f)));
        Vector3 esquina = centroSala + new Vector3(-7.5f, -5f, 0f);

        // ---------- FUERA ----------
        GameObject edificio = MontarTienda.CrearSprite("Herreria", "Herreria/herreria_exterior", baseEdificio);
        BoxCollider2D pared = edificio.AddComponent<BoxCollider2D>();
        pared.size = new Vector2(5.8f, 4f);
        pared.offset = new Vector2(0f, 2.4f);

        Puerta puerta = MontarTienda.CrearPuerta("PuertaHerreria", baseEdificio + new Vector3(0f, -0.4f, 0f), new Vector2(1.4f, 0.8f));
        puerta.entrar = true;
        puerta.destino = esquina + new Vector3(7.5f, 1.8f, 0f);
        puerta.textoAviso = "E: entrar en la herrería";
        puerta.musicaAlEntrar = MusicaAmbiente.MUSICA_TIENDA;

        // ---------- DENTRO ----------
        GameObject sala = MontarTienda.CrearSprite("HerreriaDentro", "Herreria/herreria_interior", centroSala);
        sala.GetComponent<SpriteRenderer>().sortingOrder = -10;

        MontarTienda.CrearPared(esquina + new Vector3(7.5f, 8.9f, 0f), 15f, 2.2f);    // fondo
        MontarTienda.CrearPared(esquina + new Vector3(0.2f, 5f, 0f), 0.5f, 10f);      // izquierda
        MontarTienda.CrearPared(esquina + new Vector3(14.8f, 5f, 0f), 0.5f, 10f);     // derecha
        MontarTienda.CrearPared(esquina + new Vector3(3.25f, 0.25f, 0f), 6.5f, 0.5f); // abajo izquierda
        MontarTienda.CrearPared(esquina + new Vector3(11.75f, 0.25f, 0f), 6.5f, 0.5f);// abajo derecha
        MontarTienda.CrearPared(esquina + new Vector3(7.5f, -0.25f, 0f), 2f, 0.5f);   // debajo de la salida

        // La fragua: dos dibujos que se alternan para que el fuego se mueva
        GameObject fragua = MontarTienda.CrearSprite("Fragua", "Herreria/fragua_0", esquina + new Vector3(2.6f, 7.3f, 0f));
        AnimacionSencilla fuego = fragua.AddComponent<AnimacionSencilla>();
        fuego.fotogramas = new Sprite[] { Resources.Load<Sprite>("Herreria/fragua_0"), Resources.Load<Sprite>("Herreria/fragua_1") };
        fuego.tiempoPorFotograma = 0.25f;
        Solido(fragua, new Vector2(2.6f, 1f));

        Solido(MontarTienda.CrearSprite("Expositor", "Herreria/expositor", esquina + new Vector3(5.4f, 7.3f, 0f)), new Vector2(1.8f, 0.6f));
        Solido(MontarTienda.CrearSprite("Yunque", "Herreria/yunque", esquina + new Vector3(3.4f, 4.6f, 0f)), new Vector2(1.4f, 0.5f));
        CasaJugador.CrearMueble("barril", esquina + new Vector3(1.1f, 1f, 0f));
        CasaJugador.CrearMueble("barril", esquina + new Vector3(13.8f, 1f, 0f));

        // El mostrador (el mismo de la tienda) y Bruno detrás. Su zona para hablar está delante del mostrador.
        GameObject mostrador = MontarTienda.CrearSprite("MostradorHerreria", "Tienda/mostrador", esquina + new Vector3(11.5f, 4.6f, 0f));
        Solido(mostrador, new Vector2(2.8f, 0.8f));

        GameObject herrero = MontarTienda.CrearSprite("Bruno", "NPCs/herrero/abajo_0", esquina + new Vector3(11.5f, 5.6f, 0f));
        CircleCollider2D zona = herrero.AddComponent<CircleCollider2D>();
        zona.isTrigger = true;
        zona.radius = 1.3f;
        zona.offset = new Vector2(0f, -1.3f);
        herrero.AddComponent<Herrero>();

        Puerta salida = MontarTienda.CrearPuerta("SalidaHerreria", esquina + new Vector3(7.5f, 0.6f, 0f), new Vector2(2f, 1f));
        salida.entrar = false;
        salida.destino = baseEdificio + new Vector3(0f, -1.4f, 0f);
        salida.textoAviso = "E: salir de la herrería";
    }

    // Pone una caja de choque en la base de un objeto para que el jugador no lo atraviese
    static void Solido(GameObject objeto, Vector2 tamano)
    {
        BoxCollider2D caja = objeto.AddComponent<BoxCollider2D>();
        caja.size = tamano;
        caja.offset = new Vector2(0f, tamano.y / 2f);
    }
}
