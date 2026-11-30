// Dibujos de la herrería: iconos mejorados de las herramientas, edificio (fuera y dentro), fragua, yunque, expositor y herrero.
// Uso: node herreria.js          (node herreria.js vista  -> guarda además muestra_herramientas.png para revisar los iconos)
// Hay que ejecutarlo DESPUÉS de hogar.js y personalizado.js (usa el barril, la tienda y las capas del diseñador).
const fs = require('fs'), path = require('path'), crypto = require('crypto');
const { leerPNG, escribirPNG } = require('./png.js');
const { lienzo, hex } = require('./fiesta.js');
const P = 'C:/Users/dam2/Documents/Moonveil/';
const RES = P + 'Assets/Resources/';
const O = hex('#2a1c20');
const guid = () => crypto.randomBytes(16).toString('hex');
function guardar(ruta, w, h, px, metaBase) {
  fs.mkdirSync(path.dirname(ruta), { recursive: true });
  escribirPNG(ruta, w, h, px);
  fs.writeFileSync(ruta + '.meta', fs.readFileSync(metaBase, 'utf8').replace(/^guid: .*$/m, 'guid: ' + guid()).replace(/spriteID: \w+/, 'spriteID: ' + guid()));
}
function metaCarpeta(ruta) { if (!fs.existsSync(ruta + '.meta')) fs.writeFileSync(ruta + '.meta', `fileFormatVersion: 2\nguid: ${guid()}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n`); }
const META_ABAJO = RES + 'Tienda/vendedor.png.meta', META_CENTRO = RES + 'Objetos/madera.png.meta';

// ================================================================ 1. ICONOS DE LAS HERRAMIENTAS MEJORADAS
// Se cambian los 3 grises del metal (y los 3 azules de la regadera) por los colores del material.
const METAL = { '226,234,240': 0, '160,176,190': 1, '92,106,122': 2 };
const AZUL = { '140,194,240': 0, '79,143,214': 1, '47,92,153': 2 };
const MATERIALES = [
  null,
  [[255, 196, 140], [222, 124, 62], [140, 70, 38]],   // 1 cobre
  [[248, 252, 255], [196, 212, 232], [110, 130, 165]], // 2 hierro (acero brillante)
  [[255, 242, 150], [242, 194, 52], [170, 112, 26]],  // 3 oro
  [[236, 226, 255], [166, 140, 245], [90, 66, 176]]   // 4 lunar
];
for (const n of ['azada', 'regadera', 'pico', 'hacha']) {
  const ruta = RES + 'Herramientas/' + n + '.png', im = leerPNG(ruta);
  for (let nivel = 1; nivel <= 4; nivel++) {
    const pal = MATERIALES[nivel];
    const px = im.px.map(p => {
      if (p[3] < 100) return p;
      const k = p.slice(0, 3).join(',');
      const i = n === 'regadera' ? AZUL[k] : METAL[k];
      return i === undefined ? p : [...pal[i], 255];
    });
    // la herramienta lunar brilla: unos destellos blancos
    if (nivel === 4) for (const [x, y] of [[3, 1], [12, 3], [1, 9]]) if (px[y * im.w + x][3] === 0) px[y * im.w + x] = [255, 255, 255, 255];
    guardar(RES + 'Herramientas/' + n + '_' + nivel + '.png', im.w, im.h, px, ruta + '.meta');
  }
}

// ================================================================ 2. HERRERÍA POR FUERA (a partir de la tienda)
{
  const t = leerPNG(RES + 'Tienda/tienda_exterior.png'), W = t.w, H = t.h;
  const L = lienzo(W, H); t.px.forEach((p, i) => L.px[i] = p.slice()); L.pivot = [0.5, 0];
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    const i = y * W + x, [r, g, b, a] = L.px[i]; if (a < 100) continue;
    if (y < 29 && g > r + 15 && b > r + 10) L.px[i] = [Math.round(r * 0.55 + 40), Math.round(g * 0.45), Math.round(b * 0.42), a]; // tejado verde azulado -> rojo oscuro
    else if (y >= 29 && y < 88 && r > 200 && g > 180 && b > 130) {
      // pared crema -> piedra gris con bloques
      const bloque = ((Math.floor(y / 6) % 2) * 5 + x) % 10 === 0 || y % 6 === 0;
      L.px[i] = bloque ? [104, 100, 108, 255] : (r > 230 ? [150, 146, 152, 255] : [136, 132, 140, 255]);
    }
    else if (y >= 47 && y < 58 && ((r > 180 && g < 100) || (r > 230 && g > 220))) L.px[i] = (r > 230 && g > 220) ? [214, 160, 90, 255] : [110, 70, 46, 255]; // toldo -> cuero
  }
  // cartel nuevo: HERRERIA
  L.rect(22, 31, 52, 15, O); L.rect(23, 32, 50, 13, hex('#e8dcc4')); L.rect(23, 43, 50, 2, hex('#c8b89c')); // cartel más ancho
  const letras = { H: ['#...#', '#...#', '#...#', '#####', '#...#', '#...#', '#...#'], E: ['####', '#...', '#...', '###.', '#...', '#...', '####'], R: ['####.', '#...#', '#...#', '####.', '#.#..', '#..#.', '#...#'], I: ['#', '#', '#', '#', '#', '#', '#'], A: ['.###.', '#...#', '#...#', '#####', '#...#', '#...#', '#...#'] };
  let lx = 27; for (const ch of 'HERRERIA') { const g = letras[ch]; for (let j = 0; j < 7; j++) for (let i = 0; i < g[j].length; i++) if (g[j][i] === '#') { L.put(lx + i + 1, 36 + j, hex('#9a8a7a')); L.put(lx + i, 35 + j, hex('#5a2a1e')); } lx += g[0].length + 1; }
  // escaparates: dentro oscuro con el fuego de la fragua y un yunque
  for (const x0 of [7, 61]) {
    L.rect(x0, 60, 28, 24, hex('#2a2026'));
    for (let y = 0; y < 14; y++) for (let x = 0; x < 28; x++) { const d = Math.hypot(x - 14, y - 16); if (d < 12 && (x + y) % 2 === 0) L.put(x0 + x, 60 + y + 8, d < 6 ? hex('#ff9a3a') : hex('#7a3a22')); }
    L.rect(x0 + 8, 76, 12, 3, hex('#4a4a56')); L.rect(x0 + 11, 79, 6, 4, hex('#3a3a46')); L.rect(x0 + 6, 75, 4, 2, hex('#4a4a56'));
    for (let i = 0; i < 5; i++) L.put(x0 + 2 + i, 62 + i, hex('#6a6070'));
  }
  // humo oscuro de la chimenea
  for (const [dx, dy] of [[1, -4], [3, -7], [2, -11], [5, -14]]) L.rect(70 + dx, 2 + dy + 4, 3, 3, hex('#5a5560'));
  guardar(RES + 'Herreria/herreria_exterior.png', W, H, L.px, RES + 'Tienda/tienda_exterior.png.meta');
}

// ================================================================ 3. HERRERÍA POR DENTRO (15 x 10 casillas)
{
  const W = 240, H = 160, L = lienzo(W, H); L.pivot = [0.5, 0.5];
  for (let y = 40; y < H; y++) for (let x = 0; x < W; x++) {
    const fila = Math.floor((y - 40) / 16), desp = (fila % 2) * 12;
    let c = ((Math.floor((x + desp) / 24) + fila) % 2) ? hex('#8a8690') : hex('#96929c');
    if ((y - 40) % 16 === 0 || (x + desp) % 24 === 0) c = hex('#6a6670');
    L.put(x, y, c);
  }
  for (let y = 0; y < 40; y++) for (let x = 0; x < W; x++) {
    const bloque = (y % 8 === 0) || ((Math.floor(y / 8) % 2) * 6 + x) % 12 === 0;
    L.put(x, y, bloque ? hex('#4a4450') : hex('#5c5662'));
  }
  L.rect(0, 0, W, 3, hex('#3a3440')); L.rect(0, 38, W, 2, hex('#3a3440'));
  // herramientas colgadas en la pared
  const herr = ['pico', 'hacha', 'azada', 'pico_2', 'hacha_3', 'azada_1'].map(n => leerPNG(RES + 'Herramientas/' + n + '.png'));
  herr.forEach((im, k) => { const ox = 100 + k * 22, oy = 10; for (let y = 0; y < im.h; y++) for (let x = 0; x < im.w; x++) { const p = im.px[y * im.w + x]; if (p[3] > 100) L.put(ox + x, oy + y, p); } L.put(ox + 8, oy - 1, hex('#2a2026')); });
  L.rect(96, 8, 136, 1, hex('#7a4a2a'));
  const pared = hex('#3a3440');
  L.rect(0, 0, 6, H, pared); L.rect(6, 0, 1, H, O); L.rect(234, 0, 6, H, pared); L.rect(233, 0, 1, H, O);
  L.rect(0, 152, 104, 8, pared); L.rect(136, 152, 104, 8, pared); L.rect(0, 151, 104, 1, O); L.rect(136, 151, 104, 1, O); L.rect(104, 151, 1, 9, O); L.rect(135, 151, 1, 9, O);
  L.rect(108, 144, 24, 12, hex('#6a3a2a')); L.rect(110, 146, 20, 8, hex('#7a4a32'));
  guardar(RES + 'Herreria/herreria_interior.png', W, H, L.px, META_CENTRO);
}

// ================================================================ 4. FRAGUA (2 dibujos), YUNQUE Y EXPOSITOR
for (let f = 0; f < 2; f++) {
  const L = lienzo(44, 46);
  // campana de la chimenea
  for (let y = 0; y < 14; y++) L.rect(10 - Math.floor(y / 2), y, 24 + Math.floor(y / 2) * 2, 1, y < 2 ? hex('#5a5662') : hex('#4a4652'));
  // base de piedra con la boca del fuego
  L.rect(2, 14, 40, 31, hex('#7a7680'));
  for (let y = 16; y < 45; y += 5) for (let x = (y % 10 ? 2 : 6); x < 42; x += 8) L.rect(x, y, 1, 5, hex('#5c5862'));
  for (let y = 16; y < 45; y += 5) L.rect(2, y, 40, 1, hex('#5c5862'));
  L.elipse(22, 32, 13, 10, hex('#2a1a1a'));
  L.rect(9, 32, 27, 10, hex('#2a1a1a'));
  L.elipse(22, 38, 10, 5, f ? hex('#ff7a2a') : hex('#e85a1a'));
  L.elipse(22, 36, 7, 5, f ? hex('#ffc84a') : hex('#ffa83a'));
  L.elipse(f ? 21 : 23, 35, 3, 4, hex('#fff2b0'));
  for (const [x, y] of (f ? [[14, 30], [30, 28], [24, 26]] : [[16, 28], [28, 30], [20, 25]])) L.put(x, y, hex('#ffd36b'));
  L.rect(0, 43, 44, 3, hex('#4a4652'));
  L.contorno();
  guardar(RES + 'Herreria/fragua_' + f + '.png', L.w, L.h, L.px, META_ABAJO);
}
{
  const L = lienzo(26, 18);
  L.rect(3, 2, 18, 4, hex('#5a5a68')); L.rect(0, 2, 5, 3, hex('#5a5a68')); L.rect(3, 2, 18, 1, hex('#8a8a98'));
  L.rect(8, 6, 8, 5, hex('#4a4a56')); L.rect(5, 11, 14, 3, hex('#4a4a56'));
  L.rect(4, 14, 16, 4, hex('#7a4a2a')); L.rect(4, 14, 16, 1, hex('#9a6a42'));
  L.contorno();
  guardar(RES + 'Herreria/yunque.png', L.w, L.h, L.px, META_ABAJO);
}
{
  const L = lienzo(30, 36);
  L.rect(1, 0, 28, 34, hex('#7a4a2a')); L.rect(3, 2, 24, 30, hex('#9a6a42'));
  for (let y = 6; y < 32; y += 6) L.rect(3, y, 24, 1, hex('#7a4a2a'));
  const muestra = ['pico_3', 'hacha_2', 'azada_4'].map(n => leerPNG(RES + 'Herramientas/' + n + '.png'));
  muestra.forEach((im, k) => { const ox = 7, oy = 2 + k * 10; for (let y = 0; y < im.h; y++) for (let x = 0; x < im.w; x++) { const p = im.px[y * im.w + x]; if (p[3] > 100 && y < 12) L.put(ox + x, oy + y, p); } });
  L.rect(1, 34, 3, 2, hex('#55331e')); L.rect(26, 34, 3, 2, hex('#55331e'));
  L.contorno();
  guardar(RES + 'Herreria/expositor.png', L.w, L.h, L.px, META_ABAJO);
}

// ================================================================ 5. EL HERRERO (con las capas del diseñador)
{
  const C = RES + 'Personajes/personalizado/';
  const capas = [['piel', [178, 122, 82]], ['ojos', [90, 56, 30]], ['arriba_lisa', [64, 64, 74]], ['abajo_peto', [120, 84, 52]], ['pelo_rapado', [44, 36, 40]]];
  fs.mkdirSync(RES + 'NPCs/herrero', { recursive: true }); metaCarpeta(RES + 'NPCs/herrero');
  for (const d of ['abajo', 'arriba', 'lado']) for (const n of [0, 1, 2]) {
    const nombre = d + '_' + n, base = leerPNG(C + nombre + '.png'), r = base.px.map(p => p.slice());
    for (const [capa, c] of capas) leerPNG(C + capa + '/' + nombre + '.png').px.forEach((p, i) => { if (p[3]) r[i] = [Math.round(p[0] * c[0] / 255), Math.round(p[1] * c[1] / 255), Math.round(p[2] * c[2] / 255), 255]; });
    guardar(RES + 'NPCs/herrero/' + nombre + '.png', base.w, base.h, r, META_ABAJO);
  }
}
metaCarpeta(RES + 'Herreria');

// ================================================================ hoja de revisión (solo con "node herreria.js vista")
if (process.argv[2] === 'vista') {
  const fil = [];
  for (const n of ['azada', 'regadera', 'pico', 'hacha']) fil.push([n, ...[1, 2, 3, 4].map(k => n + '_' + k)].map(f => leerPNG(RES + 'Herramientas/' + f + '.png')));
  const Z = 5, W = 5 * 18 * Z, H = 4 * 18 * Z, px = new Array(W * H).fill([150, 110, 80, 255]);
  fil.forEach((ims, j) => ims.forEach((im, i) => { for (let y = 0; y < im.h * Z; y++) for (let x = 0; x < im.w * Z; x++) { const p = im.px[Math.floor(y / Z) * im.w + Math.floor(x / Z)]; if (p[3] > 100) px[(j * 18 * Z + y + Z) * W + i * 18 * Z + x + Z] = p; } }));
  escribirPNG(__dirname + '/muestra_herramientas.png', W, H, px);
}
console.log('ok');
