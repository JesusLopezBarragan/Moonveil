using UnityEngine;

// Tamaño de la interfaz del juego (barra de herramientas y marcador de zanahorias y monedas).
// Se cambia en Configuración con el deslizador "TAMAÑO INTERFAZ" y se guarda en PlayerPrefs.
// 1 = tamaño normal, 0.6 = más pequeña, 1.3 = más grande.
public static class EscalaInterfaz
{
    private const string CLAVE = "configuracion_escala_interfaz";
    private static float valor = -1f; // -1 = todavía no se ha leído de PlayerPrefs

    public static float Valor
    {
        get
        {
            if (valor < 0f) valor = PlayerPrefs.GetFloat(CLAVE, 1f);
            return valor;
        }
    }

    public static void Guardar(float nuevoValor)
    {
        valor = nuevoValor;
        PlayerPrefs.SetFloat(CLAVE, nuevoValor);
        PlayerPrefs.Save();
    }
}
