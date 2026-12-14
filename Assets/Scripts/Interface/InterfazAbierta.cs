// ¿Hay alguna ventana abierta (mochila, conversación, compra de muebles, vendedor)?
// Mientras haya una, la E no debe hacer otras cosas (sentarse, entrar por una puerta...).
public static class InterfazAbierta
{
    public static bool Alguna()
    {
        return InterfazInventario.abierto || VentanaCompra.abierta || VentanaHerreria.abierta || ColocarMueble.activo || CajaDialogo.abierta || Vendedor.conversacionAbierta;
    }
}
