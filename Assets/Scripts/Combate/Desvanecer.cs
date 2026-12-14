using UnityEngine;

// Hace que un dibujo se vuelva transparente poco a poco y luego se borra.
// Lo usan la estela de la espada y los monstruos al morir.
public class Desvanecer : MonoBehaviour
{
    public float duracion = 0.2f;
    public bool encoger = false;   // true = además se hace pequeño

    private SpriteRenderer sr;
    private float alfaInicial;
    private Vector3 escalaInicial;
    private float tiempo = 0f;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        alfaInicial = sr.color.a;
        escalaInicial = transform.localScale;
    }

    void Update()
    {
        tiempo += Time.deltaTime;
        float t = Mathf.Clamp01(tiempo / duracion);

        Color c = sr.color;
        c.a = alfaInicial * (1f - t);
        sr.color = c;
        if (encoger) transform.localScale = escalaInicial * (1f - t * 0.7f);

        if (t >= 1f) Destroy(gameObject);
    }
}
