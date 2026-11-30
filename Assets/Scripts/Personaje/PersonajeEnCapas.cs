using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// El personaje diseñado en el menú, dentro del juego.
// El SpriteRenderer del jugador enseña la capa "base" (contorno, zapatos...) y PlayerAnimacion la anima como siempre.
// Encima hay un hijo por capa (piel, ojos, ropa, pelo) teñido con su color.
// En cada frame, cada capa copia el dibujo que toca: si el jugador enseña "lado_1", la capa de pelo enseña su "lado_1".
public class PersonajeEnCapas : MonoBehaviour
{
    private const string RUTA = "Personajes/personalizado/";

    private SpriteRenderer cuerpo;
    private List<SpriteRenderer> capas = new List<SpriteRenderer>();
    private List<Dictionary<string, Sprite>> dibujos = new List<Dictionary<string, Sprite>>();

    public void Montar()
    {
        cuerpo = GetComponent<SpriteRenderer>();

        // Un SortingGroup hace que todas las capas se ordenen juntas con el resto del mapa (como si fueran un solo dibujo)
        if (GetComponent<SortingGroup>() == null) gameObject.AddComponent<SortingGroup>();

        // La capa base se anima con PlayerAnimacion
        PlayerAnimacion animacion = GetComponent<PlayerAnimacion>();
        if (animacion != null) animacion.CambiarSprites(Cuadros("abajo"), Cuadros("arriba"), Cuadros("lado"));

        string[] carpetas = DisenoPersonaje.CarpetasCapas();
        Color[] colores = DisenoPersonaje.ColoresCapas();
        for (int i = 0; i < carpetas.Length; i++)
        {
            AnadirCapa(carpetas[i], colores[i], i + 1);
        }
    }

    Sprite[] Cuadros(string direccion)
    {
        return new Sprite[]
        {
            Resources.Load<Sprite>(RUTA + direccion + "_0"),
            Resources.Load<Sprite>(RUTA + direccion + "_1"),
            Resources.Load<Sprite>(RUTA + direccion + "_2")
        };
    }

    void AnadirCapa(string carpeta, Color color, int orden)
    {
        GameObject obj = new GameObject("Capa_" + carpeta);
        obj.transform.SetParent(transform, false);
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.color = color;                               // el dibujo es blanco y gris: el color lo tiñe
        sr.sortingOrder = cuerpo.sortingOrder + orden;  // cada capa encima de la anterior
        capas.Add(sr);

        // Todos los dibujos de la capa, guardados por su nombre ("abajo_0", "lado_2", "sentado_1"...)
        Dictionary<string, Sprite> porNombre = new Dictionary<string, Sprite>();
        foreach (Sprite s in Resources.LoadAll<Sprite>(RUTA + carpeta))
        {
            porNombre[s.name] = s;
        }
        dibujos.Add(porNombre);
    }

    // LateUpdate va después de los Update: así ya sabemos qué dibujo ha puesto PlayerAnimacion (o el banco)
    void LateUpdate()
    {
        if (cuerpo.sprite == null) return;
        string nombre = cuerpo.sprite.name;

        for (int i = 0; i < capas.Count; i++)
        {
            Sprite dibujo;
            if (dibujos[i].TryGetValue(nombre, out dibujo)) capas[i].sprite = dibujo;
            capas[i].flipX = cuerpo.flipX;
            capas[i].enabled = cuerpo.enabled;
        }
    }
}
