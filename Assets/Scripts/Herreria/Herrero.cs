using UnityEngine;
using UnityEngine.InputSystem;

// Bruno, el herrero. Si te pones delante del mostrador y pulsas E,
// se abre la ventana para mejorar las herramientas con minerales.
public class Herrero : MonoBehaviour
{
    public string nombre = "Bruno";

    private bool jugadorCerca = false;
    private GameObject aviso;

    void Start()
    {
        aviso = AyudaUI.CrearAviso(transform, "E: hablar con " + nombre);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // juego en pausa

        aviso.SetActive(jugadorCerca && !InterfazAbierta.Alguna());
        if (jugadorCerca && !InterfazAbierta.Alguna() && Keyboard.current.eKey.wasPressedThisFrame)
        {
            VentanaHerreria.Abrir();
        }
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Player")) jugadorCerca = true;
    }

    void OnTriggerExit2D(Collider2D otro)
    {
        if (otro.CompareTag("Player")) jugadorCerca = false;
    }
}
