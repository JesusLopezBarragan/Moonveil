using UnityEngine;

// Los niveles de las herramientas que se mejoran en la herrería.
// Cada array tiene una posición por nivel: [0] normal, [1] cobre, [2] hierro, [3] oro, [4] lunar.
// Cuanto mejor es la herramienta: más rápido da el golpe, más fuerte golpea y más suerte tiene
// (suerte = probabilidad de que lo que rompes dé el doble de objetos).
public static class Mejoras
{
    public const int NIVEL_MAXIMO = 4;

    public static readonly string[] materiales = { "", "de cobre", "de hierro", "de oro", "lunar" };
    public static readonly float[] tiempoGolpe = { 0.30f, 0.25f, 0.20f, 0.16f, 0.12f }; // segundos que dura el golpe
    public static readonly int[] fuerza = { 1, 1, 2, 2, 3 };                            // golpes que quita a rocas y árboles
    public static readonly int[] suerte = { 0, 5, 10, 20, 35 };                         // % de sacar el doble

    // Lo que cuesta subir A ese nivel (la posición 1 es lo que cuesta pasar de normal a cobre)
    public static readonly string[] mineral1 = { "", "Cobre", "Hierro", "Oro", "Oro" };
    public static readonly int[] cantidad1 = { 0, 5, 5, 5, 10 };
    public static readonly string[] mineral2 = { "", "Piedra", "Cobre", "Hierro", "Hierro" };
    public static readonly int[] cantidad2 = { 0, 10, 5, 5, 10 };
    public static readonly int[] monedas = { 0, 50, 150, 300, 600 };

    // Las semillas y la caña de pescar no se mejoran (hay dibujos mejorados de azada, regadera, pico, hacha y espada).
    // En la espada, la fuerza es el daño (x2) y la suerte es la probabilidad de un golpe crítico.
    public static bool SePuedeMejorar(Herramienta herramienta)
    {
        return herramienta.tipo != TipoHerramienta.Semillas && herramienta.tipo != TipoHerramienta.Cana;
    }

    // "Pico", "Pico de cobre", "Pico lunar"...
    public static string Nombre(Herramienta herramienta)
    {
        if (herramienta.nivel == 0) return herramienta.nombre;
        return herramienta.nombre + " " + materiales[herramienta.nivel];
    }

    // Sube un nivel y cambia el icono (Resources/Herramientas/pico_1.png, pico_2.png...)
    public static void Mejorar(Herramienta herramienta)
    {
        herramienta.nivel++;
        herramienta.icono = Resources.Load<Sprite>("Herramientas/" + herramienta.nombre.ToLower() + "_" + herramienta.nivel);
    }

    // Texto con lo que cuesta el siguiente nivel: "5 Cobre + 10 Piedra + 50 monedas"
    public static string Coste(Herramienta herramienta)
    {
        if (herramienta.nivel >= NIVEL_MAXIMO) return "¡Al máximo!";
        int n = herramienta.nivel + 1;
        return cantidad1[n] + " " + mineral1[n] + " + " + cantidad2[n] + " " + mineral2[n] + " + " + monedas[n] + " monedas";
    }
}
