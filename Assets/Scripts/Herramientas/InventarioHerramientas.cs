using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Guarda las herramientas del jugador y cuál tiene seleccionada.
<<<<<<< Updated upstream
// Se cambia con las teclas 1-6 o con la rueda del ratón.
=======
// Se cambia con las teclas 1-5 o con la rueda del ratón.
// NUEVO: un hueco de la lista puede ser null (la herramienta está en la mochila).
>>>>>>> Stashed changes
public class InventarioHerramientas : MonoBehaviour
{
    public List<Herramienta> herramientas = new List<Herramienta>();
    public int seleccionada = 0;

    void Update()
    {
        if (Time.timeScale == 0f) return; // el juego está en pausa: no se hace nada

        if (ZonaPesca.pescando) return; // mientras se pesca no se puede cambiar de herramienta

        // 1. Teclas numéricas: cada número elige una casilla de la barra
        Keyboard teclado = Keyboard.current;
        if (teclado != null)
        {
            if (teclado.digit1Key.wasPressedThisFrame) Seleccionar(0);
            if (teclado.digit2Key.wasPressedThisFrame) Seleccionar(1);
            if (teclado.digit3Key.wasPressedThisFrame) Seleccionar(2);
            if (teclado.digit4Key.wasPressedThisFrame) Seleccionar(3);
            if (teclado.digit5Key.wasPressedThisFrame) Seleccionar(4);
            if (teclado.digit6Key.wasPressedThisFrame) Seleccionar(5);
        }

        // 2. Rueda del ratón: hacia abajo pasa a la siguiente, hacia arriba a la anterior
        Mouse raton = Mouse.current;
        if (raton != null)
        {
            float rueda = raton.scroll.ReadValue().y;
            if (rueda < 0) Seleccionar(seleccionada + 1);
            else if (rueda > 0) Seleccionar(seleccionada - 1);
        }
    }

    public void Seleccionar(int indice)
    {
        if (herramientas.Count == 0) return;

        // Si nos pasamos por un lado aparecemos por el otro (la barra es "circular")
        if (indice < 0) indice = herramientas.Count - 1;
        if (indice >= herramientas.Count) indice = 0;

        seleccionada = indice;
    }

    // Puede devolver null: el hueco elegido de la barra está vacío (su herramienta se movió a la mochila)
    public Herramienta HerramientaActual()
    {
        return herramientas[seleccionada];
    }

    // NUEVO (herrería): todas las herramientas del jugador, estén en la barra o en la mochila
    public List<Herramienta> Todas()
    {
        List<Herramienta> lista = new List<Herramienta>();
        foreach (Herramienta herramienta in herramientas)
        {
            if (herramienta != null) lista.Add(herramienta);
        }
        foreach (Ranura ranura in Inventario.instancia.ranuras)
        {
            if (ranura.herramienta != null) lista.Add(ranura.herramienta);
        }
        return lista;
    }
}
