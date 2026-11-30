using UnityEngine;
using UnityEngine.UI;

// Los corazones de vida, arriba a la izquierda debajo del marcador de zanahorias y monedas.
// Debajo hay una barrita que se va llenando mientras se recupera el siguiente corazón.
// Cuando cambia la vida, los corazones dan un saltito.
public class InterfazVida : MonoBehaviour
{
    private RectTransform contenido;
    private Image[] corazones;
    private Image barra;
    private GameObject fondoBarra;
    private Sprite lleno, vacio;
    private float salto = 0f;

    void Start()
    {
        lleno = Resources.Load<Sprite>("Combate/corazon_lleno");
        vacio = Resources.Load<Sprite>("Combate/corazon_vacio");

        Transform canvas = AyudaUI.CrearCanvas("CanvasVida", transform, 10);
        contenido = new GameObject("Corazones", typeof(RectTransform)).GetComponent<RectTransform>();
        contenido.SetParent(canvas, false);
        AyudaUI.Colocar(contenido, new Vector2(0f, 1f), Vector2.zero, new Vector2(230f, 50f));

        int maxima = Vida.instancia.maxima;
        corazones = new Image[maxima];
        for (int i = 0; i < maxima; i++)
        {
            corazones[i] = AyudaUI.CrearImagen("Corazon" + i, contenido, lleno, 0);
            AyudaUI.Colocar(corazones[i].rectTransform, new Vector2(0f, 1f), new Vector2(4f + i * 38f, -2f), new Vector2(34f, 30f));
        }

        // Barrita de recuperación (fondo oscuro y relleno verde que crece de izquierda a derecha)
        Image fondo = AyudaUI.CrearImagen("FondoBarra", contenido, null, 0);
        fondo.color = new Color(0.23f, 0.14f, 0.09f, 0.8f);
        AyudaUI.Colocar(fondo.rectTransform, new Vector2(0f, 1f), new Vector2(6f, -38f), new Vector2(maxima * 38f - 8f, 6f));
        fondoBarra = fondo.gameObject;

        barra = AyudaUI.CrearImagen("Barra", fondo.transform, null, 0);
        barra.color = new Color(0.5f, 0.9f, 0.45f);
        barra.rectTransform.anchorMin = Vector2.zero;
        barra.rectTransform.anchorMax = new Vector2(0f, 1f);
        barra.rectTransform.pivot = new Vector2(0f, 0.5f);
        barra.rectTransform.offsetMin = Vector2.zero;
        barra.rectTransform.offsetMax = Vector2.zero;

        Vida.instancia.alCambiar += () => salto = 1f;
    }

    void Update()
    {
        Vida vida = Vida.instancia;

        // Debajo del panel de contadores (mide 152 de alto y empieza en y = -16), con el mismo tamaño de interfaz
        float escala = EscalaInterfaz.Valor;
        contenido.localScale = Vector3.one * escala;
        contenido.anchoredPosition = new Vector2(18f, -16f - (152f + 10f) * escala);

        // Saltito al cambiar la vida
        salto = Mathf.MoveTowards(salto, 0f, Time.deltaTime * 4f);
        for (int i = 0; i < corazones.Length; i++)
        {
            corazones[i].sprite = i < vida.actual ? lleno : vacio;
            corazones[i].rectTransform.localScale = Vector3.one * (1f + Mathf.Sin(salto * Mathf.PI) * 0.25f);
        }

        // La barrita solo se ve mientras se recupera vida
        bool recuperando = vida.actual < vida.maxima && !vida.EnCombate();
        fondoBarra.SetActive(recuperando);
        if (recuperando) barra.rectTransform.anchorMax = new Vector2(vida.ProgresoRegeneracion(), 1f);
    }
}
