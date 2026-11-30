using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;

// Guardar y cargar la partida.
// Todo se guarda en un archivo de texto JSON (partida.json) en la carpeta de datos del juego
// (Application.persistentDataPath; en Windows: C:\Users\<usuario>\AppData\LocalLow\<empresa>\Moonveil).
// JsonUtility pasa una clase a texto (ToJson) y de texto a clase (FromJson).
public static class Partida
{
    public static string Ruta => Path.Combine(Application.persistentDataPath, "partida.json");

    // true = al entrar en la granja hay que poner lo de la partida guardada (lo activa el botón CARGAR PARTIDA)
    public static bool cargarAlEntrar = false;

    // Lo que se lee del archivo al pulsar CARGAR PARTIDA. Se usa cuando la granja ya está montada.
    private static DatosPartida pendiente;

    public static bool Existe()
    {
        return File.Exists(Ruta);
    }

    public static DatosPartida Leer()
    {
        if (!Existe()) return null;
        try
        {
            return JsonUtility.FromJson<DatosPartida>(File.ReadAllText(Ruta));
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("No se ha podido leer la partida: " + e.Message);
            return null;
        }
    }

    // ---------------- GUARDAR (desde el menú de pausa) ----------------

    public static bool Guardar()
    {
        GameObject jugador = GameObject.FindWithTag("Player");
        if (jugador == null) return false;

        DatosPartida datos = new DatosPartida();
        datos.fecha = System.DateTime.Now.ToString("dd/MM/yyyy HH:mm");

        // 1. El mapa y el personaje
        datos.mapa = Mapas.elegido;
        datos.personaje = PlayerPrefs.GetInt("moonveil_personaje_predeterminado", 0);
        datos.nombre = PlayerPrefs.GetString("moonveil_personaje_nombre", "Jugador");
        datos.diseno = new int[] { DisenoPersonaje.peinado, DisenoPersonaje.colorPelo, DisenoPersonaje.ojos, DisenoPersonaje.piel,
                                   DisenoPersonaje.arriba, DisenoPersonaje.colorArriba, DisenoPersonaje.abajo, DisenoPersonaje.colorAbajo };

        // 2. Contadores
        datos.monedas = ControladorJuego.monedas;
        datos.zanahorias = ControladorJuego.zanahorias;
        datos.semillas = ControladorJuego.semillas;

        // 3. Dónde está el jugador y qué hora es
        datos.posicion = jugador.transform.position;
        CicloDiaNoche ciclo = Object.FindAnyObjectByType<CicloDiaNoche>();
        if (ciclo != null)
        {
            datos.hora = ciclo.Hora;
            datos.dia = ciclo.Dia;
        }

        // 4. La barra de herramientas (un hueco vacío se guarda con nombre "")
        InventarioHerramientas barra = jugador.GetComponent<InventarioHerramientas>();
        foreach (Herramienta herramienta in barra.herramientas)
        {
            datos.barra.Add(herramienta == null ? new HerramientaGuardada() : new HerramientaGuardada(herramienta));
        }
        datos.seleccionada = barra.seleccionada;

        // 5. La mochila
        foreach (Ranura ranura in Inventario.instancia.ranuras)
        {
            RanuraGuardada r = new RanuraGuardada();
            r.nombre = ranura.nombre;
            r.cantidad = ranura.cantidad;
            r.mueble = ranura.mueble;
            if (ranura.herramienta != null) r.herramienta = new HerramientaGuardada(ranura.herramienta);
            datos.mochila.Add(r);
        }

        // 6. El huerto: casillas aradas y zanahorias plantadas
        UsarHerramienta usar = jugador.GetComponent<UsarHerramienta>();
        foreach (Vector3Int casilla in usar.suelo.cellBounds.allPositionsWithin)
        {
            if (usar.suelo.GetTile(casilla) == usar.tileTierra) datos.tierraArada.Add(casilla);
        }
        foreach (Cultivo cultivo in Cultivo.todos)
        {
            datos.cultivos.Add(new CultivoGuardado { posicion = cultivo.transform.position, fase = cultivo.faseActual });
        }

        // 7. Árboles talados y rocas rotas del mapa
        foreach (KeyValuePair<string, int> cambio in ObjetoRompible.cambios)
        {
            datos.rompibles.Add(cambio.Key);
            datos.estadosRompibles.Add(cambio.Value);
        }

        // 8. Los muebles que ha puesto el jugador, con su posición
        foreach (MuebleColocado mueble in MuebleColocado.todos)
        {
            datos.mueblesColocados.Add(new MuebleGuardado { dibujo = mueble.dibujo, posicion = mueble.transform.position });
        }

        // 9. La vida
        if (Vida.instancia != null) datos.vida = Vida.instancia.actual;

        try
        {
            File.WriteAllText(Ruta, JsonUtility.ToJson(datos, true)); // true = con saltos de línea, para poder leerlo
            Debug.Log("Partida guardada en " + Ruta);
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("No se ha podido guardar la partida: " + e.Message);
            return false;
        }
    }

    // ---------------- CARGAR ----------------

    // PASO 1 (en el menú): lee el archivo y prepara el mapa y el personaje, que se usan al montar la granja
    public static bool PrepararCarga()
    {
        DatosPartida datos = Leer();
        if (datos == null) return false;

        Mapas.elegido = datos.mapa;
        PlayerPrefs.SetInt("moonveil_personaje_predeterminado", datos.personaje);
        PlayerPrefs.SetString("moonveil_personaje_nombre", datos.nombre);
        if (datos.diseno != null && datos.diseno.Length == 8)
        {
            DisenoPersonaje.peinado = datos.diseno[0];
            DisenoPersonaje.colorPelo = datos.diseno[1];
            DisenoPersonaje.ojos = datos.diseno[2];
            DisenoPersonaje.piel = datos.diseno[3];
            DisenoPersonaje.arriba = datos.diseno[4];
            DisenoPersonaje.colorArriba = datos.diseno[5];
            DisenoPersonaje.abajo = datos.diseno[6];
            DisenoPersonaje.colorAbajo = datos.diseno[7];
            DisenoPersonaje.Guardar(); // la granja carga el diseño desde PlayerPrefs
        }
        PlayerPrefs.Save();

        pendiente = datos;
        cargarAlEntrar = true;
        return true;
    }

    // PASO 2 (en la granja, cuando ya está todo montado): pone el resto de cosas. Lo llama CargarPartida.
    public static void Aplicar()
    {
        cargarAlEntrar = false;
        DatosPartida datos = pendiente;
        pendiente = null;
        if (datos == null) return;

        GameObject jugador = GameObject.FindWithTag("Player");

        // 1. Contadores
        ControladorJuego.monedas = datos.monedas;
        ControladorJuego.zanahorias = datos.zanahorias;
        ControladorJuego.semillas = datos.semillas;

        // 2. La barra de herramientas
        InventarioHerramientas barra = jugador.GetComponent<InventarioHerramientas>();
        for (int i = 0; i < barra.herramientas.Count && i < datos.barra.Count; i++)
        {
            barra.herramientas[i] = datos.barra[i].Crear();
        }
        barra.Seleccionar(datos.seleccionada);

        // 3. La mochila
        Ranura[] ranuras = Inventario.instancia.ranuras;
        for (int i = 0; i < ranuras.Length && i < datos.mochila.Count; i++)
        {
            RanuraGuardada r = datos.mochila[i];
            Herramienta herramienta = r.herramienta != null ? r.herramienta.Crear() : null;
            if (herramienta != null) ranuras[i] = Ranura.ConHerramienta(herramienta);
            else ranuras[i] = new Ranura { nombre = r.nombre, cantidad = r.cantidad, mueble = r.mueble ?? "" };
        }

        // 4. El huerto
        UsarHerramienta usar = jugador.GetComponent<UsarHerramienta>();
        foreach (Vector3Int casilla in datos.tierraArada)
        {
            usar.suelo.SetTile(casilla, usar.tileTierra);
        }
        CargarCultivos(datos.cultivos);

        // 5. Árboles y rocas
        ObjetoRompible.cambios.Clear();
        Dictionary<string, int> estados = new Dictionary<string, int>();
        for (int i = 0; i < datos.rompibles.Count; i++) estados[datos.rompibles[i]] = datos.estadosRompibles[i];
        foreach (ObjetoRompible rompible in Object.FindObjectsByType<ObjetoRompible>(FindObjectsSortMode.None))
        {
            if (estados.ContainsKey(rompible.Clave)) rompible.Restaurar(estados[rompible.Clave]);
        }

        // 6. Los muebles puestos por el jugador, cada uno en su sitio
        foreach (MuebleGuardado mueble in datos.mueblesColocados)
        {
            MuebleColocado.Crear(mueble.dibujo, mueble.posicion);
        }
        // (partidas guardadas antes de poder colocar muebles: se ponen en los huecos de casa como antes)
        foreach (string dibujo in datos.muebles)
        {
            Mueble mueble = Catalogo.Buscar(dibujo);
            if (mueble != null && CasaJugador.HayHueco(mueble)) CasaJugador.Colocar(mueble);
        }

        // La vida
        if (Vida.instancia != null)
        {
            Vida.instancia.actual = Mathf.Clamp(datos.vida, 1, Vida.instancia.maxima);
        }

        // 7. La hora
        CicloDiaNoche ciclo = Object.FindAnyObjectByType<CicloDiaNoche>();
        if (ciclo != null) ciclo.PonerHora(datos.hora, datos.dia);

        // 8. El jugador: si se guardó dentro de un edificio (las salas están lejos del mapa, x > 150)
        //    se entra por la puerta de ese edificio; si no, aparece donde estaba.
        if (datos.posicion.x > 150f) Puerta.EntrarCerca(datos.posicion);
        else
        {
            jugador.transform.position = datos.posicion;
            Camera.main.transform.position = new Vector3(datos.posicion.x, datos.posicion.y, -10f);
        }
    }

    static void CargarCultivos(List<CultivoGuardado> guardados)
    {
        if (Cultivo.todos.Count == 0) return;
        Cultivo plantilla = Cultivo.todos[0];
        List<Cultivo> existentes = new List<Cultivo>(Cultivo.todos);

        foreach (CultivoGuardado guardado in guardados)
        {
            // Si ya hay una zanahoria en ese sitio (las que vienen en el mapa) se le cambia la fase;
            // si no, es una que plantó el jugador: se crea copiando otra
            Cultivo cultivo = existentes.Find(c => Vector3.Distance(c.transform.position, guardado.posicion) < 0.1f);
            if (cultivo == null)
            {
                cultivo = Object.Instantiate(plantilla, guardado.posicion, Quaternion.identity, plantilla.transform.parent);
                cultivo.name = "Zanahoria";
            }
            cultivo.PonerFase(guardado.fase);
        }
    }
}

// ---------------- Las clases que se guardan en el JSON ----------------
// [System.Serializable] hace que JsonUtility pueda pasarlas a texto.

[System.Serializable]
public class DatosPartida
{
    public string fecha;
    public int mapa;
    public int personaje;
    public string nombre;
    public int[] diseno;

    public int monedas, zanahorias, semillas;
    public Vector3 posicion;
    public float hora = 8f;
    public int dia = 1;

    public List<HerramientaGuardada> barra = new List<HerramientaGuardada>();
    public int seleccionada;
    public List<RanuraGuardada> mochila = new List<RanuraGuardada>();

    public List<Vector3Int> tierraArada = new List<Vector3Int>();
    public List<CultivoGuardado> cultivos = new List<CultivoGuardado>();
    public List<string> rompibles = new List<string>();      // JsonUtility no guarda diccionarios:
    public List<int> estadosRompibles = new List<int>();     // se guardan dos listas paralelas
    public List<string> muebles = new List<string>();                         // partidas antiguas
    public List<MuebleGuardado> mueblesColocados = new List<MuebleGuardado>(); // NUEVO
    public int vida = 5;                                                       // NUEVO
}

[System.Serializable]
public class MuebleGuardado
{
    public string dibujo;
    public Vector3 posicion;
}

[System.Serializable]
public class HerramientaGuardada
{
    public string nombre = "";   // "" = hueco vacío
    public TipoHerramienta tipo;
    public int nivel;

    public HerramientaGuardada() { }

    public HerramientaGuardada(Herramienta herramienta)
    {
        nombre = herramienta.nombre;
        tipo = herramienta.tipo;
        nivel = herramienta.nivel;
    }

    // Vuelve a crear la herramienta con el icono de su nivel
    public Herramienta Crear()
    {
        if (nombre == "") return null;
        string icono = nombre.ToLower();
        if (tipo == TipoHerramienta.Semillas) icono = "semillas";
        else if (tipo == TipoHerramienta.Espada) icono = "espada";
        else if (tipo == TipoHerramienta.Cana) icono = "cana";
        if (nivel > 0) icono += "_" + nivel;
        Herramienta herramienta = new Herramienta(nombre, tipo, Resources.Load<Sprite>("Herramientas/" + icono));
        herramienta.nivel = nivel;
        return herramienta;
    }
}

[System.Serializable]
public class RanuraGuardada
{
    public string nombre = "";
    public int cantidad;
    public string mueble = "";   // NUEVO: "" si no es un mueble
    public HerramientaGuardada herramienta;
}

[System.Serializable]
public class CultivoGuardado
{
    public Vector3 posicion;
    public int fase;
}
