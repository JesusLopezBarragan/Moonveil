using UnityEngine;

// El diseño del personaje que se hace en el menú: peinado, colores, ropa...
// Cada opción se guarda como la posición en su array, y todo se guarda en PlayerPrefs.
// Las capas (dibujos en blanco y gris) están en Resources/Personajes/personalizado/ y se tiñen con estos colores.
public static class DisenoPersonaje
{
    // ---------- Opciones ----------
    public static readonly string[] peinados = { "corto", "rapado", "calvo", "flequillo", "media", "largo", "coleta", "mono", "punta", "rizado" };
    public static readonly string[] nombresPeinados = { "Corto", "Rapado", "Calvo", "Flequillo", "Media melena", "Largo", "Coleta", "Moño", "De punta", "Rizado" };

    public static readonly string[] arribas = { "lisa", "rayas", "cuadros", "estrella" };
    public static readonly string[] nombresArribas = { "Camiseta lisa", "Camiseta de rayas", "Camisa de cuadros", "Camiseta con estrella" };

    public static readonly string[] abajos = { "largo", "corto", "peto" };
    public static readonly string[] nombresAbajos = { "Pantalón largo", "Pantalón corto", "Peto" };

    public static readonly Color32[] coloresPelo =
    {
        new Color32(118, 72, 40, 255), new Color32(44, 36, 40, 255), new Color32(232, 190, 90, 255), new Color32(196, 90, 46, 255),
        new Color32(232, 232, 238, 255), new Color32(240, 130, 180, 255), new Color32(90, 120, 220, 255), new Color32(90, 170, 100, 255)
    };
    public static readonly Color32[] coloresOjos =
    {
        new Color32(90, 56, 30, 255), new Color32(60, 110, 220, 255), new Color32(60, 150, 80, 255),
        new Color32(120, 120, 135, 255), new Color32(150, 80, 200, 255), new Color32(220, 150, 40, 255)
    };
    public static readonly Color32[] coloresPiel =
    {
        new Color32(255, 228, 205, 255), new Color32(246, 204, 164, 255), new Color32(222, 172, 124, 255),
        new Color32(178, 122, 82, 255), new Color32(122, 80, 54, 255)
    };
    public static readonly Color32[] coloresRopa =
    {
        new Color32(76, 146, 94, 255), new Color32(200, 70, 64, 255), new Color32(70, 110, 200, 255), new Color32(230, 190, 60, 255),
        new Color32(140, 90, 190, 255), new Color32(238, 238, 238, 255), new Color32(64, 64, 74, 255), new Color32(230, 130, 50, 255)
    };
    public static readonly Color32[] coloresPantalon =
    {
        new Color32(72, 92, 164, 255), new Color32(120, 84, 52, 255), new Color32(52, 52, 62, 255),
        new Color32(130, 130, 140, 255), new Color32(100, 110, 60, 255), new Color32(160, 60, 60, 255)
    };

    // ---------- Lo elegido (posición en cada array) ----------
    public static int peinado = 0, colorPelo = 0, ojos = 1, piel = 1;
    public static int arriba = 0, colorArriba = 0, abajo = 0, colorAbajo = 0;

    private const string CLAVE = "moonveil_diseno_";

    public static void Guardar()
    {
        PlayerPrefs.SetInt(CLAVE + "peinado", peinado);
        PlayerPrefs.SetInt(CLAVE + "colorPelo", colorPelo);
        PlayerPrefs.SetInt(CLAVE + "ojos", ojos);
        PlayerPrefs.SetInt(CLAVE + "piel", piel);
        PlayerPrefs.SetInt(CLAVE + "arriba", arriba);
        PlayerPrefs.SetInt(CLAVE + "colorArriba", colorArriba);
        PlayerPrefs.SetInt(CLAVE + "abajo", abajo);
        PlayerPrefs.SetInt(CLAVE + "colorAbajo", colorAbajo);
        PlayerPrefs.Save();
    }

    public static void Cargar()
    {
        peinado = PlayerPrefs.GetInt(CLAVE + "peinado", 0);
        colorPelo = PlayerPrefs.GetInt(CLAVE + "colorPelo", 0);
        ojos = PlayerPrefs.GetInt(CLAVE + "ojos", 1);
        piel = PlayerPrefs.GetInt(CLAVE + "piel", 1);
        arriba = PlayerPrefs.GetInt(CLAVE + "arriba", 0);
        colorArriba = PlayerPrefs.GetInt(CLAVE + "colorArriba", 0);
        abajo = PlayerPrefs.GetInt(CLAVE + "abajo", 0);
        colorAbajo = PlayerPrefs.GetInt(CLAVE + "colorAbajo", 0);
    }

    public static void Aleatorio()
    {
        peinado = Random.Range(0, peinados.Length);
        colorPelo = Random.Range(0, coloresPelo.Length);
        ojos = Random.Range(0, coloresOjos.Length);
        piel = Random.Range(0, coloresPiel.Length);
        arriba = Random.Range(0, arribas.Length);
        colorArriba = Random.Range(0, coloresRopa.Length);
        abajo = Random.Range(0, abajos.Length);
        colorAbajo = Random.Range(0, coloresPantalon.Length);
    }

    // Las capas en el orden en que se dibujan (de abajo a arriba) con su color.
    // Con peto, el pantalón va encima de la camiseta (los tirantes están por encima).
    public static string[] CarpetasCapas()
    {
        string pantalon = "abajo_" + abajos[abajo], camiseta = "arriba_" + arribas[arriba];
        if (abajos[abajo] == "peto") return new string[] { "piel", "ojos", camiseta, pantalon, "pelo_" + peinados[peinado] };
        return new string[] { "piel", "ojos", pantalon, camiseta, "pelo_" + peinados[peinado] };
    }

    public static Color[] ColoresCapas()
    {
        Color pantalon = coloresPantalon[colorAbajo], camiseta = coloresRopa[colorArriba];
        if (abajos[abajo] == "peto") return new Color[] { coloresPiel[piel], coloresOjos[ojos], camiseta, pantalon, coloresPelo[colorPelo] };
        return new Color[] { coloresPiel[piel], coloresOjos[ojos], pantalon, camiseta, coloresPelo[colorPelo] };
    }
}
