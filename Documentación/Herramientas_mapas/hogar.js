// Dibujos del hogar: personaje sentado, casa por dentro, arcón, mueblería, vendedora y muebles.
// Uso: node hogar.js   (escribe en Assets/Resources/Hogar y Assets/Resources/Personajes)
const fs = require('fs'), path = require('path'), crypto = require('crypto');
const { leerPNG, escribirPNG } = require('./png.js');
const { lienzo, hex } = require('./fiesta.js');
const P = 'C:/Users/dam2/Documents/Moonveil/';
const RES = P + 'Assets/Resources/';
const O = hex('#2a1c20');
const guid = () => crypto.randomBytes(16).toString('hex');
const META_ABAJO = RES + 'Tienda/vendedor.png.meta', META_CENTRO = RES + 'Objetos/madera.png.meta';
function guardar(ruta, L, metaBase, ppu) {
  fs.mkdirSync(path.dirname(ruta), { recursive: true });
  escribirPNG(ruta, L.w, L.h, L.px);
  let meta = fs.readFileSync(metaBase || (L.pivot[1] === 0 ? META_ABAJO : META_CENTRO), 'utf8')
    .replace(/^guid: .*$/m, 'guid: ' + guid()).replace(/spriteID: \w+/, 'spriteID: ' + guid());
  if (ppu) meta = meta.replace(/spritePixelsToUnits: \d+/, 'spritePixelsToUnits: ' + ppu);
  fs.writeFileSync(ruta + '.meta', meta);
}
function metaCarpeta(ruta) { if (!fs.existsSync(ruta + '.meta')) fs.writeFileSync(ruta + '.meta', `fileFormatVersion: 2\nguid: ${guid()}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n`); }
const desdeImg = (i) => { const L = lienzo(i.w, i.h); i.px.forEach((p, k) => L.px[k] = p.slice()); return L; };

const MC = hex('#d9a066'), M = hex('#b07444'), MO = hex('#7a4a2a'), MOO = hex('#55331e');
const ORO = hex('#e8c050'), ORO2 = hex('#b88a2a');

// ================================================================ 1. PERSONAJE SENTADO
// Se quitan filas de las piernas (las rodillas vienen hacia nosotros y se ven más cortas)
// y el cuerpo baja: así parece sentado. sentado_0 = a medias (animación), sentado_1 = sentado.
function sentar(i, parte) {
  let y0 = i.h, y1 = 0;
  for (let y = 0; y < i.h; y++) for (let x = 0; x < i.w; x++) if (i.px[y * i.w + x][3] > 100) { y0 = Math.min(y0, y); y1 = Math.max(y1, y); }
  const alto = y1 - y0 + 1, inicio = y0 + Math.round(alto * 0.72), quitar = Math.max(1, Math.round(alto * 0.15 * parte));
  const L = lienzo(i.w, i.h);
  let destino = i.h - 1;
  for (let y = i.h - 1; y >= 0; y--) {
    if (y >= inicio && y < inicio + quitar) continue; // fila de pierna que se quita
    for (let x = 0; x < i.w; x++) L.px[destino * i.w + x] = i.px[y * i.w + x].slice();
    destino--;
  }
  return L;
}
const personajes = [
  ['granjero', P + 'Assets/Sprites/Personaje/jugador_abajo_0.png', 16],
  ['aventurera', RES + 'Personajes/aventurera/quieto_south.png', 20],
  ['explorador', RES + 'Personajes/explorador/quieto_south.png', 30]
];
for (const [carpeta, ruta, ppu] of personajes) {
  const i = leerPNG(ruta);
  guardar(RES + 'Personajes/' + carpeta + '/sentado_0.png', sentar(i, 0.5), META_ABAJO, ppu);
  guardar(RES + 'Personajes/' + carpeta + '/sentado_1.png', sentar(i, 1), META_ABAJO, ppu);
}

// ================================================================ 2. MUEBLES
const muebles = {};
function m(nombre, w, h, dibujar) { const L = lienzo(w, h); dibujar(L); L.contorno(); muebles[nombre] = L; }

m('silla', 16, 22, L => { L.rect(3, 1, 10, 10, M); L.rect(5, 3, 6, 6, MC); L.rect(2, 11, 12, 3, MC); L.rect(2, 13, 12, 1, MO); L.rect(3, 14, 2, 7, MO); L.rect(11, 14, 2, 7, MO); });
m('mesa', 30, 18, L => { L.rect(1, 3, 28, 4, MC); L.rect(1, 7, 28, 2, M); L.rect(3, 9, 3, 8, MO); L.rect(24, 9, 3, 8, MO); L.rect(10, 4, 10, 1, hex('#f0e0c0')); });
m('cama', 28, 34, L => { L.rect(2, 0, 24, 8, M); L.rect(4, 2, 20, 4, MC); L.rect(2, 8, 24, 24, hex('#f4f0e8')); L.rect(6, 10, 16, 5, hex('#fff8e8')); L.rect(2, 17, 24, 15, hex('#c84848')); L.rect(2, 17, 24, 2, hex('#e86868')); for (let x = 4; x < 26; x += 6) L.rect(x, 22, 3, 3, hex('#e8c050')); L.rect(2, 32, 3, 2, MO); L.rect(23, 32, 3, 2, MO); });
m('sofa', 34, 22, L => { const t = hex('#4a6ac8'), t2 = hex('#6a8ae0'), t3 = hex('#3a52a0'); L.rect(3, 2, 28, 9, t); L.rect(3, 11, 28, 6, t2); L.rect(0, 6, 5, 12, t3); L.rect(29, 6, 5, 12, t3); L.rect(17, 11, 1, 6, t3); L.rect(2, 18, 2, 3, MO); L.rect(30, 18, 2, 3, MO); L.rect(6, 4, 8, 5, hex('#e8c050')); });
m('estanteria', 26, 34, L => { L.rect(0, 0, 26, 34, M); L.rect(2, 2, 22, 30, MOO); const libros = ['#c84848', '#4a6ac8', '#4a9a5a', '#e8c050', '#a05ac8', '#e88a3a']; for (let f = 0; f < 3; f++) { L.rect(2, 10 + f * 10, 22, 2, MC); let x = 3; let k = f; while (x < 22) { const w = 2 + (k % 2), h = 5 + (k % 3); L.rect(x, 10 + f * 10 - h, w, h, hex(libros[k % 6])); x += w + 1; k++; } } });
m('lampara', 14, 32, L => { for (let y = 0; y < 9; y++) L.rect(3 - Math.floor(y / 4), y, 8 + Math.floor(y / 4) * 2, 1, y < 2 ? hex('#fff4b0') : hex('#f5d35a')); L.rect(6, 9, 2, 19, MOO); L.elipse(7, 29, 5, 2, MOO); });
m('alfombra', 34, 20, L => { L.elipse(17, 10, 16, 9, hex('#b03838')); L.elipse(17, 10, 13, 7, hex('#d85050')); L.elipse(17, 10, 9, 4.5, hex('#e8c050')); L.elipse(17, 10, 5, 2.5, hex('#4a6ac8')); });
m('planta', 16, 24, L => { L.elipse(8, 8, 7, 7, hex('#4a9a5a')); L.elipse(5, 6, 3, 3, hex('#6aba6a')); L.elipse(11, 9, 3, 3, hex('#3a7a4a')); L.rect(7, 12, 2, 4, hex('#3a7a4a')); for (let y = 15; y < 24; y++) L.rect(3 + Math.floor((y - 15) / 3), y, 10 - Math.floor((y - 15) / 3) * 2, 1, y < 17 ? hex('#e08a5a') : hex('#c06a3a')); });
m('reloj', 14, 36, L => { L.rect(1, 0, 12, 36, M); L.rect(2, 2, 10, 10, MC); L.elipse(7, 7, 4, 4, hex('#fff8e8')); L.rect(7, 4, 1, 4, O); L.rect(7, 7, 3, 1, O); L.rect(3, 14, 8, 18, MOO); L.rect(6, 15, 2, 10, ORO2); L.elipse(7, 27, 2, 2, ORO); });
m('chimenea', 34, 34, L => { const p = hex('#9a968e'), p2 = hex('#7a766e'); L.rect(0, 4, 34, 30, p); for (let y = 6; y < 34; y += 4) for (let x = (y % 8 ? 0 : 3); x < 34; x += 7) L.rect(x, y, 1, 4, p2); for (let y = 6; y < 34; y += 4) L.rect(0, y, 34, 1, p2); L.rect(0, 0, 34, 5, MC); L.rect(7, 14, 20, 20, hex('#2a1a1a')); L.elipse(17, 30, 8, 4, hex('#e85a2a')); L.elipse(17, 29, 5, 4, hex('#ffb03a')); L.elipse(17, 29, 2, 3, hex('#fff0a0')); L.rect(9, 32, 16, 2, MOO); });
m('armario', 26, 34, L => { L.rect(0, 0, 26, 34, M); L.rect(2, 2, 10, 28, MC); L.rect(14, 2, 10, 28, MC); L.rect(4, 4, 6, 10, M); L.rect(16, 4, 6, 10, M); L.rect(4, 17, 6, 11, M); L.rect(16, 17, 6, 11, M); L.rect(11, 15, 1, 3, ORO); L.rect(14, 15, 1, 3, ORO); L.rect(1, 30, 3, 4, MOO); L.rect(22, 30, 3, 4, MOO); });
m('cuadro', 22, 18, L => { L.rect(0, 0, 22, 18, ORO2); L.rect(1, 1, 20, 16, ORO); L.rect(3, 3, 16, 12, hex('#8ac8f0')); L.elipse(15, 6, 2, 2, hex('#fff4b0')); L.elipse(8, 15, 9, 5, hex('#5aa84a')); L.elipse(16, 15, 6, 3, hex('#4a8a3a')); L.rect(3, 13, 16, 2, hex('#4a8a3a')); });
m('piano', 32, 28, L => { const n = hex('#2a2430'), n2 = hex('#3e3648'); L.rect(0, 0, 32, 16, n2); L.rect(2, 2, 28, 3, n); L.rect(0, 16, 32, 4, hex('#f4f0e8')); for (let x = 2; x < 32; x += 3) L.rect(x, 16, 1, 4, hex('#bcb4a8')); for (let x = 3; x < 31; x += 6) L.rect(x, 16, 2, 2, n); L.rect(0, 20, 32, 2, n2); L.rect(2, 22, 3, 6, n); L.rect(27, 22, 3, 6, n); L.rect(12, 6, 8, 6, hex('#f4f0e8')); for (let y = 7; y < 12; y += 2) L.rect(13, y, 6, 1, n); });
m('mesita', 16, 16, L => { L.rect(1, 2, 14, 3, MC); L.rect(2, 5, 12, 6, M); L.rect(4, 7, 8, 2, MC); L.rect(7, 7, 2, 1, ORO); L.rect(2, 11, 2, 5, MO); L.rect(12, 11, 2, 5, MO); L.elipse(5, 1, 2, 1.5, hex('#fff4b0')); });
m('acuario', 26, 22, L => { L.rect(0, 0, 26, 16, hex('#bfe4f4')); L.rect(1, 3, 24, 12, hex('#5ab0e0')); L.rect(1, 13, 24, 2, hex('#e8d8a0')); L.elipse(8, 8, 3, 2, hex('#f08a3a')); L.put(11, 8, hex('#f08a3a')); L.elipse(18, 10, 2.5, 1.5, hex('#f5d35a')); L.rect(4, 9, 1, 5, hex('#4a9a5a')); L.rect(21, 8, 1, 6, hex('#4a9a5a')); L.put(14, 5, hex('#ffffff')); L.put(15, 3, hex('#ffffff')); L.rect(2, 16, 22, 6, MO); L.rect(4, 18, 18, 2, M); });
m('barril', 16, 18, L => { L.elipse(8, 9, 7, 8.5, M); L.rect(1, 4, 14, 2, hex('#7a7a86')); L.rect(1, 12, 14, 2, hex('#7a7a86')); L.rect(4, 2, 1, 14, MO); L.rect(11, 2, 1, 14, MO); L.elipse(8, 1.5, 6, 1.5, MC); });
m('tocadiscos', 18, 22, L => { L.rect(1, 10, 16, 12, M); L.rect(3, 13, 12, 6, MC); L.elipse(9, 9, 7, 2.5, hex('#2a2430')); L.elipse(9, 9, 2, 1, hex('#c84848')); for (let i = 0; i < 6; i++) L.rect(12 - i, 1 + i, 2 + i, 1, i < 3 ? ORO : ORO2); });
m('espejo', 16, 24, L => { L.elipse(8, 12, 7, 11, ORO); L.elipse(8, 12, 5.5, 9.5, hex('#c8e8f4')); L.rect(5, 6, 1, 6, hex('#ffffff')); L.rect(6, 4, 1, 3, hex('#ffffff')); });
m('oso_gigante', 26, 30, L => { const c = hex('#a8743e'), c2 = hex('#d8a86e'); L.elipse(13, 21, 10, 8, c); L.elipse(13, 10, 8, 7, c); L.elipse(6, 4, 3, 3, c); L.elipse(20, 4, 3, 3, c); L.elipse(13, 13, 4, 3, c2); L.elipse(13, 22, 6, 5, c2); L.elipse(4, 25, 3.5, 3.5, c); L.elipse(22, 25, 3.5, 3.5, c); L.put(10, 9, O); L.put(16, 9, O); L.rect(12, 12, 3, 2, O); L.rect(10, 16, 7, 2, hex('#c84848')); });
m('trofeo', 16, 20, L => { L.rect(3, 1, 10, 7, ORO); L.elipse(8, 8, 5, 4, ORO); L.rect(1, 2, 2, 5, ORO2); L.rect(13, 2, 2, 5, ORO2); L.rect(7, 12, 2, 3, ORO2); L.rect(4, 15, 8, 5, MO); L.rect(5, 16, 6, 2, ORO); L.rect(5, 2, 2, 4, hex('#fff4b0')); });
m('globo_terraqueo', 16, 22, L => { L.elipse(8, 8, 7, 7, hex('#4a8ae0')); L.elipse(6, 6, 3, 2.5, hex('#5aa84a')); L.elipse(11, 10, 2.5, 3, hex('#5aa84a')); L.put(5, 4, hex('#ffffff')); L.rect(7, 15, 2, 4, MOO); L.elipse(8, 20, 5, 1.5, MO); });
m('cabeza_alce', 28, 22, L => {
  const c = hex('#8a5a36'), c2 = hex('#e8d8b0');
  // cuernos: un tallo que sale de la cabeza, una pala horizontal y puntas hacia arriba
  L.rect(9, 3, 2, 6, c2); L.rect(17, 3, 2, 6, c2);
  L.rect(2, 3, 9, 2, c2); L.rect(17, 3, 9, 2, c2);
  for (const x of [2, 5, 8, 19, 22, 25]) L.rect(x, 0, 1, 3, c2);
  L.elipse(14, 12, 6, 6.5, c); L.elipse(14, 17, 4, 3, hex('#6e4428'));
  L.elipse(7.5, 9, 2, 1.2, c); L.elipse(20.5, 9, 2, 1.2, c);
  L.put(11, 11, O); L.put(17, 11, O); L.put(13, 17, O); L.put(15, 17, O);
  L.rect(8, 20, 12, 2, MO);
});
m('cofre_tesoro', 22, 18, L => { L.rect(1, 6, 20, 12, M); L.elipse(11, 6, 10, 5, MC); L.rect(1, 6, 20, 2, ORO); L.rect(1, 12, 20, 1, ORO2); L.rect(9, 7, 4, 5, ORO); L.put(11, 9, O); L.rect(4, 2, 3, 2, ORO); L.rect(14, 1, 3, 3, hex('#f5d35a')); L.put(10, 0, hex('#ffffff')); });
// Muebles "tontos" que se fabrican con madera en el arcón
m('taburete', 12, 14, L => { L.elipse(6, 3, 5, 2.5, MC); L.rect(2, 4, 2, 9, MO); L.rect(8, 4, 2, 9, MO); L.rect(3, 9, 6, 1, M); });
m('caja_madera', 16, 14, L => { L.rect(1, 1, 14, 12, M); L.rect(1, 1, 14, 2, MC); L.rect(1, 6, 14, 1, MO); for (let i = 1; i < 14; i++) L.put(i + 1, i, MO); });
m('silla_coja', 18, 22, L => { for (let y = 0; y < 10; y++) L.rect(3 + Math.floor(y / 3), y, 9, 1, M); L.rect(4, 11, 12, 3, MC); L.rect(4, 14, 2, 7, MO); L.rect(13, 14, 2, 4, MO); L.rect(13, 19, 2, 2, hex('#9a968e')); });
m('mesa_torcida', 26, 18, L => { for (let x = 1; x < 25; x++) L.rect(x, 3 + Math.floor(x / 9), 1, 4, MC); L.rect(3, 9, 3, 8, MO); L.rect(19, 11, 3, 6, MO); L.rect(18, 15, 5, 2, M); });
m('pato_madera', 16, 14, L => { L.elipse(8, 9, 7, 4, MC); L.elipse(4, 4, 3, 3, MC); L.rect(0, 4, 2, 1, hex('#e8a040')); L.put(4, 3, O); L.rect(10, 7, 4, 1, M); L.rect(3, 13, 10, 1, MO); });
m('estatua_troncos', 16, 26, L => { L.rect(2, 16, 12, 9, M); L.rect(4, 8, 8, 8, MC); L.rect(5, 1, 6, 7, M); L.rect(6, 3, 1, 1, O); L.rect(9, 3, 1, 1, O); L.rect(7, 5, 2, 1, O); for (const [x, y] of [[3, 18], [6, 10], [6, 2]]) L.rect(x, y, 10 - (x - 3) * 1, 1, MO); L.rect(0, 10, 4, 2, MC); L.rect(12, 10, 4, 2, MC); });

for (const n in muebles) guardar(RES + 'Hogar/muebles/' + n + '.png', muebles[n]);
// la chimenea y el acuario también tienen un segundo dibujo (el fuego y las burbujas se mueven)
{
  const c = muebles['chimenea'].copia(); c.elipse(17, 30, 8, 4, hex('#ff7a3a')); c.elipse(17, 28, 5, 5, hex('#ffc84a')); c.elipse(16, 27, 2, 3, hex('#fff6c0'));
  guardar(RES + 'Hogar/muebles/chimenea_1.png', c);
  const a = muebles['acuario'].copia(); a.put(14, 5, hex('#5ab0e0')); a.put(15, 3, hex('#5ab0e0')); a.put(13, 4, hex('#ffffff')); a.put(12, 2, hex('#ffffff')); a.elipse(9, 8, 3, 2, hex('#f08a3a')); a.put(6, 8, hex('#f08a3a')); a.elipse(8, 8, 1, 1, hex('#5ab0e0'));
  guardar(RES + 'Hogar/muebles/acuario_1.png', a);
}

// ================================================================ 3. ARCÓN
{
  const L = lienzo(26, 20);
  L.rect(1, 7, 24, 12, M); L.elipse(13, 7, 12, 5, MC); L.rect(1, 7, 24, 1, MO);
  L.rect(5, 5, 2, 14, hex('#7a7a86')); L.rect(19, 5, 2, 14, hex('#7a7a86')); L.rect(11, 8, 4, 5, ORO); L.put(13, 10, O);
  L.contorno();
  guardar(RES + 'Hogar/arcon.png', L);
}

// ================================================================ 4. CASA POR DENTRO (12 x 9 casillas: 3,5 de pared y 5,5 de suelo)
{
  const W = 192, H = 144, PARED = 56, L = lienzo(W, H); L.pivot = [0.5, 0.5];
  // suelo de tablas
  for (let y = PARED; y < H; y++) for (let x = 0; x < W; x++) {
    const fila = Math.floor((y - PARED) / 6), desp = (fila % 2) * 11;
    let c = (fila % 3 === 0) ? hex('#c08a58') : (fila % 3 === 1 ? hex('#b47e4e') : hex('#c89464'));
    if ((y - PARED) % 6 === 0) c = hex('#8a5a36');
    if ((x + desp) % 32 === 0) c = hex('#9a6a42');
    L.put(x, y, c);
  }
  // pared con papel de flores y zócalo (alta, para poder colgar cuadros encima de los muebles)
  for (let y = 0; y < PARED; y++) for (let x = 0; x < W; x++) L.put(x, y, (x % 12 < 6) ? hex('#e8d8b8') : hex('#dccaa6'));
  for (let y = 4; y < PARED - 12; y += 8) for (let x = (y % 16 ? 3 : 9); x < W; x += 12) { L.put(x, y, hex('#c86868')); L.put(x + 1, y, hex('#5aa84a')); }
  L.rect(0, 0, W, 3, hex('#8a5a36'));
  L.rect(0, PARED - 10, W, 10, M); for (let x = 0; x < W; x += 12) L.rect(x, PARED - 10, 1, 10, MO); L.rect(0, PARED - 10, W, 1, MC); L.rect(0, PARED - 1, W, 1, MOO);
  // ventana
  L.rect(84, 16, 24, 18, O); L.rect(85, 17, 22, 16, hex('#9ad8f0')); L.rect(95, 17, 2, 16, MC); L.rect(85, 24, 22, 2, MC); L.rect(83, 34, 26, 2, MC);
  L.put(88, 19, hex('#ffffff')); L.put(89, 20, hex('#ffffff'));
  // paredes de los lados y de abajo con el hueco de la puerta
  const pared = hex('#6a4a34');
  L.rect(0, 0, 6, H, pared); L.rect(6, 0, 1, H, O); L.rect(W - 6, 0, 6, H, pared); L.rect(W - 7, 0, 1, H, O);
  L.rect(0, H - 8, 80, 8, pared); L.rect(112, H - 8, 80, 8, pared); L.rect(0, H - 9, 80, 1, O); L.rect(112, H - 9, 80, 1, O); L.rect(80, H - 9, 1, 9, O); L.rect(111, H - 9, 1, 9, O);
  L.rect(84, H - 16, 24, 12, hex('#5a7a3a')); L.rect(86, H - 14, 20, 8, hex('#6a8a4a'));
  L.rect(7, PARED, W - 14, 2, hex('#9a6a42'));
  guardar(RES + 'Hogar/casa_interior.png', L, META_CENTRO);
}

// ================================================================ 5. MUEBLERÍA POR DENTRO (15 x 10 casillas)
{
  const W = 240, H = 160, L = lienzo(W, H); L.pivot = [0.5, 0.5];
  for (let y = 40; y < H; y++) for (let x = 0; x < W; x++) {
    const ladrillo = ((Math.floor((y - 40) / 8) % 2) * 8 + x) % 16;
    let c = ((Math.floor((y - 40) / 8) + Math.floor(x / 16)) % 2) ? hex('#a87a52') : hex('#b88a5e');
    if ((y - 40) % 8 === 0 || ladrillo === 0) c = hex('#8a5e3c');
    L.put(x, y, c);
  }
  // alfombra grande en el centro
  for (let y = 64; y < 136; y++) for (let x = 40; x < 200; x++) { const borde = y < 68 || y > 131 || x < 44 || x > 195; L.put(x, y, borde ? hex('#e8c050') : ((x + y) % 12 < 6 ? hex('#7a3a5a') : hex('#8a4a6a'))); }
  for (let y = 0; y < 40; y++) for (let x = 0; x < W; x++) L.put(x, y, (x % 10 < 5) ? hex('#b8c8e8') : hex('#a8b8dc'));
  L.rect(0, 0, W, 3, hex('#5a6a9a'));
  L.rect(0, 28, W, 12, M); for (let x = 0; x < W; x += 12) L.rect(x, 28, 1, 12, MO); L.rect(0, 28, W, 1, MC); L.rect(0, 39, W, 1, MOO);
  // cartel en la pared
  L.rect(96, 6, 48, 14, O); L.rect(97, 7, 46, 12, hex('#fff3d6'));
  const letras = { M: ['#...#', '##.##', '#.#.#', '#...#', '#...#'], U: ['#...#', '#...#', '#...#', '#...#', '.###.'], E: ['####', '#...', '###.', '#...', '####'], B: ['###.', '#..#', '###.', '#..#', '###.'], L: ['#...', '#...', '#...', '#...', '####'], S: ['.###', '#...', '.##.', '...#', '###.'] };
  let lx = 101; for (const ch of 'MUEBLES') { const g = letras[ch]; for (let j = 0; j < 5; j++) for (let i = 0; i < g[j].length; i++) if (g[j][i] === '#') L.put(lx + i, 10 + j, hex('#7a3a5a')); lx += g[0].length + 1; }
  const pared = hex('#4a4a6a');
  L.rect(0, 0, 6, H, pared); L.rect(6, 0, 1, H, O); L.rect(234, 0, 6, H, pared); L.rect(233, 0, 1, H, O);
  L.rect(0, 152, 104, 8, pared); L.rect(136, 152, 104, 8, pared); L.rect(0, 151, 104, 1, O); L.rect(136, 151, 104, 1, O); L.rect(104, 151, 1, 9, O); L.rect(135, 151, 1, 9, O);
  L.rect(108, 144, 24, 12, hex('#5a4a8a')); L.rect(110, 146, 20, 8, hex('#6a5a9a'));
  guardar(RES + 'Hogar/muebleria_interior.png', L, META_CENTRO);
}

// ================================================================ 6. MUEBLERÍA POR FUERA (a partir de la tienda)
{
  const t = leerPNG(RES + 'Tienda/tienda_exterior.png'), L = desdeImg(t); L.pivot = [0.5, 0];
  // tejado morado en vez de verde azulado
  for (let i = 0; i < L.px.length; i++) {
    const [r, g, b, a] = L.px[i]; if (a < 100) continue;
    if (i < L.w * 29 && g > r + 15 && b > r + 10 && g > 80) L.px[i] = [Math.min(255, b + 30), Math.max(0, r + 10), Math.min(255, g + 20), a]; // verde azulado -> morado
  }
  // cartel nuevo: MUEBLES
  L.rect(27, 32, 42, 13, hex('#fff3d6')); L.rect(27, 43, 42, 2, hex('#e4d2ac'));
  const letras = { M: ['#...#', '##.##', '#.#.#', '#...#', '#...#', '#...#', '#...#'], U: ['#...#', '#...#', '#...#', '#...#', '#...#', '#...#', '.###.'], E: ['####', '#...', '#...', '###.', '#...', '#...', '####'], B: ['####.', '#...#', '#...#', '####.', '#...#', '#...#', '####.'], L: ['#...', '#...', '#...', '#...', '#...', '#...', '####'], S: ['.###.', '#...#', '#....', '.###.', '....#', '#...#', '.###.'] };
  let lx = 29; for (const ch of 'MUEBLES') { const g = letras[ch]; for (let j = 0; j < 7; j++) for (let i = 0; i < g[j].length; i++) if (g[j][i] === '#') { L.put(lx + i + 1, 36 + j, hex('#c8a0c0')); L.put(lx + i, 35 + j, hex('#7a3a5a')); } lx += g[0].length + 1; }
  // escaparates: un sofá y una lámpara en vez de estanterías
  for (const x0 of [7, 61]) {
    L.rect(x0, 60, 28, 24, hex('#e8dcc8')); L.rect(x0, 78, 28, 6, hex('#c8b8a0'));
    for (let i = 0; i < 5; i++) { L.put(x0 + 2 + i, 62 + i, hex('#ffffff')); }
  }
  const pon = (img, ox, oy) => { for (let y = 0; y < img.h; y++) for (let x = 0; x < img.w; x++) { const p = img.px[y * img.w + x]; if (p[3] > 100) L.put(ox + x, oy + y, p); } };
  const mini = (img, f) => { const r = lienzo(Math.ceil(img.w * f), Math.ceil(img.h * f)); for (let y = 0; y < r.h; y++) for (let x = 0; x < r.w; x++) r.px[y * r.w + x] = img.px[Math.min(img.h - 1, Math.floor(y / f)) * img.w + Math.min(img.w - 1, Math.floor(x / f))].slice(); return r; };
  pon(mini(muebles['sofa'], 0.7), 9, 68); pon(mini(muebles['lampara'], 0.6), 28, 64);
  pon(mini(muebles['armario'], 0.6), 63, 63); pon(mini(muebles['planta'], 0.7), 79, 67);
  guardar(RES + 'Hogar/muebleria_exterior.png', L, RES + 'Tienda/tienda_exterior.png.meta');
}

// ================================================================ 7. VENDEDORA
{
  const pal = { A: [42, 28, 32], B: [122, 70, 44], b: [96, 52, 32], E: [246, 204, 164], G: [40, 30, 44], H: [240, 160, 150], J: [90, 110, 200], L: [64, 80, 160], K: [240, 236, 226], S: [200, 190, 170], N: [70, 60, 90], O: [54, 44, 72], P: [76, 52, 40], R: [200, 70, 90] };
  const g = [
    '................',
    '.....AAAAAA.....',
    '....ABBBBBBA....',
    '...ABBbBBbBBA...',
    '...ABBBBBBBBA...',
    '...ABEEEEEEBA...',
    '...ABEGEEGEBA...',
    '..ABBHEEEEHBBA..',
    '..ABBEERREEBBA..',
    '..ABBAEEEEABBA..',
    '..AbBAJJJJAbBA..',
    '..ALJJJJJJJJLA..',
    '..ALJKKKKKKJLA..',
    '..ALJKKKKKKJLA..',
    '..ALJKKSSKKJLA..',
    '..ALJKKKKKKJLA..',
    '..AEJKKKKKKJEA..',
    '...AKKKKKKKKA...',
    '....ANNONNNA....',
    '....ANNONNNA....',
    '....ANNONNNA....',
    '....APPPPPPA....',
    '.....AAAAAA.....',
    '................'
  ];
  const L = lienzo(16, 24); g.forEach((fila, y) => [...fila].forEach((c, x) => { if (c !== '.') L.put(x, y, pal[c]); }));
  guardar(RES + 'Hogar/vendedora.png', L);
}

for (const d of ['Hogar', 'Hogar/muebles']) metaCarpeta(RES + d);
// hoja de muestra para revisar
{
  const lista = Object.keys(muebles).concat([]); const Z = 3, celda = 40, cols = 8, filas = Math.ceil(lista.length / cols);
  const W = cols * celda * Z, H = filas * celda * Z, px = new Array(W * H).fill([150, 110, 80, 255]);
  lista.forEach((n, k) => { const img = muebles[n], ox = (k % cols) * celda + Math.floor((celda - img.w) / 2), oy = Math.floor(k / cols) * celda + (celda - img.h - 2); for (let y = 0; y < img.h; y++) for (let x = 0; x < img.w; x++) { const p = img.px[y * img.w + x]; if (p[3] > 100) for (let a = 0; a < Z; a++) for (let b = 0; b < Z; b++) px[((oy + y) * Z + a) * W + (ox + x) * Z + b] = p; } });
  escribirPNG(__dirname + '/muestra_muebles.png', W, H, px);
}
console.log('ok', Object.keys(muebles).length, 'muebles');
