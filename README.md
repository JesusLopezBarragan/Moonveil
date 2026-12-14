# 🌙 Moonveil

Videojuego de granja en 2D hecho en **Unity** por el equipo **Yellow Stone**, inspirado en *Stardew Valley*: cultivar, picar en la mina, pescar, decorar tu casa y vivir el día a día de un pueblo tranquilo.

**Integrantes:** Jesús López Barragán, Eduardo Orjuela Catala, Jesús Buiza y Jaime Sánchez.

---

## ¿De qué va?

Eliges y diseñas a tu personaje, escoges uno de los mapas (Nieve, Montaña, Bosque u Otoño) y empiezas en tu granja. A partir de ahí:

- 🌱 **Granja:** labras la tierra con la azada, siembras, riegas y recoges zanahorias.
- 🪓 **Recursos:** talas árboles y rompes piedras para conseguir materiales.
- ⛏️ **Mina:** niveles generados al azar; cuanto más bajas, mejores minerales (cobre, hierro y oro).
- ⚔️ **Combate:** monstruos en la mina, más duros cuanto más hondo, que se derrotan con la espada. La vida se regenera fuera de combate.
- 🎣 **Pesca:** con la caña, mirando al agua.
- 🏪 **Pueblo:** tienda para vender, mueblería, herrería para mejorar herramientas y vecinos con los que hablar.
- 🏠 **Casa:** entras en tu casa y la decoras; los muebles se guardan en la mochila y los colocas donde quieras.
- 🌗 **Día y noche:** el tiempo pasa y el mapa cambia de luz; cada mapa tiene su propia fiesta.
- 💾 **Partida:** se guarda desde el menú de pausa y se carga desde el menú principal.

## Controles

| Tecla | Acción |
|---|---|
| `W A S D` / flechas | Moverse |
| `Shift` | Correr (gasta energía) |
| `1`–`7` / rueda del ratón | Elegir herramienta (`7` = espada) |
| `Espacio` / clic izquierdo | Usar herramienta |
| `E` | Interactuar (recoger, pescar, entrar, hablar, sentarse…) |
| `I` / `Tab` | Abrir la mochila |
| `P` | Ayuda con todos los controles |
| `Esc` | Pausa (guardar partida, opciones, salir) |

## Cómo abrirlo

1. Clona el repositorio:
   ```bash
   git clone https://github.com/JesusLopezBarragan/Moonveil.git
   ```
2. Ábrelo con **Unity 6000.6.0f1** desde Unity Hub (la primera vez tarda en importar).
3. Abre la escena `Assets/Scenes/MenuScene.unity` y pulsa **Play**.

## Estructura del proyecto

| Carpeta | Contenido |
|---|---|
| `Assets/Scenes` | `MenuScene` (menús y creación de personaje) y `Granja` (el juego) |
| `Assets/Scripts` | Código C#, separado por sistemas: `Granja`, `Herramientas`, `Inventario`, `Mina`, `Tienda`, `Herreria`, `Hogar`, `NPCs`, `Mapas`, `Partida`, `Audio`, `Interface`… |
| `Assets/Resources` | Dibujos y sonidos que el código carga en tiempo de ejecución |
| `Assets/UIElements` | Menús hechos con UI Toolkit (`.uxml` / `.uss`) |
| `Documentación` | Guías paso a paso en PDF de cada mecánica (ver su [`readme.md`](Documentación/readme.md)) |
| `Web` | Página web del proyecto |

> Casi todo el juego se monta por código al cargar la escena `Granja` (lo hace `InstaladorHerramientas`), así que la escena apenas tiene objetos colocados a mano.

## Tecnologías

- Unity 6 con **URP 2D** y el **nuevo Input System**
- C# para la lógica del juego
- UI Toolkit para los menús y uGUI para la interfaz dentro del juego
- Dibujos pixel art (parte hechos con los scripts de `Documentación/Herramientas_mapas`)

## Ramas

- `main`: versión estable
- `develop`: donde se junta el trabajo de todos
- `feature/*`: una rama por mecánica nueva (por ejemplo, `feature/mecanicas`)
