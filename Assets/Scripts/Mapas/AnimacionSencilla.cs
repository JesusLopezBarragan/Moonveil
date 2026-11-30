using UnityEngine;

// Va cambiando el dibujo cada cierto tiempo (luces de Navidad, calabazas, caldero, setas que brillan...).
public class AnimacionSencilla : MonoBehaviour
{
    public Sprite[] fotogramas;
    public float tiempoPorFotograma = 0.5f;

    private SpriteRenderer sr;
    private float contador;
    private int actual = 0;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        contador = Random.Range(0f, tiempoPorFotograma); // así no parpadean todos a la vez
    }

    void Update()
    {
        contador += Time.deltaTime;
        if (contador >= tiempoPorFotograma)
        {
            contador = 0f;
            actual++;
            if (actual >= fotogramas.Length) actual = 0; // vuelta al primero
            sr.sprite = fotogramas[actual];
        }
    }
}
