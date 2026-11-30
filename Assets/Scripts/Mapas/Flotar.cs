using UnityEngine;

// Hace que un objeto suba y baje suavemente (fantasmas y luciérnagas).
public class Flotar : MonoBehaviour
{
    public float altura = 0.15f;    // cuánto sube y baja
    public float velocidad = 2f;
    public float vaiven = 0f;       // si es mayor que 0, también se mueve un poco de lado a lado

    private Vector3 inicio;
    private float desfase;

    void Start()
    {
        inicio = transform.position;
        desfase = Random.Range(0f, 10f); // cada uno empieza en un punto distinto
    }

    void Update()
    {
        float t = Time.time * velocidad + desfase;
        transform.position = inicio + new Vector3(Mathf.Sin(t * 0.7f) * vaiven, Mathf.Sin(t) * altura, 0f);
    }
}
