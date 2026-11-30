using System.Collections;
using UnityEngine;

// Pone la partida guardada cuando la granja ya está montada.
// Espera un frame porque algunos scripts (ControladorJuego, CicloDiaNoche...) ponen sus valores
// de inicio en Start(), y si cargáramos antes lo borrarían.
public class CargarPartida : MonoBehaviour
{
    IEnumerator Start()
    {
        yield return null; // esperar al siguiente frame: ya se han ejecutado todos los Start()
        Partida.Aplicar();
        Destroy(gameObject);
    }
}
