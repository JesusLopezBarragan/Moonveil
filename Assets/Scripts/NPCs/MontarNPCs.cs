using UnityEngine;

// Pone los vecinos del pueblo. Cada uno tiene un sitio (en un camino o en la plaza) por el que pasea
// y varias conversaciones. Sus dibujos se hicieron con las mismas capas que el diseñador de personaje.
public static class MontarNPCs
{
    public static void Montar()
    {
        Crear("Lucía", "lucia", 44.2f, 40.2f, new string[][]
        {
            new string[] { "¡Hola! Soy Lucía. Me encanta pasear por la plaza.", "¿Has probado a pescar en el lago? Yo nunca pesco nada...", LineaDelMapa() },
            new string[] { "Dicen que en lo más hondo de la mina hay oro.", "Si encuentras, ¡véndeselo a Tomás en la tienda!" }
        });
        Crear("Mateo", "mateo", 30f, 35.2f, new string[][]
        {
            new string[] { "¡Ey! Soy Mateo y estoy entrenando para ser el más rápido del valle.", "Mantén pulsado Shift para correr. ¡Pero no gastes toda la energía!" },
            new string[] { "Uf, uf... ¡qué cansancio!", "Siéntate en un banco si quieres descansar. ¡Pulsa E al lado!" }
        });
        Crear("Abuela Carmen", "carmen", 55f, 46f, new string[][]
        {
            new string[] { "Ay, hola, cielo. Soy Carmen.", "Cuando era joven este valle estaba lleno de zanahorias.", "Riégalas cada día y crecerán el doble de rápido." },
            new string[] { "¿Ya has visitado la mueblería de Rosa?", "Tiene un oso de peluche enorme... ¡me lo quiero comprar!", LineaDelMapa() }
        });
        Crear("Pablo", "pablo", 62f, 35.2f, new string[][]
        {
            new string[] { "¡Buenas! Soy Pablo, el carpintero... bueno, el aprendiz.", "Con madera puedes fabricar muebles en el arcón de tu casa.", "Mi especialidad es la silla coja. ¡Es arte!" },
            new string[] { "Si talas un árbol, primero queda el tronco.", "Dale unos golpes más con el hacha y conseguirás más madera." }
        });
        Crear("Sofía", "sofia", 47f, 52f, new string[][]
        {
            new string[] { "Hola, soy Sofía. ¿Te gustan las estrellas?", "Por la noche el cielo de Moonveil es precioso.", LineaDelMapa() },
            new string[] { "Si se te olvidan los controles, pulsa P.", "¡Yo me los apunté en la mano!" }
        });
        Crear("Don Ramón", "ramon", 49f, 37f, new string[][]
        {
            new string[] { "Buenos días. Don Ramón, para servirle.", "Llevo cuarenta años sentado en el mismo banco de esta plaza.", "Es el mejor banco del mundo, se lo aseguro." },
            new string[] { "En mis tiempos no había tiendas, ¡ni muebles!", "Dormíamos encima de un fardo de paja... ¡y tan contentos!" }
        });
        Crear("Leo", "leo", 65f, 55.2f, new string[][]
        {
            new string[] { "¡Hola! Soy Leo y estoy buscando setas.", "Las que crecen junto a los árboles son las mejores.", LineaDelMapa() },
            new string[] { "¿Sabías que con el pico se rompen las rocas?", "En la mina hay muchísimas. ¡Y cada nivel tiene más!" }
        });
    }

    static void Crear(string nombre, string carpeta, float x, float y, string[][] conversaciones)
    {
        GameObject obj = new GameObject("NPC_" + nombre);
        obj.transform.position = Mapas.Mover(new Vector3(x, y, 0f)); // en los mapas dados la vuelta, en su sitio

        obj.AddComponent<SpriteRenderer>();

        // Física: se choca con árboles, casas y agua igual que el jugador
        Rigidbody2D rb = obj.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.mass = 5f;

        BoxCollider2D pies = obj.AddComponent<BoxCollider2D>();
        pies.size = new Vector2(0.5f, 0.25f);
        pies.offset = new Vector2(0f, 0.12f);

        CircleCollider2D zona = obj.AddComponent<CircleCollider2D>(); // zona para hablar
        zona.isTrigger = true;
        zona.radius = 1.1f;
        zona.offset = new Vector2(0f, 0.5f);

        NPC npc = obj.AddComponent<NPC>();
        npc.nombre = nombre;
        npc.carpeta = carpeta;
        npc.conversaciones = conversaciones;
    }

    // Una frase distinta según el mapa elegido en el menú (sus fiestas)
    static string LineaDelMapa()
    {
        if (Mapas.elegido == 0) return "¡Feliz Navidad! ¿Has visto el árbol que han puesto en la plaza?";
        if (Mapas.elegido == 1) return "Hay hitos de piedras por todo el monte. ¡Sirven para no perderse!";
        if (Mapas.elegido == 2) return "Por la noche las setas del bosque brillan... ¡es magia!";
        if (Mapas.elegido == 3) return "Uuuh... dicen que hay fantasmas en el cementerio. ¡Feliz Halloween!";
        return "Qué día tan bueno hace hoy en el valle, ¿verdad?";
    }
}
