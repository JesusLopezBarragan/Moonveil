using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// Los 4 mapas que se eligen en el menú: Nieve, Montaña, Bosque y Otoño.
// No son escenas distintas: al cargar la Granja se transforma el mapa de siempre:
//   1. Se cambian los tiles por los del tema (Resources/Mapas/<carpeta>/tiles).
//   2. En algunos mapas se da la vuelta al mapa de izquierda a derecha (espejo).
//   3. Se añaden árboles, rocas... de la lista Resources/Mapas/<carpeta>/extras.json.
//   4. Se cambian los dibujos de la decoración (Resources/Mapas/<carpeta>/objetos).
public static class Mapas
{
    // El menú pone aquí el mapa elegido. -1 = el mapa original (por ejemplo, si se da a Play en la Granja directamente)
    public static int elegido = -1;

    public static readonly string[] nombres = { "Nieve", "Montaña", "Bosque", "Otoño" };
    private static readonly string[] carpetas = { "nieve", "montana", "bosque", "otono" };
    private static readonly bool[] espejos = { true, false, false, true };

    private const float ANCHO = 96f;   // ancho del mapa en casillas: el espejo cambia x por 96 - x
    private static bool espejo = false;

    // Si el mapa está dado la vuelta, devuelve la posición reflejada (la usan la tienda y la mina)
    public static Vector3 Mover(Vector3 posicion)
    {
        if (espejo) return new Vector3(ANCHO - posicion.x, posicion.y, posicion.z);
        return posicion;
    }

    public static void Aplicar(Scene escena)
    {
        espejo = false;
        if (elegido < 0) return; // mapa original: no se cambia nada

        espejo = espejos[elegido];
        CambiarTiles();
        if (espejo) ReflejarObjetos(escena);
        AnadirExtras(escena);
        CambiarDibujos();
    }

    // ---------------- 1. Tiles ----------------

    static void CambiarTiles()
    {
        // Guardamos los tiles nuevos que vamos creando para no crear el mismo dos veces
        Dictionary<string, Tile> nuevos = new Dictionary<string, Tile>();

        foreach (Tilemap mapa in Object.FindObjectsByType<Tilemap>(FindObjectsSortMode.None))
        {
            // Copiamos todas las casillas y vaciamos el tilemap
            BoundsInt limites = mapa.cellBounds;
            TileBase[] tiles = mapa.GetTilesBlock(limites);
            mapa.ClearAllTiles();

            int i = 0;
            foreach (Vector3Int casilla in limites.allPositionsWithin)
            {
                TileBase original = tiles[i];
                i++;
                if (original == null) continue;

                // Con espejo, la casilla x pasa a 95 - x y los tiles "izquierda" se cambian por "derecha"
                Vector3Int destino = casilla;
                string nombre = original.name;
                if (espejo)
                {
                    destino = new Vector3Int((int)ANCHO - 1 - casilla.x, casilla.y, casilla.z);
                    nombre = CambiarLado(nombre);
                }

                mapa.SetTile(destino, TileDelTema(nombre, original, nuevos));
            }
        }
    }

    static Tile TileDelTema(string nombre, TileBase original, Dictionary<string, Tile> nuevos)
    {
        if (nuevos.ContainsKey(nombre)) return nuevos[nombre];

        Tile tile = ScriptableObject.CreateInstance<Tile>();
        tile.name = nombre; // mismo nombre que el original: las herramientas buscan "cesped..." y "tierra_arada"
        tile.sprite = Resources.Load<Sprite>("Mapas/" + carpetas[elegido] + "/tiles/" + nombre);

        // El agua no se puede pisar: copiamos el tipo de colisión del tile original
        Tile tileOriginal = original as Tile;
        if (tileOriginal != null) tile.colliderType = tileOriginal.colliderType;

        nuevos[nombre] = tile;
        return tile;
    }

    static string CambiarLado(string nombre)
    {
        if (nombre.Contains("izquierda")) return nombre.Replace("izquierda", "derecha");
        if (nombre.Contains("derecha")) return nombre.Replace("derecha", "izquierda");
        return nombre;
    }

    // ---------------- 2. Espejo ----------------

    static void ReflejarObjetos(Scene escena)
    {
        foreach (GameObject raiz in escena.GetRootGameObjects())
        {
            // La cámara también, para que empiece encima del jugador y no cruce todo el mapa
            if (raiz.GetComponent<Camera>() != null)
            {
                Reflejar(raiz.transform);
                continue;
            }

            // Esto no está en el mapa: la interfaz y el Grid (sus tiles ya se han reflejado)
            if (raiz.GetComponent<Canvas>() != null || raiz.GetComponent<EventSystem>() != null ||
                raiz.GetComponent<Grid>() != null) continue;

            // Si el objeto se ve (o es el jugador) se mueve él. Si no, es un contenedor
            // (Arboles, Edificios, Huerto...) y se mueven sus hijos.
            // Los "Limites" del mapa son iguales por los dos lados y no tienen hijos, así que no cambian.
            if (raiz.GetComponent<SpriteRenderer>() != null || raiz.GetComponent<Rigidbody2D>() != null)
            {
                Reflejar(raiz.transform);
            }
            else
            {
                foreach (Transform hijo in raiz.transform)
                {
                    Reflejar(hijo);
                }
            }
        }
    }

    static void Reflejar(Transform objeto)
    {
        Vector3 p = objeto.position;
        objeto.position = new Vector3(ANCHO - p.x, p.y, p.z);
    }

    // ---------------- 3. Decoración extra ----------------

    static void AnadirExtras(Scene escena)
    {
        TextAsset archivo = Resources.Load<TextAsset>("Mapas/" + carpetas[elegido] + "/extras");
        if (archivo == null) return;
        ListaExtras lista = JsonUtility.FromJson<ListaExtras>(archivo.text);

        // Plantas pequeñas que se quitan si cae algo nuevo encima
        List<GameObject> plantas = new List<GameObject>();
        foreach (SpriteRenderer sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
        {
            string n = sr.gameObject.name;
            if (n.StartsWith("HierbaAlta") || n.StartsWith("Flores") || n.StartsWith("Setas")) plantas.Add(sr.gameObject);
        }

        foreach (ObjetoExtra extra in lista.extras)
        {
            GameObject plantilla = BuscarPlantilla(escena, extra.tipo);
            if (plantilla == null) continue;

            Vector3 posicion = new Vector3(extra.x, extra.y, 0f);
            QuitarPlantas(plantas, posicion);

            // Copiamos un objeto que ya existe (así tiene su dibujo y su collider) en el mismo contenedor
            GameObject nuevo = Object.Instantiate(plantilla, posicion, Quaternion.identity, plantilla.transform.parent);
            nuevo.name = extra.tipo; // sin "(Clone)": así se puede romper con las herramientas
        }

        if (lista.fiesta != null) AnadirFiesta(lista.fiesta, plantas);
    }

    static void QuitarPlantas(List<GameObject> plantas, Vector3 posicion)
    {
        foreach (GameObject planta in plantas)
        {
            if (planta != null && Vector2.Distance(planta.transform.position, posicion) < 0.8f) Object.Destroy(planta);
        }
    }

    // ---------------- 3b. Fiesta de cada mapa ----------------
    // Nieve = Navidad, Otoño = Halloween, Montaña = hitos de piedras, Bosque = bosque encantado

    static void AnadirFiesta(ObjetoFiesta[] objetos, List<GameObject> plantas)
    {
        foreach (ObjetoFiesta f in objetos)
        {
            Sprite[] fotogramas = Fotogramas("Mapas/" + carpetas[elegido] + "/fiesta/" + f.dibujo);
            if (fotogramas.Length == 0) continue;

            Vector3 posicion = new Vector3(f.x, f.y, 0f);
            if (!f.encima) QuitarPlantas(plantas, posicion);

            GameObject obj = new GameObject("Fiesta_" + f.dibujo);
            obj.transform.position = posicion;
            SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = fotogramas[0];
            if (f.encima) sr.sortingOrder = 5; // fantasmas y luciérnagas: por encima de los árboles

            if (f.solido)
            {
                // Collider pequeño en la base, como los árboles: se puede pasar por detrás
                BoxCollider2D col = obj.AddComponent<BoxCollider2D>();
                col.size = new Vector2(0.8f, 0.35f);
                col.offset = new Vector2(0f, 0.18f);
            }

            // Si tiene varios dibujos, se van alternando (parpadeo)
            if (fotogramas.Length > 1)
            {
                AnimacionSencilla animacion = obj.AddComponent<AnimacionSencilla>();
                animacion.fotogramas = fotogramas;
            }

            if (f.efecto == "flotar")
            {
                obj.AddComponent<Flotar>();
            }
            else if (f.efecto == "luciernaga")
            {
                Flotar flotar = obj.AddComponent<Flotar>();
                flotar.altura = 0.3f;
                flotar.vaiven = 0.4f;
                flotar.velocidad = 1.2f;
            }
        }
    }

    // Carga un dibujo suelto ("lapida") o todos sus fotogramas ("caldero_0", "caldero_1"...)
    static Sprite[] Fotogramas(string ruta)
    {
        List<Sprite> lista = new List<Sprite>();
        Sprite unico = Resources.Load<Sprite>(ruta);
        if (unico != null)
        {
            lista.Add(unico);
            return lista.ToArray();
        }

        int i = 0;
        Sprite siguiente = Resources.Load<Sprite>(ruta + "_" + i);
        while (siguiente != null)
        {
            lista.Add(siguiente);
            i++;
            siguiente = Resources.Load<Sprite>(ruta + "_" + i);
        }
        return lista.ToArray();
    }

    static GameObject BuscarPlantilla(Scene escena, string tipo)
    {
        foreach (GameObject raiz in escena.GetRootGameObjects())
        {
            if (raiz.name == tipo) return raiz;
            foreach (Transform hijo in raiz.transform)
            {
                if (hijo.name == tipo) return hijo.gameObject;
            }
        }
        Debug.LogWarning("Mapas: no hay ningún objeto llamado " + tipo + " para copiarlo");
        return null;
    }

    // ---------------- 4. Dibujos ----------------

    // Cambia cada dibujo por el del tema si existe uno con el mismo nombre.
    // Es public porque el instalador lo vuelve a llamar al final, para la tienda y la mina.
    public static void CambiarDibujos()
    {
        if (elegido < 0) return;

        foreach (SpriteRenderer sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
        {
            if (sr.sprite == null) continue;
            Sprite delTema = Resources.Load<Sprite>("Mapas/" + carpetas[elegido] + "/objetos/" + sr.sprite.name);
            if (delTema != null) sr.sprite = delTema;

            // Las casas, el granero y la tienda llevan adornos de fiesta en el tejado
            if (System.Array.IndexOf(edificios, sr.sprite.name) >= 0) PonerAdorno(sr);
        }
    }

    private static readonly string[] edificios = { "casa", "casa_azul", "casa_verde", "granero", "tienda_exterior", "muebleria_exterior" };

    // Luces de Navidad, telarañas, banderines o enredadera encima del edificio
    static void PonerAdorno(SpriteRenderer edificio)
    {
        if (edificio.transform.Find("Adorno") != null) return; // ya lo tiene

        Sprite[] fotogramas = Fotogramas("Mapas/" + carpetas[elegido] + "/fiesta/adorno_" + edificio.sprite.name);
        if (fotogramas.Length == 0) return;

        // El adorno es un dibujo del mismo tamaño que el edificio, puesto justo encima
        GameObject adorno = new GameObject("Adorno");
        adorno.transform.SetParent(edificio.transform, false);
        // Un poquito más abajo (no se nota): como los dibujos se ordenan por altura,
        // así se dibuja justo después del edificio y no tapa lo que esté delante
        adorno.transform.localPosition = new Vector3(0f, -0.01f, 0f);
        SpriteRenderer sr = adorno.AddComponent<SpriteRenderer>();
        sr.sprite = fotogramas[0];
        sr.sortingOrder = edificio.sortingOrder;

        if (fotogramas.Length > 1)
        {
            AnimacionSencilla animacion = adorno.AddComponent<AnimacionSencilla>();
            animacion.fotogramas = fotogramas;
        }
    }
}
