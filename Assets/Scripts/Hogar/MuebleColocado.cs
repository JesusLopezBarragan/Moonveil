using System.Collections.Generic;
using UnityEngine;

// Un mueble que ha puesto el jugador (no los de la exposición de la mueblería).
// Se puede volver a guardar en la mochila con el clic derecho (ver ColocarMueble).
public class MuebleColocado : MonoBehaviour
{
    // Todos los muebles puestos por el jugador (la partida los guarda desde aquí)
    public static List<MuebleColocado> todos = new List<MuebleColocado>();

    public string dibujo;
    public SpriteRenderer sr;

    void OnEnable() { todos.Add(this); }
    void OnDisable() { todos.Remove(this); }

    // Crea el mueble con su dibujo y su collider (CasaJugador.CrearMueble) y lo marca como puesto por el jugador
    public static MuebleColocado Crear(string dibujo, Vector3 posicion)
    {
        GameObject obj = CasaJugador.CrearMueble(dibujo, posicion);
        MuebleColocado mueble = obj.AddComponent<MuebleColocado>();
        mueble.dibujo = dibujo;
        mueble.sr = obj.GetComponent<SpriteRenderer>();
        return mueble;
    }
}
