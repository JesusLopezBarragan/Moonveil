# Herramientas para generar los mapas

Estos scripts de **Node.js** crean los dibujos y los datos de los 4 mapas (Nieve, Montaña, Bosque y Otoño) a partir del mapa original de la escena `Granja`. No forman parte del juego: se usan **fuera de Unity**, una vez, y lo que generan se guarda en `Assets/Resources`.

La explicación completa está en `Guia_8_Los_cuatro_mapas.pdf` y `Guia_9_Fiestas_de_los_mapas.pdf`.

| Archivo | Para qué sirve |
|---|---|
| `png.js` | Leer y escribir imágenes PNG (sin librerías externas, solo `zlib` de Node). |
| `mapas.js` | Lee la escena `Granja.unity` y, para cada mapa: recolorea los tiles y la decoración, calcula los árboles/rocas extra y los objetos de fiesta (`extras.json`) y dibuja la miniatura del menú. |
| `fiesta.js` | Dibuja los objetos de fiesta (árbol de Navidad, calabazas, lápidas, setas gigantes...) y los adornos de los tejados. Lo usa `mapas.js`. |
| `crepusculo.js` | Dibuja el fondo de anochecer de la creación de personaje y la elección de mapa. |
| `personalizado.js` | Parte el dibujo del granjero en capas en blanco y gris (base, piel, ojos, 10 peinados, 4 partes de arriba y 3 de abajo) para el diseñador de personaje, y pinta con ellas los 7 vecinos (`Assets/Resources/NPCs`). |
| `hogar.js` | Dibuja el personaje sentado (bancos), la casa por dentro, el arcón, la mueblería (fuera y dentro), la vendedora y los 29 muebles. Escribe en `Assets/Resources/Hogar` y `Assets/Resources/Personajes`. Hay que ejecutarlo **antes** que `mapas.js` (que usa el dibujo de la mueblería). |
| `herreria.js` | Dibuja la herrería (fuera y dentro), la fragua con fuego, el yunque, el expositor, a Bruno el herrero (`Assets/Resources/NPCs/herrero`) y los **16 iconos de herramientas mejoradas** (`pico_1` ... `hacha_4`: cobre, hierro, oro y lunar). Ver `Guia_15_Herreria_y_mejoras.pdf`. |

## Cómo usarlos

1. Instala Node.js (versión 18 o superior).
2. Si el proyecto no está en `C:/Users/dam2/Documents/Moonveil/`, cambia la constante `P` al principio de `mapas.js` y la ruta del `.meta` al final de `crepusculo.js`.
3. Abre una terminal en esta carpeta y ejecuta:

```
node personalizado.js
node hogar.js
node herreria.js
node mapas.js
node crepusculo.js ../../Assets/Resources/Menu/fondo_crepusculo.png
```

`node mapas.js vista` guarda además una imagen del mapa entero de cada tema (`vista_nieve.png`...) para revisarlo.

## Qué genera

```
Assets/Resources/Mapas/<nieve|montana|bosque|otono>/
    tiles/      los 34 tiles recoloreados (mismo nombre que los originales)
    objetos/    la decoración recoloreada (mismo nombre que el dibujo original)
    fiesta/     los objetos de fiesta y los adornos de los tejados
    extras.json la lista de árboles/rocas extra y de objetos de fiesta con su posición
Assets/Resources/Menu/
    mapa_<tema>.png       miniaturas para el menú
    fondo_crepusculo.png  fondo de la creación de personaje y la elección de mapa
```

**Ojo:** cada vez que se ejecuta se crean los `.meta` con GUID nuevos. Es mejor ejecutarlo con Unity cerrado y hacer commit de todo lo que cambie.
