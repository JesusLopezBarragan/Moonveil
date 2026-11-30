// Personaje por capas para el diseñador de personaje y los NPCs.
// A partir de los 9 dibujos del granjero (16x24) crea capas en blanco y gris (se tiñen en Unity con el color elegido):
//   base (contorno, cuello, cinturón, zapatos, blanco de los ojos), piel, ojos, pelo_<estilo>, arriba_<estilo>, abajo_<estilo>
// Cada capa tiene 11 dibujos: abajo_0..2, arriba_0..2, lado_0..2, sentado_0, sentado_1.
// También "cocina" los NPCs (capas ya pintadas) en Resources/NPCs/<id>/.
const fs = require('fs'), path = require('path'), crypto = require('crypto');
const { leerPNG, escribirPNG } = require('./png.js');
const P = 'C:/Users/dam2/Documents/Moonveil/';
const RES = P + 'Assets/Resources/';
const SALIDA = RES + 'Personajes/personalizado/';
const W = 16, H = 28, ARRIBA = 4; // 4 filas más arriba para moños y pelos de punta
const guid = () => crypto.randomBytes(16).toString('hex');
const META = fs.readFileSync(RES + 'Tienda/vendedor.png.meta', 'utf8'); // 16 px por unidad, pivote abajo, Point
function guardar(ruta, px) {
  fs.mkdirSync(path.dirname(ruta), { recursive: true });
  escribirPNG(ruta, W, H, px);
  fs.writeFileSync(ruta + '.meta', META.replace(/^guid: .*$/m, 'guid: ' + guid()).replace(/spriteID: \w+/, 'spriteID: ' + guid()));
}
function metaCarpeta(ruta) { if (!fs.existsSync(ruta + '.meta')) fs.writeFileSync(ruta + '.meta', `fileFormatVersion: 2\nguid: ${guid()}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n`); }

// Qué es cada color del granjero
const CLASE = {
  '42,28,32': 'contorno', '118,72,40': 'pelo2', '82,48,28': 'pelo3', '150,98,58': 'pelo1',
  '246,204,164': 'piel1', '218,168,128': 'piel2', '240,160,150': 'colorete',
  '255,255,255': 'blanco', '40,30,44': 'pupila',
  '76,146,94': 'ropa1', '54,110,70': 'ropa2', '240,236,226': 'cuello',
  '96,64,40': 'cinturon', '72,92,164': 'pantalon1', '52,66,126': 'pantalon2', '76,52,40': 'zapato'
};
const VACIO = [0, 0, 0, 0];
const gris = (v, a) => [v, v, v, a === undefined ? 255 : a];

// ------------------------------------------------------------------ leer los 9 dibujos
const DIRS = ['abajo', 'arriba', 'lado'];
const cuadros = [];
for (const d of DIRS) for (const n of [0, 1, 2]) {
  const im = leerPNG(P + 'Assets/Sprites/Personaje/jugador_' + d + '_' + n + '.png');
  const c = []; // c[y][x] = { clase, color }
  for (let y = 0; y < H; y++) { c.push([]); for (let x = 0; x < W; x++) c[y].push(null); }
  for (let y = 0; y < im.h; y++) for (let x = 0; x < im.w; x++) {
    const p = im.px[y * im.w + x]; if (p[3] < 128) continue;
    const k = p.slice(0, 3).join(','); if (!CLASE[k]) throw new Error('color desconocido ' + k);
    c[y + ARRIBA][x] = { clase: CLASE[k], color: p };
  }
  cuadros.push({ nombre: d + '_' + n, dir: d, c });
}

// ------------------------------------------------------------------ geometría de la cabeza
function info(f) {
  const es = (x, y, ...cl) => x >= 0 && y >= 0 && x < W && y < H && f.c[y][x] && cl.some(k => f.c[y][x].clase.startsWith(k));
  let filaRopa = H; for (let y = 0; y < H && filaRopa === H; y++) for (let x = 0; x < W; x++) if (es(x, y, 'ropa', 'cuello')) { filaRopa = y; break; }
  let arriba = H; for (let y = 0; y < H && arriba === H; y++) for (let x = 0; x < W; x++) if (f.c[y][x]) { arriba = y; break; }
  let filaCara = -1; for (let y = arriba; y < filaRopa && filaCara < 0; y++) for (let x = 0; x < W; x++) if (es(x, y, 'piel')) { filaCara = y; break; }
  // columnas de la cabeza (borde izquierdo y derecho) en la fila de la cara
  const fila = filaCara >= 0 ? filaCara : arriba + 4;
  let izq = W, der = -1; for (let x = 0; x < W; x++) if (f.c[fila][x]) { izq = Math.min(izq, x); der = Math.max(der, x); }
  const pelo = new Set(); for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) if (es(x, y, 'pelo')) pelo.add(x + ',' + y);
  return { es, filaRopa, arriba, filaCara, izq, der, centro: (izq + der) / 2, pelo, abajoCabeza: filaRopa - 1 };
}

// ------------------------------------------------------------------ peinados
// Cada peinado devuelve un Map "x,y" -> gris (255 claro ... 150 oscuro). Los píxeles nuevos fuera del cuerpo llevan contorno.
const PEINADOS = ['corto', 'rapado', 'calvo', 'flequillo', 'media', 'largo', 'coleta', 'mono', 'punta', 'rizado'];
function peinado(estilo, f) {
  const g = info(f), m = new Map();
  const tono = { pelo1: 255, pelo2: 215, pelo3: 170 };
  const original = () => { for (const k of g.pelo) { const [x, y] = k.split(',').map(Number); m.set(k, tono[f.c[y][x].clase]); } };
  const poner = (x, y, v) => { if (x >= 0 && y >= 0 && x < W && y < H && !g.es(x, y, 'blanco', 'pupila')) m.set(x + ',' + y, v); };
  const lado = f.dir === 'lado', espalda = f.dir === 'arriba', frente = f.dir === 'abajo';
  const cx = Math.round(g.centro);
  switch (estilo) {
    case 'corto': original(); break;
    case 'calvo': break;
    case 'rapado': for (const k of g.pelo) { const [x, y] = k.split(',').map(Number); if (y <= g.arriba + 2) m.set(k, 200); } break;
    case 'flequillo':
      original();
      if (frente) for (let x = g.izq + 1; x < g.der; x++) if (g.es(x, g.filaCara, 'piel')) poner(x, g.filaCara, 230);
      if (lado) for (let x = g.izq + 1; x < g.izq + 5; x++) if (g.es(x, g.filaCara, 'piel')) poner(x, g.filaCara, 230);
      break;
    case 'media':
      original();
      if (frente) for (let y = g.filaCara; y <= g.abajoCabeza + 1; y++) { poner(g.izq + 1, y, 200); poner(g.der - 1, y, 200); }
      if (espalda) for (let x = g.izq + 1; x < g.der; x++) poner(x, g.abajoCabeza + 1, 185);
      if (lado) for (let y = g.filaCara; y <= g.abajoCabeza + 1; y++) for (let x = g.der - 3; x < g.der; x++) poner(x, y, 200);
      break;
    case 'largo':
      original();
      if (frente) for (let y = g.filaCara; y <= g.abajoCabeza + 5; y++) { poner(g.izq + 1, y, 205); poner(g.der - 1, y, 205); if (y > g.abajoCabeza) { poner(g.izq, y, 185); poner(g.der, y, 185); } }
      if (espalda) for (let y = g.abajoCabeza - 1; y <= g.abajoCabeza + 5; y++) for (let x = g.izq + 1; x < g.der; x++) poner(x, y, (x + y) % 3 ? 210 : 180);
      if (lado) for (let y = g.filaCara; y <= g.abajoCabeza + 5; y++) for (let x = g.der - 3; x <= g.der - (y > g.abajoCabeza ? 0 : 1); x++) poner(x, y, (y % 3) ? 210 : 180);
      break;
    case 'coleta':
      original();
      if (espalda) { for (let y = g.abajoCabeza - 1; y <= g.abajoCabeza + 5; y++) { poner(cx - 1, y, 210); poner(cx, y, 185); } poner(cx - 1, g.abajoCabeza, 90); poner(cx, g.abajoCabeza, 90); }
      if (lado) { const y0 = g.arriba + 5; for (let x = g.der; x <= g.der + 2; x++) poner(x, y0, 210); for (let y = y0; y <= y0 + 5; y++) { poner(g.der + 2, y, 210); poner(g.der + 1, y + 1, 185); } poner(g.der, y0, 90); }
      if (frente) { poner(g.izq, g.filaCara + 1, 200); poner(g.der, g.filaCara + 1, 200); }
      break;
    case 'mono': {
      original();
      // un moño redondo encima de la cabeza con una goma oscura que lo separa del pelo
      const bx = lado ? cx + 2 : cx, by = g.arriba - 2;
      for (let y = by - 2; y <= by + 2; y++) for (let x = bx - 2; x <= bx + 2; x++) if ((x - bx + 0.5) ** 2 + (y - by + 0.5) ** 2 <= 4.6) poner(x, y, (x + y < bx + by) ? 245 : 195);
      for (let x = bx - 1; x <= bx; x++) poner(x, g.arriba, 90);
      break;
    }
    case 'punta':
      original();
      for (const x0 of [g.izq + 2, cx, g.der - 2]) for (let k = 1; k <= 3; k++) for (let x = x0 - (3 - k) + 1; x <= x0 + (3 - k) - 1; x++) poner(x, g.arriba - k + 1, k === 3 ? 255 : 215);
      break;
    case 'rizado': {
      original();
      const base = [...g.pelo].map(k => k.split(',').map(Number));
      for (const [x, y] of base) for (let dy = -2; dy <= 1; dy++) for (let dx = -2; dx <= 2; dx++) {
        const xx = x + dx, yy = y + dy;
        if (dx * dx + dy * dy > 4.5) continue;
        if (g.es(xx, yy, 'piel', 'blanco', 'pupila', 'colorete')) continue; // no tapar la cara
        if (yy >= g.filaRopa) continue;
        poner(xx, yy, ((xx + yy) % 3 === 0) ? 255 : ((xx * 2 + yy) % 4 === 0 ? 165 : 215));
      }
      break;
    }
  }
  return m;
}

// ------------------------------------------------------------------ ropa
const ARRIBAS = ['lisa', 'rayas', 'cuadros', 'estrella'];
const ABAJOS = ['largo', 'corto', 'peto'];
const ESTRELLA = ['..#..', '.###.', '#####', '.#.#.'];
function ropaArriba(estilo, f) {
  const g = info(f), m = new Map();
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    if (!g.es(x, y, 'ropa')) continue;
    let v = f.c[y][x].clase === 'ropa1' ? 235 : 180;
    if (estilo === 'rayas' && y % 2 === 0) v = Math.round(v * 0.72);
    if (estilo === 'cuadros' && ((Math.floor(x / 2) + Math.floor(y / 2)) % 2 === 0)) v = Math.round(v * 0.75);
    m.set(x + ',' + y, v);
  }
  if (estilo === 'estrella' && f.dir === 'abajo') {
    const cx = Math.round(g.centro) - 2, cy = g.filaRopa + 1;
    ESTRELLA.forEach((fila, j) => [...fila].forEach((c, i) => { if (c === '#' && m.has((cx + i) + ',' + (cy + j))) m.set((cx + i) + ',' + (cy + j), 140); }));
  }
  return m;
}
function ropaAbajo(estilo, f) {
  const g = info(f), m = new Map();
  let primeraPierna = H; for (let y = 0; y < H && primeraPierna === H; y++) for (let x = 0; x < W; x++) if (g.es(x, y, 'pantalon')) { primeraPierna = y; break; }
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    if (!g.es(x, y, 'pantalon')) continue;
    if (estilo === 'corto' && y > primeraPierna) continue; // las piernas se ven (la piel está debajo)
    m.set(x + ',' + y, f.c[y][x].clase === 'pantalon1' ? 230 : 180);
  }
  if (estilo === 'peto') {
    // peto: un babero en el pecho y dos tirantes por encima de la camiseta
    const cx = Math.round(g.centro);
    const filasTorso = []; for (let y = g.filaRopa; y < primeraPierna; y++) filasTorso.push(y);
    for (const y of filasTorso) for (let x = 0; x < W; x++) {
      if (!g.es(x, y, 'ropa', 'cinturon', 'cuello')) continue;
      const tirante = (f.dir === 'lado') ? x === cx : (x === g.izq + 2 || x === g.der - 2);
      const babero = f.dir === 'abajo' && y >= filasTorso[filasTorso.length - 1] - 3 && Math.abs(x - cx + 0.5) <= 2.5;
      if (tirante || babero || g.es(x, y, 'cinturon')) m.set(x + ',' + y, babero ? 215 : 190);
    }
  }
  return m;
}

// ------------------------------------------------------------------ montar las capas de un dibujo
function capas(f) {
  const base = [], piel = [], ojos = [];
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    const i = y * W + x, p = f.c[y][x];
    base[i] = VACIO; piel[i] = VACIO; ojos[i] = VACIO;
    if (!p) continue;
    const c = p.clase;
    if (['contorno', 'blanco', 'cuello', 'cinturon', 'zapato'].includes(c)) base[i] = p.color.slice();
    else if (c === 'pupila') { ojos[i] = gris(255); base[i] = gris(40); }
    else if (c.startsWith('piel') || c === 'colorete') piel[i] = gris(c === 'piel2' ? 228 : (c === 'colorete' ? 238 : 255));
    // debajo del pelo, de la ropa y del pantalón también hay piel (para peinados cortos, calvos y pantalón corto)
    if (c.startsWith('pelo')) piel[i] = gris(245);
    if (c.startsWith('pantalon')) piel[i] = gris(240);
  }
  return { base, piel, ojos };
}
function mapaAPx(m, f, conContorno) {
  const px = new Array(W * H).fill(VACIO);
  for (const [k, v] of m) { const [x, y] = k.split(',').map(Number); px[y * W + x] = gris(v); }
  if (conContorno) {
    // contorno alrededor de lo que se sale del cuerpo (moños, coletas, pelo largo...)
    for (const [k] of m) {
      const [x, y] = k.split(',').map(Number);
      for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) {
        const xx = x + dx, yy = y + dy;
        if (xx < 0 || yy < 0 || xx >= W || yy >= H) continue;
        if (!f.c[yy][xx] && !m.has(xx + ',' + yy) && px[yy * W + xx][3] === 0) px[yy * W + xx] = gris(70);
      }
    }
  }
  return px;
}

// ------------------------------------------------------------------ sentado (a partir de abajo_0)
const abajo0 = cuadros[0];
let y0 = H, y1 = 0; for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) if (abajo0.c[y][x]) { y0 = Math.min(y0, y); y1 = Math.max(y1, y); }
function sentar(px, parte) {
  const alto = y1 - y0 + 1, inicio = y0 + Math.round(alto * 0.72), quitar = Math.max(1, Math.round(alto * 0.15 * parte));
  const r = new Array(W * H).fill(VACIO); let destino = H - 1;
  for (let y = H - 1; y >= 0; y--) { if (y >= inicio && y < inicio + quitar) continue; for (let x = 0; x < W; x++) r[destino * W + x] = px[y * W + x]; destino--; }
  return r;
}

// ------------------------------------------------------------------ generar todo
const capasGeneradas = {}; // nombreCapa -> { cuadro -> px }
const anotar = (capa, cuadro, px) => { (capasGeneradas[capa] = capasGeneradas[capa] || {})[cuadro] = px; };
for (const f of cuadros) {
  const c = capas(f);
  anotar('base', f.nombre, c.base); anotar('piel', f.nombre, c.piel); anotar('ojos', f.nombre, c.ojos);
  for (const e of PEINADOS) anotar('pelo_' + e, f.nombre, mapaAPx(peinado(e, f), f, true));
  for (const e of ARRIBAS) anotar('arriba_' + e, f.nombre, mapaAPx(ropaArriba(e, f), f, false));
  for (const e of ABAJOS) anotar('abajo_' + e, f.nombre, mapaAPx(ropaAbajo(e, f), f, false));
}
for (const capa in capasGeneradas) {
  capasGeneradas[capa]['sentado_0'] = sentar(capasGeneradas[capa]['abajo_0'], 0.5);
  capasGeneradas[capa]['sentado_1'] = sentar(capasGeneradas[capa]['abajo_0'], 1);
}
fs.mkdirSync(SALIDA, { recursive: true }); metaCarpeta(RES + 'Personajes/personalizado');
for (const capa in capasGeneradas) {
  const carpeta = capa === 'base' ? SALIDA : SALIDA + capa + '/';
  if (capa !== 'base') { fs.mkdirSync(carpeta, { recursive: true }); metaCarpeta(carpeta.slice(0, -1)); }
  for (const cuadro in capasGeneradas[capa]) guardar(carpeta + cuadro + '.png', capasGeneradas[capa][cuadro]);
}

// ------------------------------------------------------------------ pintar un personaje con sus colores (NPCs y vistas)
const COLORES = {
  pelo: { castano: [118, 72, 40], negro: [44, 36, 40], rubio: [232, 190, 90], pelirrojo: [196, 90, 46], blanco: [232, 232, 238], rosa: [240, 130, 180], azul: [90, 120, 220], verde: [90, 170, 100] },
  ojos: { marron: [90, 56, 30], azul: [60, 110, 220], verde: [60, 150, 80], gris: [120, 120, 135], violeta: [150, 80, 200], ambar: [220, 150, 40] },
  piel: { muyclara: [255, 228, 205], clara: [246, 204, 164], media: [222, 172, 124], morena: [178, 122, 82], oscura: [122, 80, 54] },
  ropa: { verde: [76, 146, 94], rojo: [200, 70, 64], azul: [70, 110, 200], amarillo: [230, 190, 60], morado: [140, 90, 190], blanco: [238, 238, 238], negro: [64, 64, 74], naranja: [230, 130, 50] },
  pantalon: { vaquero: [72, 92, 164], marron: [120, 84, 52], negro: [52, 52, 62], gris: [130, 130, 140], oliva: [100, 110, 60], rojo: [160, 60, 60] }
};
function pintar(d, cuadro) {
  const t = (px, c) => px.map(p => p[3] ? [Math.round(p[0] * c[0] / 255), Math.round(p[1] * c[1] / 255), Math.round(p[2] * c[2] / 255), p[3]] : p);
  const orden = [['piel', COLORES.piel[d.piel]], ['ojos', COLORES.ojos[d.ojos]]];
  const pantalon = ['abajo_' + d.abajo, COLORES.pantalon[d.colorAbajo]], camiseta = ['arriba_' + d.arriba, COLORES.ropa[d.colorArriba]];
  if (d.abajo === 'peto') orden.push(camiseta, pantalon); else orden.push(pantalon, camiseta);
  orden.push(['pelo_' + d.pelo, COLORES.pelo[d.colorPelo]]);
  const r = capasGeneradas['base'][cuadro].map(p => p.slice());
  for (const [capa, c] of orden) t(capasGeneradas[capa][cuadro], c).forEach((p, i) => { if (p[3]) r[i] = p; });
  return r;
}
const NPCS = {
  lucia: { pelo: 'largo', colorPelo: 'rubio', ojos: 'azul', piel: 'clara', arriba: 'rayas', colorArriba: 'rojo', abajo: 'corto', colorAbajo: 'vaquero' },
  mateo: { pelo: 'punta', colorPelo: 'negro', ojos: 'marron', piel: 'morena', arriba: 'cuadros', colorArriba: 'azul', abajo: 'largo', colorAbajo: 'marron' },
  carmen: { pelo: 'mono', colorPelo: 'blanco', ojos: 'gris', piel: 'muyclara', arriba: 'lisa', colorArriba: 'morado', abajo: 'largo', colorAbajo: 'negro' },
  pablo: { pelo: 'rizado', colorPelo: 'pelirrojo', ojos: 'verde', piel: 'clara', arriba: 'lisa', colorArriba: 'amarillo', abajo: 'peto', colorAbajo: 'vaquero' },
  sofia: { pelo: 'coleta', colorPelo: 'rosa', ojos: 'violeta', piel: 'oscura', arriba: 'estrella', colorArriba: 'blanco', abajo: 'corto', colorAbajo: 'negro' },
  ramon: { pelo: 'calvo', colorPelo: 'castano', ojos: 'marron', piel: 'media', arriba: 'lisa', colorArriba: 'verde', abajo: 'peto', colorAbajo: 'marron' },
  leo: { pelo: 'flequillo', colorPelo: 'castano', ojos: 'ambar', piel: 'media', arriba: 'rayas', colorArriba: 'naranja', abajo: 'largo', colorAbajo: 'gris' }
};
fs.mkdirSync(RES + 'NPCs', { recursive: true }); metaCarpeta(RES + 'NPCs');
for (const id in NPCS) {
  fs.mkdirSync(RES + 'NPCs/' + id, { recursive: true }); metaCarpeta(RES + 'NPCs/' + id);
  for (const f of cuadros) guardar(RES + 'NPCs/' + id + '/' + f.nombre + '.png', pintar(NPCS[id], f.nombre));
}

// ------------------------------------------------------------------ hoja de revisión: los 10 peinados en las 3 direcciones + los NPCs
{
  const muestra = { pelo: 'corto', colorPelo: 'castano', ojos: 'azul', piel: 'clara', arriba: 'lisa', colorArriba: 'verde', abajo: 'largo', colorAbajo: 'vaquero' };
  const filas = [];
  for (const e of PEINADOS) filas.push(['abajo_0', 'lado_0', 'arriba_0'].map(c => pintar({ ...muestra, pelo: e, colorPelo: ['castano', 'negro', 'rubio', 'pelirrojo', 'rosa', 'azul', 'verde', 'blanco', 'castano', 'negro'][PEINADOS.indexOf(e)] }, c)));
  const ropa = []; for (const a of ARRIBAS) for (const b of ABAJOS) ropa.push(pintar({ ...muestra, arriba: a, abajo: b, colorArriba: 'rojo', colorAbajo: 'vaquero' }, 'abajo_0'));
  const npcs = Object.keys(NPCS).map(id => [pintar(NPCS[id], 'abajo_1'), pintar(NPCS[id], 'lado_1')]);
  const Z = 4, CW = W * Z + 8, CH = H * Z + 8;
  const ancho = Math.max(PEINADOS.length, ropa.length, npcs.length * 2) * CW, alto = CH * 5;
  const img = new Array(ancho * alto).fill([92, 150, 80, 255]);
  const pon = (px, ox, oy) => { for (let y = 0; y < H * Z; y++) for (let x = 0; x < W * Z; x++) { const p = px[Math.floor(y / Z) * W + Math.floor(x / Z)]; if (p[3]) img[(oy + y) * ancho + ox + x] = p; } };
  filas.forEach((tres, k) => tres.forEach((px, j) => pon(px, k * CW + 4, j * CH + 4)));
  ropa.forEach((px, k) => pon(px, k * CW + 4, 3 * CH + 4));
  npcs.forEach(([a, b], k) => { pon(a, k * 2 * CW + 4, 4 * CH + 4); pon(b, (k * 2 + 1) * CW + 4, 4 * CH + 4); });
  escribirPNG(__dirname + '/muestra_personajes.png', ancho, alto, img);
}
console.log('ok', Object.keys(capasGeneradas).length, 'capas,', Object.keys(NPCS).length, 'NPCs');
module.exports = { COLORES };
