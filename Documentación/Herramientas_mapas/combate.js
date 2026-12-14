// Dibujos del combate: la espada (y sus 4 mejoras), el tajo, los monstruos de la mina y los corazones de vida.
// Uso: node combate.js          (node combate.js vista -> guarda además muestra_combate.png para revisarlos)
const fs = require('fs'), path = require('path'), crypto = require('crypto');
const { leerPNG, escribirPNG } = require('./png.js');
const { lienzo, hex } = require('./fiesta.js');
const P = 'C:/Users/dam2/Documents/Moonveil/';
const RES = P + 'Assets/Resources/';
const guid = () => crypto.randomBytes(16).toString('hex');
function guardar(ruta, w, h, px, metaBase) {
  fs.mkdirSync(path.dirname(ruta), { recursive: true });
  escribirPNG(ruta, w, h, px);
  fs.writeFileSync(ruta + '.meta', fs.readFileSync(metaBase, 'utf8').replace(/^guid: .*$/m, 'guid: ' + guid()).replace(/spriteID: \w+/, 'spriteID: ' + guid()));
}
function metaCarpeta(ruta) { if (!fs.existsSync(ruta + '.meta')) fs.writeFileSync(ruta + '.meta', `fileFormatVersion: 2\nguid: ${guid()}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n`); }
const META_HERRAMIENTA = RES + 'Herramientas/pico.png.meta';   // pivote en el mango (abajo a la izquierda)
const META_ABAJO = RES + 'Tienda/vendedor.png.meta';           // pivote abajo en el centro
const META_CENTRO = RES + 'Objetos/madera.png.meta';           // pivote en el centro
const MARRON = [59, 36, 22, 255];
const hecho = [];

// ================================================================ 1. LA ESPADA (16x16, en diagonal como las demás herramientas)
// La hoja usa los mismos 3 grises que el pico y el hacha, así herreria.js / el bucle de abajo la recolorean igual.
const CLARO = [226, 234, 240, 255], MEDIO = [160, 176, 190, 255], OSCURO = [92, 106, 122, 255];
{
  const L = lienzo(16, 16);
  for (let k = 0; k <= 8; k++) {
    const x = 5 + k, y = 10 - k;
    L.put(x, y, MEDIO);                  // centro de la hoja
    L.put(x + 1, y, CLARO);              // filo de arriba (brilla)
    if (k >= 1 && k <= 7) L.put(x, y + 1, OSCURO); // filo de abajo (sombra)
  }
  L.put(14, 1, CLARO);                   // la punta
  // la guarda (dorada, perpendicular a la hoja) y el mango de madera
  [[2, 9], [3, 10], [4, 11], [5, 12], [6, 13]].forEach(([x, y], i) => L.put(x, y, i === 2 ? hex('#ffe07a') : hex('#e8b23c')));
  L.put(3, 9, hex('#a8701e')); L.put(6, 12, hex('#a8701e'));
  L.put(3, 12, [201, 138, 79, 255]); L.put(2, 13, [110, 63, 34, 255]);
  L.put(1, 14, hex('#e8b23c'));          // el pomo
  L.contorno(MARRON);
  guardar(RES + 'Herramientas/espada.png', 16, 16, L.px, META_HERRAMIENTA);

  // Las 4 mejoras: mismos colores que herreria.js (cobre, hierro, oro y lunar)
  const METAL = { '226,234,240': 0, '160,176,190': 1, '92,106,122': 2 };
  const MATERIALES = [null,
    [[255, 196, 140], [222, 124, 62], [140, 70, 38]],
    [[248, 252, 255], [196, 212, 232], [110, 130, 165]],
    [[255, 242, 150], [242, 194, 52], [170, 112, 26]],
    [[236, 226, 255], [166, 140, 245], [90, 66, 176]]];
  for (let nivel = 1; nivel <= 4; nivel++) {
    const px = L.px.map(p => { if (p[3] < 100) return p; const i = METAL[p.slice(0, 3).join(',')]; return i === undefined ? p : [...MATERIALES[nivel][i], 255]; });
    if (nivel === 4) for (const [x, y] of [[12, 0], [15, 3], [9, 3]]) if (px[y * 16 + x][3] === 0) px[y * 16 + x] = [255, 255, 255, 255];
    guardar(RES + 'Herramientas/espada_' + nivel + '.png', 16, 16, px, META_HERRAMIENTA);
  }
  hecho.push('espada');
}

// ================================================================ 2. EL TAJO (media luna de 32x32 que mira a la derecha; en el juego se gira)
{
  const W = 32, px = new Array(W * W).fill(null).map(() => [0, 0, 0, 0]);
  for (let y = 0; y < W; y++) for (let x = 0; x < W; x++) {
    const dx = x + 0.5 - 10, dy = y + 0.5 - 16;      // centro del arco un poco a la izquierda
    const r = Math.hypot(dx, dy), a = Math.atan2(dy, dx) * 180 / Math.PI;
    if (Math.abs(a) > 75) continue;
    const grosor = 5.5 * Math.cos(a / 75 * Math.PI / 2); // grueso en el centro, fino en las puntas
    const dentro = r - 11;
    if (dentro < 0 || dentro > grosor) continue;
    const f = dentro / Math.max(grosor, 0.01);           // 0 = borde de dentro, 1 = borde de fuera
    const alfa = Math.round(255 * (0.35 + 0.65 * f) * Math.min(1, grosor / 2));
    px[y * W + x] = f > 0.7 ? [255, 255, 255, alfa] : [170, 215, 255, alfa];
  }
  guardar(RES + 'Combate/tajo.png', W, W, px, META_CENTRO);
  hecho.push('tajo');
}

// ================================================================ 3. LOS MONSTRUOS (2 dibujos cada uno para animarlos)
function babosa(nombre, base, oscuro, claro, cuernos) {
  for (let f = 0; f < 2; f++) {
    const L = lienzo(16, 16);
    // f = 0 normal, f = 1 aplastada (para el salto)
    const rx = f ? 7 : 6, ry = f ? 4 : 5.2, cy = f ? 11.5 : 10.3;
    L.elipse(8, cy, rx, ry, hex(base), hex(oscuro));
    L.rect(8 - rx + 1, 15, rx * 2 - 1, 1, hex(oscuro));           // la base, plana
    L.put(5, cy - ry + 2, hex(claro)); L.put(6, cy - ry + 1.4, hex(claro)); L.put(5, cy - ry + 3, hex(claro)); // brillo
    const ojos = Math.round(cy - 0.5);
    for (const ox of [6, 10]) { L.put(ox, ojos, hex('#1c1420')); L.put(ox, ojos + 1, hex('#1c1420')); L.put(ox, ojos - 1, [255, 255, 255, 255]); }
    if (cuernos) for (const [x, y] of [[4, cy - ry - 0.5], [3, cy - ry - 1.5], [12, cy - ry - 0.5], [13, cy - ry - 1.5]]) L.put(x, y, hex('#f4e8d0'));
    L.contorno(MARRON);
    guardar(RES + 'Combate/' + nombre + '_' + f + '.png', 16, 16, L.px, META_ABAJO);
  }
  hecho.push(nombre);
}
babosa('babosa_verde', '#6cc644', '#3f8f2a', '#d4ffa8', false);
babosa('babosa_azul', '#4a8ef0', '#2a5aa8', '#cfe6ff', false);
babosa('babosa_roja', '#e0483a', '#8f2420', '#ffc0b0', true);

for (let f = 0; f < 2; f++) {
  // Murciélago: alas arriba (f = 0) y alas abajo (f = 1)
  const L = lienzo(16, 12);
  L.elipse(8, 6, 2.6, 3, hex('#5a3c78'), hex('#3a2450'));
  L.put(6, 2, hex('#5a3c78')); L.put(10, 2, hex('#5a3c78'));   // orejas
  L.put(7, 5, hex('#ffd84a')); L.put(9, 5, hex('#ffd84a'));    // ojos
  L.put(8, 8, [255, 255, 255, 255]);                           // colmillo
  const ala = f ? [[5, 6], [4, 7], [3, 7], [2, 8], [1, 9], [3, 8], [2, 9]] : [[5, 5], [4, 4], [3, 3], [2, 3], [1, 2], [3, 4], [2, 4], [4, 5]];
  for (const [x, y] of ala) { L.put(x, y, hex('#7a5aa0')); L.put(15 - x, y, hex('#7a5aa0')); }
  L.contorno(MARRON);
  guardar(RES + 'Combate/murcielago_' + f + '.png', 16, 12, L.px, META_ABAJO);
}
hecho.push('murcielago');

// ================================================================ 4. LOS CORAZONES DE VIDA (9x8)
const CORAZON = ['.OO...OO.', 'OWRRORRRO', 'OWRRRRRRO', 'ORRRRRRDO', '.ORRRRDO.', '..ORRDO..', '...ODO...', '....O....'];
for (const [nombre, col] of [['corazon_lleno', { O: MARRON, W: [255, 214, 214, 255], R: [230, 58, 70, 255], D: [160, 30, 50, 255] }],
                             ['corazon_vacio', { O: MARRON, W: [110, 96, 104, 255], R: [72, 60, 70, 255], D: [52, 42, 52, 255] }]]) {
  const px = [];
  for (const fila of CORAZON) for (const c of fila) px.push(c === '.' ? [0, 0, 0, 0] : col[c]);
  guardar(RES + 'Combate/' + nombre + '.png', 9, 8, px, META_CENTRO);
}
hecho.push('corazones');
metaCarpeta(RES + 'Combate');

// ================================================================ hoja de revisión
if (process.argv[2] === 'vista') {
  const lista = ['Herramientas/espada', 'Herramientas/espada_1', 'Herramientas/espada_2', 'Herramientas/espada_3', 'Herramientas/espada_4', 'Combate/tajo',
    'Combate/babosa_verde_0', 'Combate/babosa_verde_1', 'Combate/babosa_azul_0', 'Combate/babosa_roja_0', 'Combate/babosa_roja_1', 'Combate/murcielago_0', 'Combate/murcielago_1', 'Combate/corazon_lleno', 'Combate/corazon_vacio'];
  const Z = 5, celda = 34, W = lista.length * celda * Z, H = celda * Z, px = new Array(W * H).fill([150, 110, 80, 255]);
  lista.forEach((r, i) => { const im = leerPNG(RES + r + '.png'); for (let y = 0; y < im.h * Z; y++) for (let x = 0; x < im.w * Z; x++) { const p = im.px[Math.floor(y / Z) * im.w + Math.floor(x / Z)]; if (p[3] > 30) { const a = p[3] / 255, q = px[(y + Z) * W + i * celda * Z + x + Z]; px[(y + Z) * W + i * celda * Z + x + Z] = [0, 1, 2].map(k => Math.round(p[k] * a + q[k] * (1 - a))).concat(255); } } });
  escribirPNG(process.argv[3] || __dirname + '/muestra_combate.png', W, H, px);
}
console.log('ok: ' + hecho.join(', '));
