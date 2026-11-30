using UnityEngine;
using UnityEngine.SceneManagement;

// Hace que se pueda entrar en la casa del jugador (la casa que está al lado de donde empieza).
// Dentro está vacía, solo hay un arcón para fabricar muebles con madera.
// Como la tienda y la mina, la sala de dentro está lejos del mapa (en x = 400).
public static class MontarCasa
{
    static Vector3 centroSala = new Vector3(400f, 0f, 0f); // la sala mide 12 x 9 casillas (3,5 de pared y 5,5 de suelo)

    public static void Montar(Scene escena)
    {
        // 1. Buscar la casa del jugador: la casa (dibujo "casa") más cercana a donde empieza
        Transform jugador = GameObject.FindWithTag("Player").transform;
        SpriteRenderer casa = null;
        float distanciaMenor = 9999f;
        foreach (SpriteRenderer sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
        {
            if (sr.sprite == null || sr.sprite.name != "casa") continue;
            float distancia = Vector2.Distance(sr.transform.position, jugador.position);
            if (distancia < distanciaMenor)
            {
                distanciaMenor = distancia;
                casa = sr;
            }
        }
        if (casa == null)
        {
            Debug.LogWarning("MontarCasa: no encuentro la casa del jugador");
            return;
        }

        Vector3 baseCasa = casa.transform.position;
        Vector3 esquina = centroSala + new Vector3(-6f, -4.5f, 0f); // esquina de abajo a la izquierda de la sala

        // 2. FUERA: una zona delante de la puerta de la casa
        Puerta entrada = MontarTienda.CrearPuerta("PuertaCasa", baseCasa + new Vector3(0f, 0.3f, 0f), new Vector2(1.4f, 1f));
        entrada.entrar = true;
        entrada.destino = esquina + new Vector3(6f, 1.8f, 0f);
        entrada.textoAviso = "E: entrar en casa";

        // 3. DENTRO: la sala, sus paredes invisibles y la salida
        GameObject sala = MontarTienda.CrearSprite("CasaDentro", "Hogar/casa_interior", centroSala);
        sala.GetComponent<SpriteRenderer>().sortingOrder = -10;

        MontarTienda.CrearPared(esquina + new Vector3(6f, 7.4f, 0f), 12f, 3.2f);    // fondo (la pared alta)
        MontarTienda.CrearPared(esquina + new Vector3(0.2f, 4.5f, 0f), 0.5f, 9f);   // izquierda
        MontarTienda.CrearPared(esquina + new Vector3(11.8f, 4.5f, 0f), 0.5f, 9f);  // derecha
        MontarTienda.CrearPared(esquina + new Vector3(2.5f, 0.25f, 0f), 5f, 0.5f);  // abajo, a la izquierda de la puerta
        MontarTienda.CrearPared(esquina + new Vector3(9.5f, 0.25f, 0f), 5f, 0.5f);  // abajo, a la derecha de la puerta
        MontarTienda.CrearPared(esquina + new Vector3(6f, -0.25f, 0f), 2f, 0.5f);   // debajo de la puerta

        Puerta salida = MontarTienda.CrearPuerta("SalidaCasa", esquina + new Vector3(6f, 0.6f, 0f), new Vector2(2f, 1f));
        salida.entrar = false;
        salida.destino = baseCasa + new Vector3(0f, -0.9f, 0f);
        salida.textoAviso = "E: salir de casa";

        // 4. El arcón, en la esquina del fondo a la izquierda
        GameObject arcon = MontarTienda.CrearSprite("Arcon", "Hogar/arcon", esquina + new Vector3(1.4f, 5.2f, 0f));
        BoxCollider2D tapa = arcon.AddComponent<BoxCollider2D>();
        tapa.size = new Vector2(1.4f, 0.5f);
        tapa.offset = new Vector2(0f, 0.25f);
        CircleCollider2D zona = arcon.AddComponent<CircleCollider2D>(); // zona para abrirlo
        zona.isTrigger = true;
        zona.radius = 1.2f;
        arcon.AddComponent<Arcon>();

        // 5. Los huecos para los muebles que compres o fabriques
        CasaJugador.Preparar(esquina);
    }
}
