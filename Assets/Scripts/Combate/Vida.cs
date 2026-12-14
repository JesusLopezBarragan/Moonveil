using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// La vida del jugador, en corazones. Los monstruos de la mina la quitan.
// Fuera de combate (5 segundos sin dar ni recibir golpes y sin monstruos persiguiéndote)
// se recupera un corazón cada 10 segundos.
// Si llega a 0 el jugador se desmaya y aparece fuera de la mina con la vida llena.
public class Vida : MonoBehaviour
{
    public static Vida instancia;
    public static bool desmayado = false;   // static: las herramientas lo miran para no hacer nada

    public int maxima = 5;
    public int actual = 5;
    public float tiempoRegeneracion = 10f;  // segundos fuera de combate para recuperar un corazón
    public float duracionCombate = 5f;      // segundos después del último golpe que se sigue "en combate"
    public float tiempoInvulnerable = 1f;   // después de un golpe, un momento sin recibir más

    // Para que la interfaz haga saltar los corazones (golpe o curación)
    public System.Action alCambiar;

    private float ultimoCombate = -100f;
    private float contadorRegeneracion = 0f;
    private float invulnerableHasta = 0f;
    private PlayerMovement movimiento;
    private SpriteRenderer[] dibujos;       // el jugador y sus capas (para parpadear)

    void Awake()
    {
        instancia = this;
        desmayado = false;
        movimiento = GetComponent<PlayerMovement>();
    }

    public bool EnCombate()
    {
        return Time.time - ultimoCombate < duracionCombate || Monstruo.AlguienPersigue();
    }

    // La espada lo llama al golpear a un monstruo: atacar también cuenta como estar en combate
    public void MarcarCombate()
    {
        ultimoCombate = Time.time;
    }

    // Un monstruo nos ha tocado. "desde" es su posición: nos empuja hacia el otro lado.
    public void RecibirDano(int cantidad, Vector3 desde)
    {
        if (desmayado || Time.time < invulnerableHasta) return;

        actual = Mathf.Max(0, actual - cantidad);
        ultimoCombate = Time.time;
        contadorRegeneracion = 0f;
        invulnerableHasta = Time.time + tiempoInvulnerable;

        Vector2 lejos = ((Vector2)(transform.position - desde)).normalized;
        movimiento.empuje = lejos * 9f;
        TextoFlotante.Crear("-" + cantidad, transform.position + new Vector3(0f, 1.8f, 0f));
        alCambiar?.Invoke();

        if (actual <= 0) StartCoroutine(Desmayarse());
        else StartCoroutine(Parpadear());
    }

    public void Curar(int cantidad)
    {
        actual = Mathf.Min(maxima, actual + cantidad);
        alCambiar?.Invoke();
    }

    void Update()
    {
        if (Time.timeScale == 0f || desmayado) return;

        // Regenerar: solo fuera de combate y si falta vida
        if (actual < maxima && !EnCombate())
        {
            contadorRegeneracion += Time.deltaTime;
            if (contadorRegeneracion >= tiempoRegeneracion)
            {
                contadorRegeneracion = 0f;
                Curar(1);
            }
        }
        else
        {
            contadorRegeneracion = 0f;
        }
    }

    // Lo que falta para el siguiente corazón (0 a 1). La interfaz lo usa para la barrita.
    public float ProgresoRegeneracion()
    {
        return contadorRegeneracion / tiempoRegeneracion;
    }

    // Mientras es invulnerable el jugador parpadea (se cambia la transparencia, así se respeta el color de cada capa)
    IEnumerator Parpadear()
    {
        dibujos = GetComponentsInChildren<SpriteRenderer>();
        while (Time.time < invulnerableHasta)
        {
            float alfa = Mathf.Repeat(Time.time * 10f, 1f) < 0.5f ? 0.3f : 1f;
            PonerAlfa(alfa);
            yield return null;
        }
        PonerAlfa(1f);
    }

    void PonerAlfa(float alfa)
    {
        foreach (SpriteRenderer sr in dibujos)
        {
            if (sr == null) continue;
            Color c = sr.color;
            c.a = alfa;
            sr.color = c;
        }
    }

    // Sin vida: la pantalla se oscurece, se sale de la mina, la mina vuelve al nivel 1 y se recupera la vida
    IEnumerator Desmayarse()
    {
        desmayado = true;
        movimiento.bloqueado = true;
        dibujos = GetComponentsInChildren<SpriteRenderer>();
        PonerAlfa(1f);

        Image negro = CrearPantallaNegra(out Text texto);
        for (float t = 0f; t < 1f; t += Time.deltaTime) { negro.color = new Color(0f, 0f, 0f, t); yield return null; }
        negro.color = Color.black;
        texto.text = "Te has desmayado...";
        yield return new WaitForSeconds(1.5f);

        // Fuera de la mina (por la puerta de salida más cercana) y la mina empieza de nuevo
        if (transform.position.x > 150f) Puerta.SalirCerca(transform.position);
        if (Mina.instancia != null) Mina.instancia.Reiniciar();
        actual = maxima;
        ultimoCombate = -100f;
        alCambiar?.Invoke();
        texto.text = "";

        for (float t = 1f; t > 0f; t -= Time.deltaTime) { negro.color = new Color(0f, 0f, 0f, t); yield return null; }
        Destroy(negro.transform.root.gameObject);
        movimiento.bloqueado = false;
        desmayado = false;
    }

    Image CrearPantallaNegra(out Text texto)
    {
        Transform canvas = AyudaUI.CrearCanvas("CanvasDesmayo", null, 40); // encima de todo
        Image negro = AyudaUI.CrearImagen("Negro", canvas, null, 0);
        negro.rectTransform.anchorMin = Vector2.zero;
        negro.rectTransform.anchorMax = Vector2.one;
        negro.rectTransform.offsetMin = Vector2.zero;
        negro.rectTransform.offsetMax = Vector2.zero;
        negro.color = new Color(0f, 0f, 0f, 0f);

        texto = AyudaUI.CrearTexto("Texto", canvas, "", 32, new Color32(255, 243, 214, 255));
        texto.alignment = TextAnchor.MiddleCenter;
        AyudaUI.Colocar(texto.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600f, 60f));
        return negro;
    }
}
