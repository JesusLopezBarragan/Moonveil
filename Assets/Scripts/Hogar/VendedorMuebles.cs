using UnityEngine;
using UnityEngine.InputSystem;

// Rosa, la vendedora de la mueblería. Si te pones delante del mostrador y pulsas E,
// se abre la ventana con todos los muebles a la venta.
public class VendedorMuebles : MonoBehaviour
{
    public string nombre = "Rosa";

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
            VentanaCompra.Abrir("Mueblería de " + nombre, Catalogo.tienda, false);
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
