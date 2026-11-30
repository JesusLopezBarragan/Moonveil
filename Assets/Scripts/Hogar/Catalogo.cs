// Las dos listas de muebles del juego.
public static class Catalogo
{
    // Lo que vende Rosa en la mueblería (se paga con monedas)
    public static Mueble[] tienda =
    {
        new Mueble("Barril", "barril", 20, 0, false),
        new Mueble("Silla de madera", "silla", 25, 0, false),
        new Mueble("Planta en maceta", "planta", 30, 0, false),
        new Mueble("Mesita de noche", "mesita", 35, 0, false),
        new Mueble("Lámpara de pie", "lampara", 45, 0, false),
        new Mueble("Cuadro del valle", "cuadro", 50, 0, true),
        new Mueble("Espejo dorado", "espejo", 55, 0, true),
        new Mueble("Mesa de comedor", "mesa", 60, 0, false),
        new Mueble("Alfombra redonda", "alfombra", 70, 0, false),
        new Mueble("Globo terráqueo", "globo_terraqueo", 85, 0, false),
        new Mueble("Estantería con libros", "estanteria", 90, 0, false),
        new Mueble("Reloj de pie", "reloj", 110, 0, false),
        new Mueble("Cama de matrimonio", "cama", 120, 0, false),
        new Mueble("Armario", "armario", 130, 0, false),
        new Mueble("Cabeza de alce", "cabeza_alce", 140, 0, true),
        new Mueble("Sofá azul", "sofa", 150, 0, false),
        new Mueble("Tocadiscos", "tocadiscos", 160, 0, false),
        new Mueble("Acuario", "acuario", 180, 0, false),
        new Mueble("Chimenea", "chimenea", 220, 0, false),
        new Mueble("Oso de peluche gigante", "oso_gigante", 250, 0, false),
        new Mueble("Trofeo de oro", "trofeo", 300, 0, false),
        new Mueble("Piano", "piano", 400, 0, false),
        new Mueble("Cofre del tesoro", "cofre_tesoro", 500, 0, false)
    };

    // Lo que se puede fabricar en el arcón de casa (se paga con madera)
    public static Mueble[] arcon =
    {
        new Mueble("Caja de madera", "caja_madera", 0, 2, false),
        new Mueble("Pato de madera", "pato_madera", 0, 2, false),
        new Mueble("Taburete", "taburete", 0, 3, false),
        new Mueble("Silla coja", "silla_coja", 0, 4, false),
        new Mueble("Mesa torcida", "mesa_torcida", 0, 6, false),
        new Mueble("Estatua de troncos", "estatua_troncos", 0, 8, false)
    };

    // NUEVO (cargar partida): busca un mueble por su dibujo en las dos listas (null si no está)
    public static Mueble Buscar(string dibujo)
    {
        foreach (Mueble mueble in tienda) if (mueble.dibujo == dibujo) return mueble;
        foreach (Mueble mueble in arcon) if (mueble.dibujo == dibujo) return mueble;
        return null;
    }
}
