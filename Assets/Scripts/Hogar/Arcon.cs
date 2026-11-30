using UnityEngine;
using UnityEngine.InputSystem;

// El arcón de casa. Si estás al lado y pulsas E, se abre la ventana para fabricar muebles con madera.
public class Arcon : MonoBehaviour
{
    private bool jugadorCerca = false;
    private GameObject aviso;

    void Start()
    {
        aviso = AyudaUI.CrearAviso(transform, "E: abrir el arcón");
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // juego en pausa

        aviso.SetActive(jugadorCerca && !InterfazAbierta.Alguna());
        if (jugadorCerca && !InterfazAbierta.Alguna() && Keyboard.current.eKey.wasPressedThisFrame)
        {
            VentanaCompra.Abrir("Arcón: fabricar muebles", Catalogo.arcon, true);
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
