using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

// Hace que el jugador use la herramienta seleccionada sobre la casilla que tiene delante.
// Se usa con ESPACIO o con el CLIC IZQUIERDO del ratón.
public class UsarHerramienta : MonoBehaviour
{
    [Header("Mapa")]
    public Tilemap suelo;            // el tilemap "Suelo" (césped, caminos, tierra...)
    public TileBase tileTierra;      // el tile de tierra arada

    [Header("Ajustes")]
    public float tiempoUso = 0.3f;       // lo que dura la animación de usar la herramienta
    public float duracionRiego = 30f;    // segundos que la tierra se queda mojada
    public Color colorMojado = new Color(0.65f, 0.55f, 0.5f);

    private InventarioHerramientas inventario;
    private PlayerMovement movimiento;
    private Collider2D colliderJugador;
    private SpriteRenderer srJugador;

    private SpriteRenderer selector;          // cuadrado que marca la casilla objetivo
    private SpriteRenderer herramientaEnMano; // dibujo de la herramienta al usarla
    private bool usando = false;
    private bool animando = false;   // NUEVO: true mientras Animar o Atacar mueven la herramienta
    private Rigidbody2D rbJugador;   // NUEVO: para saber si anda (la herramienta se balancea un poco)
    private int combo = 0;           // NUEVO: cada tajo de espada va hacia un lado distinto
    private Sprite spriteTajo;

    // Casillas mojadas y los segundos que les quedan para secarse
    private Dictionary<Vector3Int, float> casillasMojadas = new Dictionary<Vector3Int, float>();

    void Start()
    {
        inventario = GetComponent<InventarioHerramientas>();
        movimiento = GetComponent<PlayerMovement>();
        colliderJugador = GetComponent<Collider2D>();
        srJugador = GetComponent<SpriteRenderer>();
        rbJugador = GetComponent<Rigidbody2D>();
        spriteTajo = Resources.Load<Sprite>("Combate/tajo");

        // Creamos el selector de casilla
        GameObject objSelector = new GameObject("SelectorCasilla");
        selector = objSelector.AddComponent<SpriteRenderer>();
        selector.sprite = Resources.Load<Sprite>("UI/selector_casilla");
        selector.sortingOrder = -5; // encima del suelo pero debajo de los objetos

        // Creamos el objeto que enseña la herramienta en la mano (empieza escondido)
        GameObject objHerramienta = new GameObject("HerramientaEnMano");
        objHerramienta.transform.SetParent(transform);
        herramientaEnMano = objHerramienta.AddComponent<SpriteRenderer>();
        herramientaEnMano.enabled = false;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // el juego está en pausa: no se hace nada
        if (Banco.sentado || InterfazAbierta.Alguna()) return; // sentado en un banco o con una ventana abierta

        // La caña no se usa sobre una casilla (de eso se encarga ZonaPesca con la tecla E),
        // así que con ella en la mano se esconde el selector y no hacen nada Espacio ni el clic
        // (si el hueco de la barra está vacío, HerramientaActual() es null)
        Herramienta actual = inventario.HerramientaActual();
        bool conCana = actual != null && actual.tipo == TipoHerramienta.Cana;
        bool conEspada = actual != null && actual.tipo == TipoHerramienta.Espada;
        selector.enabled = !conCana && !conEspada;
        if (conCana)
        {
            Secar(); // la tierra mojada se sigue secando
            return;
        }

        // NUEVO: la espada tampoco va sobre una casilla: Espacio o clic atacan hacia donde mira el jugador
        if (conEspada)
        {
            bool ataque = (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) ||
                          (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
            if (ataque && !usando && !InterfazInventario.abierto && !Vida.desmayado) StartCoroutine(Atacar(actual));
            Secar();
            return;
        }

        Vector3Int casilla = CasillaObjetivo();

        // 1. Mover el selector a la casilla y pintarlo blanco (se puede) o rojo (no se puede)
        selector.transform.position = suelo.GetCellCenterWorld(casilla);
        if (PuedeUsar(casilla)) selector.color = new Color(1f, 1f, 1f, 0.9f);
        else selector.color = new Color(1f, 0.4f, 0.4f, 0.5f);

        // 2. Usar la herramienta al pulsar Espacio o el clic izquierdo
        bool pulsado = false;
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) pulsado = true;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) pulsado = true;

        // con la mochila abierta no se usan herramientas, y un hueco vacío de la barra no hace nada
        if (pulsado && !usando && !InterfazInventario.abierto && inventario.HerramientaActual() != null)
        {
            StartCoroutine(Usar(casilla));
        }

        // 3. Ir secando la tierra mojada
        Secar();
    }

    // La casilla que está justo delante del jugador, según hacia dónde mira
    Vector3Int CasillaObjetivo()
    {
        Vector3 pies = colliderJugador.bounds.center;
        Vector3Int casillaJugador = suelo.WorldToCell(pies);
        Vector2 dir = movimiento.direccion;
        return casillaJugador + new Vector3Int(Mathf.RoundToInt(dir.x), Mathf.RoundToInt(dir.y), 0);
    }

    // ¿Tendría efecto usar la herramienta actual en esta casilla?
    bool PuedeUsar(Vector3Int casilla)
    {
        Herramienta actual = inventario.HerramientaActual();
        if (actual == null) return false; // hueco vacío en la barra

        switch (actual.tipo)
        {
            case TipoHerramienta.Azada:
                return EsCesped(casilla) && !HayObstaculo(casilla);
            case TipoHerramienta.Regadera:
                return EsTierra(casilla) && !casillasMojadas.ContainsKey(casilla);
            case TipoHerramienta.Pico:
                return BuscarRompible(casilla, TipoHerramienta.Pico) != null;
            case TipoHerramienta.Hacha:
                return BuscarRompible(casilla, TipoHerramienta.Hacha) != null;
            case TipoHerramienta.Semillas:
                return EsTierra(casilla) && BuscarCultivo(casilla) == null && ControladorJuego.semillas > 0;
        }
        return false;
    }

    IEnumerator Usar(Vector3Int casilla)
    {
        usando = true;
        movimiento.bloqueado = true; // el jugador se queda quieto mientras trabaja

        Herramienta herramienta = inventario.HerramientaActual();
        bool sePuede = PuedeUsar(casilla);

        // Animación: la herramienta aparece en la mano y gira
        yield return StartCoroutine(Animar(herramienta));

        // Al terminar el golpe aplicamos el efecto (solo si se podía)
        if (sePuede)
        {
            Aplicar(herramienta, casilla);
        }

        movimiento.bloqueado = false;
        usando = false;
    }

    void Aplicar(Herramienta herramienta, Vector3Int casilla)
    {
        switch (herramienta.tipo)
        {
            case TipoHerramienta.Azada:
                suelo.SetTile(casilla, tileTierra);
                break;

            case TipoHerramienta.Regadera:
                Mojar(casilla);
                Cultivo cultivo = BuscarCultivo(casilla);
                if (cultivo != null) cultivo.Regar(duracionRiego);
                break;

            case TipoHerramienta.Pico:
                BuscarRompible(casilla, TipoHerramienta.Pico).Golpear(herramienta); // NUEVO: la herramienta dice la fuerza y la suerte
                break;

            case TipoHerramienta.Hacha:
                BuscarRompible(casilla, TipoHerramienta.Hacha).Golpear(herramienta);
                break;

            case TipoHerramienta.Semillas:
                Plantar(casilla);
                break;
        }
    }

    // ---------------- Comprobaciones del mapa ----------------

    bool EsCesped(Vector3Int casilla)
    {
        TileBase tile = suelo.GetTile(casilla);
        return tile != null && tile.name.StartsWith("cesped");
    }

    bool EsTierra(Vector3Int casilla)
    {
        return suelo.GetTile(casilla) == tileTierra;
    }

    // ¿Hay algo encima de la casilla? (árboles, rocas, vallas, agua, flores...)
    bool HayObstaculo(Vector3Int casilla)
    {
        Vector2 centro = suelo.GetCellCenterWorld(casilla);
        Collider2D[] choques = Physics2D.OverlapBoxAll(centro, new Vector2(0.8f, 0.8f), 0f);
        foreach (Collider2D c in choques)
        {
            if (c != colliderJugador) return true;
        }
        return false;
    }

    ObjetoRompible BuscarRompible(Vector3Int casilla, TipoHerramienta tipo)
    {
        Vector2 centro = suelo.GetCellCenterWorld(casilla);
        Collider2D[] choques = Physics2D.OverlapBoxAll(centro, new Vector2(0.9f, 0.9f), 0f);
        foreach (Collider2D c in choques)
        {
            ObjetoRompible rompible = c.GetComponentInParent<ObjetoRompible>();
            if (rompible != null && rompible.herramientaNecesaria == tipo) return rompible;
        }
        return null;
    }

    Cultivo BuscarCultivo(Vector3Int casilla)
    {
        foreach (Cultivo c in Cultivo.todos)
        {
            if (suelo.WorldToCell(c.transform.position) == casilla) return c;
        }
        return null;
    }

    // ---------------- Acciones ----------------

    void Plantar(Vector3Int casilla)
    {
        // Copiamos una zanahoria que ya existe en el huerto (así tiene sus sprites y su collider)
        if (Cultivo.todos.Count == 0)
        {
            Debug.LogWarning("No hay ninguna zanahoria en la escena para usarla de plantilla");
            return;
        }
        Cultivo plantilla = Cultivo.todos[0];

        // Mantenemos la misma separación con el centro de la casilla que tiene la plantilla
        Vector3 centroPlantilla = suelo.GetCellCenterWorld(suelo.WorldToCell(plantilla.transform.position));
        Vector3 desfase = plantilla.transform.position - centroPlantilla;
        Vector3 posicion = suelo.GetCellCenterWorld(casilla) + desfase;

        Cultivo nuevo = Instantiate(plantilla, posicion, Quaternion.identity, plantilla.transform.parent);
        nuevo.name = "Zanahoria";
        nuevo.faseActual = 0; // empieza siendo una semilla

        ControladorJuego.semillas--;

        // Si la tierra ya estaba mojada, la semilla empieza regada
        if (casillasMojadas.ContainsKey(casilla))
        {
            nuevo.Regar(casillasMojadas[casilla]);
        }
    }

    void Mojar(Vector3Int casilla)
    {
        casillasMojadas[casilla] = duracionRiego;
        suelo.SetTileFlags(casilla, TileFlags.None); // sin esto el tilemap no deja cambiar el color
        suelo.SetColor(casilla, colorMojado);
    }

    void Secar()
    {
        // Recorremos una copia de las claves porque vamos a borrar elementos del diccionario
        List<Vector3Int> casillas = new List<Vector3Int>(casillasMojadas.Keys);
        foreach (Vector3Int casilla in casillas)
        {
            casillasMojadas[casilla] -= Time.deltaTime;
            if (casillasMojadas[casilla] <= 0f)
            {
                casillasMojadas.Remove(casilla);
                suelo.SetColor(casilla, Color.white); // vuelve a su color normal
            }
        }
    }

    // ---------------- Animación ----------------

    // Es público porque ZonaPesca también lo usa al lanzar la caña
    public IEnumerator Animar(Herramienta herramienta)
    {
        animando = true;
        Vector2 dir = movimiento.direccion;
        bool izquierda = dir.x < 0;

        herramientaEnMano.sprite = herramienta.icono;
        herramientaEnMano.flipX = izquierda;
        herramientaEnMano.enabled = true;
        herramientaEnMano.transform.localScale = Vector3.one; // en reposo se ve más pequeña (ver LateUpdate)

        // Si mira hacia arriba la herramienta va detrás del jugador; si no, delante
        if (dir.y > 0) herramientaEnMano.sortingOrder = srJugador.sortingOrder - 1;
        else herramientaEnMano.sortingOrder = srJugador.sortingOrder + 10; // +10: delante también de las capas del personaje diseñado

        // Ángulos de inicio y fin del giro (en grados)
        float anguloInicio = 45f;
        float anguloFin = -90f;
        if (herramienta.tipo == TipoHerramienta.Regadera)
        {
            anguloInicio = 0f;   // la regadera no se balancea, se inclina
            anguloFin = -35f;
        }
        else if (herramienta.tipo == TipoHerramienta.Semillas)
        {
            anguloInicio = 0f;   // las semillas tampoco giran
            anguloFin = 0f;
        }
        if (izquierda)
        {
            anguloInicio = -anguloInicio;
            anguloFin = -anguloFin;
        }

        float lado = izquierda ? -0.25f : 0.25f;
        Vector3 posicionMano = new Vector3(lado, 0.55f, 0f);

        float tiempo = 0f;
        // NUEVO: cuanto mejor es la herramienta, menos dura el golpe (ver Mejoras)
        float duracion = Mejoras.tiempoGolpe[herramienta.nivel];
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / duracion; // va de 0 a 1

            float angulo = Mathf.Lerp(anguloInicio, anguloFin, t);
            herramientaEnMano.transform.localRotation = Quaternion.Euler(0f, 0f, angulo);

            // Un pequeño salto hacia arriba (sirve para que las semillas "se lancen")
            float salto = Mathf.Sin(t * Mathf.PI) * 0.15f;
            herramientaEnMano.transform.localPosition = posicionMano + new Vector3(0f, salto, 0f);

            yield return null;
        }

        herramientaEnMano.enabled = false;
        animando = false;
    }

    // ---------------- NUEVO: la herramienta en la mano ----------------

    // Cuando no se está usando, la herramienta elegida se ve en la mano del jugador.
    // LateUpdate va después de los Update, así se coloca cuando el jugador ya se ha movido y girado.
    void LateUpdate()
    {
        if (animando) return; // Animar o Atacar la están moviendo

        Herramienta herramienta = inventario.HerramientaActual();
        bool ver = herramienta != null && !Banco.sentado && !Vida.desmayado;
        herramientaEnMano.enabled = ver;
        if (!ver) return;

        herramientaEnMano.sprite = herramienta.icono;
        Vector2 dir = movimiento.direccion;
        bool deLado = Mathf.Abs(dir.x) > Mathf.Abs(dir.y);

        // Dónde está la mano según hacia dónde mira. De espaldas la herramienta va detrás del jugador.
        Vector3 mano;
        if (deLado) mano = new Vector3(dir.x > 0 ? 0.12f : -0.12f, 0.42f, 0f);
        else if (dir.y > 0) mano = new Vector3(-0.3f, 0.45f, 0f);
        else mano = new Vector3(0.3f, 0.42f, 0f);

        bool izquierda = deLado ? dir.x < 0 : dir.y > 0;
        herramientaEnMano.flipX = izquierda;
        herramientaEnMano.sortingOrder = (!deLado && dir.y > 0) ? srJugador.sortingOrder - 1 : srJugador.sortingOrder + 10;

        // Al andar la herramienta se balancea un poco
        bool andando = rbJugador != null && rbJugador.linearVelocity.sqrMagnitude > 0.1f;
        float balanceo = andando ? Mathf.Abs(Mathf.Sin(Time.time * 10f)) * 0.04f : 0f;

        herramientaEnMano.transform.localPosition = mano + new Vector3(0f, balanceo, 0f);
        herramientaEnMano.transform.localRotation = Quaternion.Euler(0f, 0f, izquierda ? 15f : -15f);
        herramientaEnMano.transform.localScale = Vector3.one * 0.75f;
    }

    // ---------------- NUEVO: atacar con la espada ----------------

    // Un tajo: la espada gira deprisa (cada vez hacia un lado), sale una media luna brillante,
    // el jugador da un pasito adelante y los monstruos que haya delante reciben el golpe.
    IEnumerator Atacar(Herramienta espada)
    {
        usando = true;
        animando = true;
        movimiento.bloqueado = true;
        combo++;

        Vector2 dir = movimiento.direccion;
        if (dir == Vector2.zero) dir = Vector2.down;
        bool izquierda = dir.x < 0;

        // Un tajo de arriba abajo y el siguiente de abajo arriba
        float inicio = 120f, fin = -70f;
        if (combo % 2 == 0) { inicio = -70f; fin = 120f; }
        if (izquierda) { inicio = -inicio; fin = -fin; }

        herramientaEnMano.sprite = espada.icono;
        herramientaEnMano.flipX = izquierda;
        herramientaEnMano.enabled = true;
        herramientaEnMano.transform.localScale = Vector3.one * 1.15f;
        herramientaEnMano.sortingOrder = dir.y > 0.5f ? srJugador.sortingOrder - 1 : srJugador.sortingOrder + 10;
        Vector3 mano = new Vector3(izquierda ? -0.22f : 0.22f, 0.55f, 0f);

        movimiento.empuje = dir * 3.5f; // el pasito hacia delante

        float duracion = Mejoras.tiempoGolpe[espada.nivel] * 0.8f;
        float tiempo = 0f;
        bool golpeado = false;
        float siguienteEstela = 0f;
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracion);
            float suave = 1f - (1f - t) * (1f - t); // empieza rápido y frena al final

            herramientaEnMano.transform.localPosition = mano;
            herramientaEnMano.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(inicio, fin, suave));

            // Estela: copias de la espada que se desvanecen
            if (tiempo >= siguienteEstela)
            {
                CrearEstela();
                siguienteEstela = tiempo + 0.025f;
            }

            // A mitad del giro sale el tajo y se golpea
            if (!golpeado && t >= 0.35f)
            {
                golpeado = true;
                StartCoroutine(Tajo(dir, combo % 2 == 0, espada.nivel));
                Golpear(espada, dir);
            }
            yield return null;
        }

        yield return new WaitForSeconds(0.05f); // una pausa corta entre tajo y tajo
        herramientaEnMano.transform.localScale = Vector3.one;
        animando = false;
        movimiento.bloqueado = false;
        usando = false;
    }

    // Golpea a todos los monstruos que haya en un círculo delante del jugador
    void Golpear(Herramienta espada, Vector2 dir)
    {
        Vector2 centro = (Vector2)colliderJugador.bounds.center + dir * 0.8f;
        HashSet<Monstruo> golpeados = new HashSet<Monstruo>(); // un monstruo tiene varios colliders: solo un golpe
        foreach (Collider2D col in Physics2D.OverlapCircleAll(centro, 0.9f))
        {
            Monstruo monstruo = col.GetComponentInParent<Monstruo>();
            if (monstruo == null || !golpeados.Add(monstruo)) continue;

            // Daño según el nivel de la espada (2, 2, 4, 4, 6) y la suerte da golpes críticos (el doble)
            int dano = 2 * Mejoras.fuerza[espada.nivel];
            bool critico = Random.Range(0, 100) < Mejoras.suerte[espada.nivel];
            if (critico) dano *= 2;
            monstruo.RecibirGolpe(dano, dir, critico);
        }
    }

    // La media luna del tajo: aparece delante, crece y se desvanece
    IEnumerator Tajo(Vector2 dir, bool alReves, int nivel)
    {
        GameObject obj = new GameObject("Tajo");
        obj.transform.position = (Vector2)colliderJugador.bounds.center + dir * 0.7f;
        obj.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = spriteTajo;
        sr.flipY = alReves;
        sr.sortingOrder = 200;
        // Con la espada lunar el tajo es morado; con la de oro, dorado
        Color color = nivel == 4 ? new Color(0.85f, 0.7f, 1f) : nivel == 3 ? new Color(1f, 0.9f, 0.55f) : Color.white;

        float tiempo = 0f;
        while (tiempo < 0.18f)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / 0.18f;
            obj.transform.localScale = Vector3.one * Mathf.Lerp(0.6f, 1.25f, t);
            sr.color = new Color(color.r, color.g, color.b, 1f - t);
            yield return null;
        }
        Destroy(obj);
    }

    // Una copia de la espada en la misma posición, que se desvanece enseguida
    void CrearEstela()
    {
        GameObject obj = new GameObject("Estela");
        obj.transform.SetPositionAndRotation(herramientaEnMano.transform.position, herramientaEnMano.transform.rotation);
        obj.transform.localScale = herramientaEnMano.transform.lossyScale;
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = herramientaEnMano.sprite;
        sr.flipX = herramientaEnMano.flipX;
        sr.sortingOrder = herramientaEnMano.sortingOrder - 1;
        sr.color = new Color(0.75f, 0.9f, 1f, 0.45f);
        obj.AddComponent<Desvanecer>().duracion = 0.12f;
    }
}
