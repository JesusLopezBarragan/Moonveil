using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

// Monta el sistema de herramientas automáticamente cuando se carga la escena "Granja".
// Así no hay que tocar la escena a mano: al darle a Play ya está todo funcionando.
public static class InstaladorHerramientas
{
    // [RuntimeInitializeOnLoadMethod] hace que Unity llame a este método solo al arrancar el juego
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Registrar()
    {
        SceneManager.sceneLoaded -= AlCargarEscena; // por si acaso, para no apuntarnos dos veces
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        if (escena.name == "Granja")
        {
            Montar(escena);
        }
    }

    static void Montar(Scene escena)
    {
        GameObject jugador = GameObject.FindWithTag("Player");
        GameObject objSuelo = GameObject.Find("Suelo");
        if (jugador == null || objSuelo == null)
        {
            Debug.LogWarning("InstaladorHerramientas: no encuentro al Jugador o el tilemap Suelo");
            return;
        }

        // Si alguien ya ha puesto los scripts a mano en la escena, no hacemos nada
        if (jugador.GetComponent<InventarioHerramientas>() != null) return;

        ObjetoRompible.cambios.Clear(); // NUEVO: partida nueva, nada roto todavía

        // 0. El mapa y el personaje elegidos en el menú (va lo primero: cambia los tiles y mueve los objetos)
        Mapas.Aplicar(escena);
        PonerPersonaje(jugador);

        Tilemap suelo = objSuelo.GetComponent<Tilemap>();

        // 1. Las herramientas del jugador (los iconos están en Assets/Resources/Herramientas)
        InventarioHerramientas inventario = jugador.AddComponent<InventarioHerramientas>();
        inventario.herramientas.Add(new Herramienta("Azada", TipoHerramienta.Azada, Resources.Load<Sprite>("Herramientas/azada")));
        inventario.herramientas.Add(new Herramienta("Regadera", TipoHerramienta.Regadera, Resources.Load<Sprite>("Herramientas/regadera")));
        inventario.herramientas.Add(new Herramienta("Pico", TipoHerramienta.Pico, Resources.Load<Sprite>("Herramientas/pico")));
        inventario.herramientas.Add(new Herramienta("Hacha", TipoHerramienta.Hacha, Resources.Load<Sprite>("Herramientas/hacha")));
        inventario.herramientas.Add(new Herramienta("Semillas de zanahoria", TipoHerramienta.Semillas, Resources.Load<Sprite>("Herramientas/semillas")));
        inventario.herramientas.Add(new Herramienta("Caña de pescar", TipoHerramienta.Cana, Resources.Load<Sprite>("Herramientas/cana")));
        inventario.herramientas.Add(new Herramienta("Espada", TipoHerramienta.Espada, Resources.Load<Sprite>("Herramientas/espada"))); // NUEVO: tecla 7

        // 2. El script que usa las herramientas
        UsarHerramienta usar = jugador.AddComponent<UsarHerramienta>();
        usar.suelo = suelo;
        usar.tileTierra = BuscarTile(suelo, "tierra_arada");

        // 3. La interfaz (barra de abajo)
        GameObject objInterfaz = new GameObject("InterfazHerramientas");
        InterfazHerramientas interfaz = objInterfaz.AddComponent<InterfazHerramientas>();
        interfaz.inventario = inventario;

        // 4. La mochila (inventario de 5x5) y su ventana
        Inventario mochila = jugador.AddComponent<Inventario>();
        GameObject objMochila = new GameObject("InterfazInventario");
        InterfazInventario interfazMochila = objMochila.AddComponent<InterfazInventario>();
        interfazMochila.inventario = mochila;

        // 5. Decimos qué objetos del mapa se pueden romper, con qué herramienta y qué dan
        MarcarRompibles(escena);

        // 6. Quitamos el texto de controles de arriba a la izquierda: ahora están en el panel de ayuda (tecla P)
        GameObject objControles = GameObject.Find("TextoControles");
        if (objControles != null)
        {
            Object.Destroy(objControles);
        }
        new GameObject("InterfazAyuda").AddComponent<InterfazAyuda>();

        // El marcador de zanahorias y monedas (sustituye al texto antiguo de la escena)
        new GameObject("InterfazContadores").AddComponent<InterfazContadores>();

        // NUEVO: la vida del jugador (corazones debajo del marcador) y colocar muebles a mano
        jugador.AddComponent<Vida>();
        new GameObject("InterfazVida").AddComponent<InterfazVida>();
        jugador.AddComponent<ColocarMueble>();

        // 7. La tienda: el edificio de fuera y la sala de dentro con el vendedor
        MontarTienda.Montar(escena);

        // 8. La mina, al final del camino de arriba
        MontarMina.Montar(escena);

        // 9. Los bancos: el jugador se puede sentar en ellos
        PrepararBancos();

        // 10. La casa del jugador (se puede entrar y tiene un arcón) y la mueblería
        MontarCasa.Montar(escena);
        MontarMuebleria.Montar(escena);
        MontarHerreria.Montar(escena); // NUEVO: la herrería, al lado de la mueblería

        // 11. Los vecinos que pasean por el pueblo (se puede hablar con ellos)
        MontarNPCs.Montar();

        // 12. La tienda, la mina y la mueblería se acaban de crear: les ponemos también los dibujos del mapa elegido
        Mapas.CambiarDibujos();

        // 13. NUEVO: si se ha pulsado CARGAR PARTIDA, se pone lo guardado (espera un frame, ver CargarPartida)
        if (Partida.cargarAlEntrar) new GameObject("CargarPartida").AddComponent<CargarPartida>();
    }

    // Carpeta del personaje elegido (dentro de Resources/Personajes). La usa el banco para los dibujos de sentado.
    public static string carpetaPersonaje = "granjero";

    // Pone los dibujos del personaje elegido en el menú (la creación de personaje lo guarda en PlayerPrefs).
    // 0 = granjero (ya tiene sus dibujos en la escena), 1 = aventurera, 2 = explorador
    static void PonerPersonaje(GameObject jugador)
    {
        int personaje = PlayerPrefs.GetInt("moonveil_personaje_predeterminado", 0);
        carpetaPersonaje = "granjero";
        if (personaje == 1) carpetaPersonaje = "aventurera";
        else if (personaje == 2) carpetaPersonaje = "explorador";
        else if (personaje == 3) carpetaPersonaje = "personalizado";

        if (carpetaPersonaje == "personalizado")
        {
            // 3 = el personaje diseñado en el menú: se monta por capas (pelo, ropa, ojos...)
            DisenoPersonaje.Cargar();
            jugador.AddComponent<PersonajeEnCapas>().Montar();
        }
        else if (carpetaPersonaje != "granjero")
        {
            CambiarPersonaje(jugador, carpetaPersonaje);
        }
    }

    // A cada banco del mapa le añadimos una zona para sentarse (un trigger) y el script Banco
    static void PrepararBancos()
    {
        foreach (SpriteRenderer sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
        {
            string nombre = sr.gameObject.name;
            if (nombre != "Banco" && nombre != "TroncoBanco") continue;

            CircleCollider2D zona = sr.gameObject.AddComponent<CircleCollider2D>();
            zona.isTrigger = true;
            zona.radius = 1.1f;
            zona.offset = new Vector2(0f, 0.2f);
            sr.gameObject.AddComponent<Banco>();
        }
    }

    static void CambiarPersonaje(GameObject jugador, string carpeta)
    {
        PlayerAnimacion animacion = jugador.GetComponent<PlayerAnimacion>();
        if (animacion == null) return;

        // Los dibujos están en Resources/Personajes/<carpeta>: "south" = abajo, "north" = arriba, "west" = de lado
        string ruta = "Personajes/" + carpeta + "/";
        animacion.CambiarSprites(Fotogramas(ruta, "south"), Fotogramas(ruta, "north"), Fotogramas(ruta, "west"));
    }

    // PlayerAnimacion usa 3 dibujos: [0] quieto y [1], [2] al andar (se van alternando)
    static Sprite[] Fotogramas(string ruta, string direccion)
    {
        Sprite quieto = Resources.Load<Sprite>(ruta + "quieto_" + direccion);
        Sprite paso = Resources.Load<Sprite>(ruta + "paso_" + direccion);
        return new Sprite[] { quieto, paso, quieto };
    }

    // Busca en el tilemap un tile por su nombre (lo usamos para sacar el tile de tierra arada)
    static TileBase BuscarTile(Tilemap tilemap, string nombre)
    {
        foreach (Vector3Int casilla in tilemap.cellBounds.allPositionsWithin)
        {
            TileBase tile = tilemap.GetTile(casilla);
            if (tile != null && tile.name == nombre) return tile;
        }
        Debug.LogWarning("InstaladorHerramientas: no hay ningún tile llamado " + nombre);
        return null;
    }

    static void MarcarRompibles(Scene escena)
    {
        foreach (GameObject raiz in escena.GetRootGameObjects())
        {
            foreach (SpriteRenderer sr in raiz.GetComponentsInChildren<SpriteRenderer>(true))
            {
                GameObject obj = sr.gameObject;
                string nombre = obj.name;

                // Ojo: "RocaGrande" tiene que ir antes que "Roca", porque también empieza por "Roca"
                if (nombre.StartsWith("RocaGrande")) HacerRompible(obj, TipoHerramienta.Pico, 4, "Piedra", 3);
                else if (nombre.StartsWith("Roca")) HacerRompible(obj, TipoHerramienta.Pico, 2, "Piedra", 1);
                else if (nombre.StartsWith("Tocon")) HacerRompible(obj, TipoHerramienta.Hacha, 3, "Madera", 2);
                else if (nombre.StartsWith("ArbustoBayas")) { } // los arbustos con bayas se quedan
                else if (nombre.StartsWith("Arbusto")) HacerRompible(obj, TipoHerramienta.Hacha, 2, "Fibra", 2);
                else if (nombre.StartsWith("Pino") || nombre.StartsWith("Roble") || nombre.StartsWith("Arce") || nombre.StartsWith("Manzano"))
                {
                    // Árbol: 4 golpes para talarlo (se queda en tronco y da 3 de madera)
                    // y 2 golpes más para quitar el tronco (da 2 de madera más)
                    ObjetoRompible arbol = HacerRompible(obj, TipoHerramienta.Hacha, 4, "Madera", 3);
                    arbol.spriteTronco = Resources.Load<Sprite>("Objetos/tronco_cortado");
                    arbol.golpesTronco = 2;
                }
                else if (nombre.StartsWith("HierbaAlta") || nombre.StartsWith("Flores") || nombre.StartsWith("Setas"))
                {
                    // Las plantas pequeñas no tenían collider. Les ponemos uno "trigger" (no choca, solo detecta)
                    // para que la azada sepa que la casilla está ocupada y el hacha las pueda cortar.
                    if (obj.GetComponent<Collider2D>() == null)
                    {
                        obj.AddComponent<BoxCollider2D>().isTrigger = true;
                    }
                    HacerRompible(obj, TipoHerramienta.Hacha, 1, "Fibra", 1);
                }
            }
        }
    }

    static ObjetoRompible HacerRompible(GameObject obj, TipoHerramienta herramienta, int golpes, string objeto, int cantidad)
    {
        ObjetoRompible rompible = obj.AddComponent<ObjetoRompible>();
        rompible.herramientaNecesaria = herramienta;
        rompible.golpes = golpes;
        rompible.objetoQueDa = objeto;
        rompible.cantidadQueDa = cantidad;
        return rompible;
    }
}
