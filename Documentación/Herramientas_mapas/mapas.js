// Genera los 4 mapas temáticos (nieve, montaña, bosque, otoño) a partir del mapa Granja:
//  - tiles y dibujos de decoración recoloreados -> Assets/Resources/Mapas/<carpeta>/tiles|objetos
//  - lista de decoración extra -> Assets/Resources/Mapas/<carpeta>/extras.json
//  - miniatura para el menú -> Assets/Resources/Menu/mapa_<carpeta>.png
// Uso: node mapas.js [vista]   (con "vista" guarda también los mapas completos en el scratchpad)
const fs = require('fs'), path = require('path'), crypto = require('crypto');
const { leerPNG, escribirPNG } = require('./png.js');
const { dibujosFiesta } = require('./fiesta.js');
const P = 'C:/Users/dam2/Documents/Moonveil/';
const RES = P + 'Assets/Resources/';
const VISTA = process.argv[2] === 'vista';
const ANCHO = 96; // ancho del mapa en casillas (el eje del espejo es x = 48)

// ---------------------------------------------------------------- utilidades
const guidNuevo = () => crypto.randomBytes(16).toString('hex');
function guardarPNG(ruta, w, h, px, metaOrigen) {
  fs.mkdirSync(path.dirname(ruta), { recursive: true });
  escribirPNG(ruta, w, h, px);
  let meta = fs.readFileSync(metaOrigen, 'utf8').replace(/^guid: .*$/m, 'guid: ' + guidNuevo()).replace(/spriteID: \w+/, 'spriteID: ' + guidNuevo());
  fs.writeFileSync(ruta + '.meta', meta);
}
function metaCarpeta(ruta) {
  if (!fs.existsSync(ruta + '.meta')) fs.writeFileSync(ruta + '.meta', `fileFormatVersion: 2\nguid: ${guidNuevo()}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n`);
}
function rgb2hsv([r, g, b]) {
  r /= 255; g /= 255; b /= 255; const mx = Math.max(r, g, b), mn = Math.min(r, g, b), d = mx - mn;
  let h = 0; if (d) { if (mx === r) h = ((g - b) / d) % 6; else if (mx === g) h = (b - r) / d + 2; else h = (r - g) / d + 4; h *= 60; if (h < 0) h += 360; }
  return [h, mx ? d / mx : 0, mx];
}
function hsv2rgb(h, s, v) {
  h = ((h % 360) + 360) % 360; s = Math.max(0, Math.min(1, s)); v = Math.max(0, Math.min(1, v));
  const c = v * s, x = c * (1 - Math.abs((h / 60) % 2 - 1)), m = v - c; let r = 0, g = 0, b = 0;
  if (h < 60) [r, g, b] = [c, x, 0]; else if (h < 120) [r, g, b] = [x, c, 0]; else if (h < 180) [r, g, b] = [0, c, x]; else if (h < 240) [r, g, b] = [0, x, c]; else if (h < 300) [r, g, b] = [x, 0, c]; else [r, g, b] = [c, 0, x];
  return [Math.round((r + m) * 255), Math.round((g + m) * 255), Math.round((b + m) * 255)];
}
function clase([h, s, v]) {
  if (s > 0.18 && h >= 55 && h <= 170 && v > 0.12) return 'verde';
  if (s > 0.22 && h > 170 && h <= 255 && v > 0.15) return 'azul';
  if (s > 0.22 && h >= 12 && h < 55 && v > 0.15 && v < 0.9) return 'marron';
  return 'otro';
}
let semilla = 1;
const rnd = () => (semilla = (semilla * 1103515245 + 12345) & 0x7fffffff) / 0x7fffffff;

// ---------------------------------------------------------------- temas
// Cada tema dice cómo cambia cada tipo de color (verde, azul, marrón) en el suelo y en la decoración.
const TEMAS = [
  {
    carpeta: 'nieve', espejo: true, nieve: true, cambiar: { arbol_roble: 'pino', arbol_frutal_manzana: 'pino' },
    suelo: { verde: ([h, s, v]) => hsv2rgb(212, 0.07 + s * 0.06, 0.82 + v * 0.18), azul: ([h, s, v]) => hsv2rgb(192, 0.28, 0.72 + v * 0.28), marron: ([h, s, v]) => hsv2rgb(h - 5, s * 0.45, v * 0.82) },
    deco: { verde: ([h, s, v]) => hsv2rgb(168, s * 0.65, v * 0.62), azul: ([h, s, v]) => hsv2rgb(192, 0.3, 0.75 + v * 0.25) }
  },
  {
    carpeta: 'montana', espejo: false, cambiar: { arbol_roble: 'pino', arbol_frutal_manzana: 'pino', arbusto: 'roca' },
    suelo: { verde: ([h, s, v]) => hsv2rgb(62 + (h - 100) * 0.2, s * 0.42, v * 0.8), azul: ([h, s, v]) => hsv2rgb(200, s, v * 0.82), marron: ([h, s, v]) => hsv2rgb(h, s * 0.22, v * 0.92) },
    deco: { verde: ([h, s, v]) => hsv2rgb(150, s * 0.6, v * 0.7) }
  },
  {
    carpeta: 'bosque', espejo: false,
    suelo: { verde: ([h, s, v]) => hsv2rgb(128, Math.min(1, s * 1.1), v * 0.7), azul: ([h, s, v]) => hsv2rgb(172, s * 0.8, v * 0.72), marron: ([h, s, v]) => hsv2rgb(h - 4, s, v * 0.78) },
    deco: { verde: ([h, s, v]) => hsv2rgb(136, Math.min(1, s * 1.05), v * 0.74) }
  },
  {
    carpeta: 'otono', espejo: true,
    suelo: { verde: ([h, s, v]) => hsv2rgb(40 + (h - 100) * 0.25, Math.min(1, s * 0.95 + 0.1), v * 0.95), azul: ([h, s, v]) => hsv2rgb(206, s * 0.75, v * 0.9), marron: ([h, s, v]) => hsv2rgb(h - 8, Math.min(1, s * 1.1), v * 0.92) },
    // cada árbol con su color de otoño (el pino se queda verde porque es de hoja perenne)
    deco: { verde: ([h, s, v], nombre) => { const t = { arbol_arce: 4, arbol_roble: 26, arbusto: 30, arbusto_bayas: 18, arbol_frutal_manzana: 45, hierba_alta: 38, setas: 30 }[nombre]; return t === undefined ? hsv2rgb(h - 10, s * 0.8, v * 0.85) : hsv2rgb(t + (h - 110) * 0.25, Math.min(1, s * 1.05 + 0.1), v * 0.98); } }
  }
];

function recolorear(img, cambios, nombre) {
  const px = img.px.map(p => {
    if (p[3] < 10) return p;
    const hsv = rgb2hsv(p), c = clase(hsv), f = cambios[c];
    return f ? [...f(hsv, nombre), p[3]] : p;
  });
  return { ...img, px };
}
// Pone nieve encima de las copas y tejados: los píxeles que tienen el borde (o nada) justo encima
function nevar(img) {
  const { w, h } = img, px = img.px.slice(), opaco = (x, y) => x >= 0 && y >= 0 && x < w && y < h && img.px[y * w + x][3] > 100;
  const oscuro = (x, y) => opaco(x, y) && rgb2hsv(img.px[y * w + x])[2] < 0.24;
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
    if (!opaco(x, y) || oscuro(x, y)) continue;
    const borde = !opaco(x, y - 1) || !opaco(x, y - 2) || !opaco(x, y - 3);
    if (borde) {
      px[y * w + x] = [238, 244, 255, 255];
      if (opaco(x, y + 1) && !oscuro(x, y + 1) && clase(rgb2hsv(img.px[(y + 1) * w + x])) !== 'otro') px[(y + 1) * w + x] = [206, 220, 238, 255];
    }
  }
  return { ...img, px };
}

// ---------------------------------------------------------------- leer la escena
const guids = {};
(function rec(d) { for (const f of fs.readdirSync(d)) { const p = path.join(d, f); if (fs.statSync(p).isDirectory()) rec(p); else if (f.endsWith('.meta')) { const m = fs.readFileSync(p, 'utf8').match(/^guid: (\w+)/m); if (m) guids[m[1]] = p.slice(0, -5).replace(/\\/g, '/'); } } })(P + 'Assets');
const escena = fs.readFileSync(P + 'Assets/Scenes/Granja.unity', 'utf8').split(/\r?\n--- /);
const nombresGO = {};
for (const d of escena) { const m = d.match(/^!u!1 &(\d+)[\s\S]*?m_Name: (.*)/); if (m) nombresGO[m[1]] = m[2].trim(); }
const capas = {}; // nombre del tilemap -> Map "x,y" -> nombre del tile
for (const d of escena) {
  if (!/^!u!1839735485/.test(d)) continue;
  const go = d.match(/m_GameObject: \{fileID: (\d+)\}/)[1], nombre = nombresGO[go];
  const assets = []; for (const m of d.split('m_TileAssetArray:')[1].split('m_TileSpriteArray:')[0].matchAll(/m_Data: \{fileID: (-?\d+)(?:, guid: (\w+))?/g)) assets.push(m[2]);
  const mapa = new Map();
  for (const m of d.split('m_Tiles:')[1].split('m_AnimatedTiles:')[0].matchAll(/first: \{x: (-?\d+), y: (-?\d+), z: -?\d+\}\s+second:\s+serializedVersion: \d+\s+m_TileIndex: (\d+)/g)) {
    const g = assets[+m[3]]; if (g && guids[g]) mapa.set(m[1] + ',' + m[2], path.basename(guids[g], '.asset'));
  }
  capas[nombre] = mapa;
}
const objetos = []; // {tipo, x, y, sprite (ruta png)}
for (const d of escena) {
  if (!d.startsWith('!u!1001')) continue;
  const g = (d.match(/m_SourcePrefab: \{fileID: \d+, guid: (\w+)/) || [])[1];
  const x = +(d.match(/propertyPath: m_LocalPosition.x\s+value: ([-\d.e]+)/) || [])[1], y = +(d.match(/propertyPath: m_LocalPosition.y\s+value: ([-\d.e]+)/) || [])[1];
  if (!g || !guids[g] || isNaN(x)) continue;
  const pf = fs.readFileSync(guids[g], 'utf8').match(/m_Sprite: \{fileID: \d+, guid: (\w+)/);
  if (!pf || !guids[pf[1]]) continue;
  objetos.push({ tipo: path.basename(guids[g], '.prefab'), x, y, sprite: guids[pf[1]] });
}
console.log('capas:', Object.keys(capas).map(k => k + '=' + capas[k].size).join(' '), '| objetos:', objetos.length);

const cacheImg = {};
function img(ruta) {
  if (cacheImg[ruta]) return cacheImg[ruta];
  const i = leerPNG(ruta), meta = fs.readFileSync(ruta + '.meta', 'utf8');
  const al = +meta.match(/\n  alignment: (\d+)/)[1], pv = meta.match(/\n  spritePivot: \{x: ([\d.]+), y: ([\d.]+)\}/);
  let px = 0.5, py = 0.5; if (al === 7) py = 0; if (al === 9) { px = +pv[1]; py = +pv[2]; }
  i.pivot = [px, py]; i.ruta = ruta; i.nombre = path.basename(ruta, '.png');
  return cacheImg[ruta] = i;
}
const espejoNombre = n => n.replace(/izquierda|derecha/g, m => m === 'izquierda' ? 'derecha' : 'izquierda');

// Zonas donde no se pone decoración extra (coordenadas del mapa original)
const ZONAS = [
  [33, 36.6, 39.9, 43.6],  // tienda
  [43, 64, 51, 71],        // mina
  [56.2, 55.4, 62.8, 62.6], // mueblería
  [5, 5, 34.5, 30],        // granja vallada con el huerto
  [11, 40.5, 17, 46.5]     // casa del jugador y donde empieza
];
const ARBOLES = ['Pino', 'Roble', 'Arce', 'Manzano'];

// ---------------------------------------------------------------- generar cada mapa
const listaTiles = fs.readdirSync(P + 'Assets/Sprites/Tiles').filter(f => f.endsWith('.png'));
const listaObjetos = fs.readdirSync(P + 'Assets/Sprites/Objetos').filter(f => f.endsWith('.png')).map(f => P + 'Assets/Sprites/Objetos/' + f)
  .concat([RES + 'Tienda/tienda_exterior.png', RES + 'Mina/mina_entrada.png', RES + 'Hogar/muebleria_exterior.png']);
fs.mkdirSync(RES + 'Mapas', { recursive: true }); metaCarpeta(RES + 'Mapas');
fs.mkdirSync(RES + 'Menu', { recursive: true }); metaCarpeta(RES + 'Menu');

const EXTRAS = {
  nieve: [['Pino', 95], ['RocaGrande', 18], ['Roca', 16], ['Tocon', 10]],
  montana: [['Roca', 55], ['RocaGrande', 40], ['Pino', 45], ['Tocon', 12]],
  bosque: [['Roble', 70], ['Pino', 55], ['Arce', 30], ['Arbusto', 25], ['Setas', 20]],
  otono: [['Arce', 55], ['Roble', 30], ['Manzano', 12], ['Calabaza', 16], ['Fardo', 8], ['Setas', 14]]
};

for (const tema of TEMAS) {
  semilla = 7 + tema.carpeta.length * 31;
  const base = RES + 'Mapas/' + tema.carpeta;
  for (const sub of ['', '/tiles', '/objetos']) { fs.mkdirSync(base + sub, { recursive: true }); metaCarpeta(base + sub); }

  // 1. Tiles recoloreados
  const tilesTema = {};
  for (const f of listaTiles) {
    const o = img(P + 'Assets/Sprites/Tiles/' + f), r = recolorear(o, tema.suelo, o.nombre);
    tilesTema[o.nombre] = { ...r, pivot: [0, 0] };
    guardarPNG(base + '/tiles/' + f, o.w, o.h, r.px, o.ruta + '.meta');
  }
  // 2. Decoración recoloreada (y nevada)
  const objTema = {};
  for (const ruta of listaObjetos) {
    const o = img(ruta), nombreOrigen = (tema.cambiar || {})[o.nombre];
    const origen = nombreOrigen ? img(P + 'Assets/Sprites/Objetos/' + nombreOrigen + '.png') : o;
    let r = recolorear(tema.nieve ? nevar(origen) : origen, tema.deco, origen.nombre);
    objTema[ruta] = { ...r, pivot: o.pivot };
    guardarPNG(base + '/objetos/' + path.basename(ruta), r.w, r.h, r.px, ruta + '.meta');
  }

  // 2b. Dibujos de fiesta (Navidad, Halloween...) y adornos para los edificios
  const edificios = {};
  for (const ruta of listaObjetos) { const n = path.basename(ruta, '.png'); if (['casa', 'casa_azul', 'casa_verde', 'granero', 'tienda_exterior', 'muebleria_exterior'].includes(n)) edificios[n] = objTema[ruta]; }
  const dibFiesta = dibujosFiesta(tema.carpeta, edificios, img(P + 'Assets/Sprites/Objetos/pino.png'));
  fs.mkdirSync(base + '/fiesta', { recursive: true }); metaCarpeta(base + '/fiesta');
  for (const n in dibFiesta) {
    const d = dibFiesta[n];
    const metaBase = d.pivot[1] === 0 ? RES + 'Tienda/vendedor.png' : RES + 'Objetos/madera.png';
    guardarPNG(base + '/fiesta/' + n + '.png', d.w, d.h, d.px, metaBase + '.meta');
  }
  const fiestaImg = n => dibFiesta[n] || dibFiesta[n + '_0'];

  // 3. Mapa final: tiles y objetos (con espejo si toca)
  const X = x => tema.espejo ? ANCHO - x : x;
  const capasT = {};
  for (const nombre in capas) {
    const m = new Map();
    for (const [k, t] of capas[nombre]) { const [x, y] = k.split(',').map(Number); m.set((tema.espejo ? ANCHO - 1 - x : x) + ',' + y, tema.espejo ? espejoNombre(t) : t); }
    capasT[nombre] = m;
  }
  const zonas = ZONAS.map(([a, b, c, d]) => [Math.min(X(a), X(c)), b, Math.max(X(a), X(c)), d]);
  const enZona = (x, y, margen) => zonas.some(([a, b, c, d]) => x > a - margen && x < c + margen && y > b - margen && y < d + margen);
  let objs = objetos.map(o => ({ ...o, x: X(o.x) }));
  // lo que borra LimpiarZona al montar la tienda y la mina
  objs = objs.filter(o => !zonas.slice(0, 3).some(([a, b, c, d]) => o.x > a && o.x < c && o.y > b && o.y < d));

  // 4. Decoración extra: casillas de césped libres (también las 8 de alrededor)
  const suelo = capasT['Suelo'], agua = capasT['Agua'] || new Map();
  const esCesped = (cx, cy) => { const t = suelo.get(cx + ',' + cy); return t && t.startsWith('cesped') && !agua.has(cx + ',' + cy); };
  const huecos = (o) => {
    const i = img(o.sprite), w = i.w / 16, h = i.h / 16;
    if (ARBOLES.includes(o.tipo) || ['Arbusto', 'ArbustoBayas', 'Tocon', 'Roca', 'HierbaAlta', 'Setas', 'Calabaza', 'Fardo'].includes(o.tipo) || o.tipo.startsWith('Flores')) return [o.x - 0.9, o.y - 0.4, o.x + 0.9, o.y + 0.9];
    return [o.x - w * i.pivot[0] - 0.3, o.y - h * i.pivot[1] - 0.4, o.x + w * (1 - i.pivot[0]) + 0.3, o.y + h * (1 - i.pivot[1]) + 0.2];
  };
  const PEQUENAS = ['HierbaAlta', 'Setas', 'FloresAmarillas', 'FloresAzules', 'FloresBlancas', 'FloresRojas'];
  let ocupado = objs.filter(o => !PEQUENAS.includes(o.tipo)).map(huecos);
  const nuevos = [];
  const candidatas = [];
  for (let cy = 2; cy < 69; cy++) for (let cx = 2; cx < 94; cx++) {
    let ok = true; for (let dy = -1; dy <= 1 && ok; dy++) for (let dx = -1; dx <= 1 && ok; dx++) if (!esCesped(cx + dx, cy + dy)) ok = false;
    if (ok && !enZona(cx + 0.5, cy + 0.5, 1)) candidatas.push([cx, cy]);
  }
  // En otoño se reserva antes el sitio del cementerio de Halloween (5 x 3 casillas libres)
  let cementerio = null;
  if (tema.carpeta === 'otono') {
    const libres = new Set(candidatas.map(([x, y]) => x + ',' + y));
    const libreCaja = (x, y) => { const c = [x - 0.8, y - 0.4, x + 0.8, y + 0.9]; return !ocupado.some(([a, b, cc, d]) => c[0] < cc && c[2] > a && c[1] < d && c[3] > b); };
    for (let i = 0; i < 8000 && !cementerio; i++) {
      const [cx, cy] = candidatas[Math.floor(rnd() * candidatas.length)];
      let ok = true;
      for (let dy = 0; dy < 3 && ok; dy++) for (let dx = 0; dx < 5 && ok; dx++) if (!libres.has((cx + dx) + ',' + (cy + dy)) || !libreCaja(cx + dx + 0.5, cy + dy + 0.2)) ok = false;
      if (ok) { cementerio = [cx, cy]; ocupado.push([cx - 0.5, cy - 0.5, cx + 5.5, cy + 3.5]); }
    }
  }
  for (const [tipo, cantidad] of EXTRAS[tema.carpeta]) {
    const plantilla = objetos.find(o => o.tipo === tipo);
    let puestos = 0, intentos = 0;
    while (puestos < cantidad && intentos < 6000) {
      intentos++;
      const [cx, cy] = candidatas[Math.floor(rnd() * candidatas.length)];
      const x = cx + 0.5 + (rnd() - 0.5) * 0.3, y = cy + 0.15 + rnd() * 0.2;
      const caja = [x - 0.9, y - 0.4, x + 0.9, y + 0.9];
      if (ocupado.some(([a, b, c, d]) => caja[0] < c && caja[2] > a && caja[1] < d && caja[3] > b)) continue;
      ocupado.push(caja);
      const n = { tipo, x: +x.toFixed(2), y: +y.toFixed(2), sprite: plantilla.sprite };
      objs = objs.filter(o => !(PEQUENAS.includes(o.tipo) && Math.hypot(o.x - x, o.y - y) < 0.8)); // igual que en Unity
      nuevos.push(n); objs.push(n); puestos++;
    }
    if (puestos < cantidad) console.log('  aviso', tema.carpeta, tipo, puestos + '/' + cantidad);
  }
  // 4b. Objetos de fiesta
  const fiesta = [];
  const libreEn = (x, y) => { const c = [x - 0.8, y - 0.4, x + 0.8, y + 0.9]; return !ocupado.some(([a, b, cc, d]) => c[0] < cc && c[2] > a && c[1] < d && c[3] > b); };
  const poner = (dibujo, x, y, efecto, solido, encima) => {
    fiesta.push({ dibujo, x: +x.toFixed(2), y: +y.toFixed(2), efecto: efecto || '', solido: !!solido, encima: !!encima });
    ocupado.push([x - 0.8, y - 0.4, x + 0.8, y + 0.9]);
    objs = objs.filter(o => !(PEQUENAS.includes(o.tipo) && Math.hypot(o.x - x, o.y - y) < 0.8));
  };
  const alAzar = (cantidad, dibujo, efecto, solido, encima, alto) => {
    let n = 0, intentos = 0;
    while (n < cantidad && intentos < 5000) {
      intentos++;
      const [cx, cy] = candidatas[Math.floor(rnd() * candidatas.length)];
      const x = cx + 0.5, y = cy + 0.2;
      if (!alto && !libreEn(x, y)) continue;
      if (alto) { fiesta.push({ dibujo, x: +(x + (rnd() - 0.5)).toFixed(2), y: +(y + 0.6 + rnd()).toFixed(2), efecto, solido: false, encima: true }); n++; continue; }
      poner(dibujo, x, y, efecto, solido, encima); n++;
    }
  };
  const casas = objetos.filter(o => ['Casa', 'CasaAzul', 'CasaVerde'].includes(o.tipo)).map(o => [X(o.x), o.y]).concat([[X(36.5), 37], [X(59.5), 56]]);
  if (tema.carpeta === 'nieve') {
    poner('arbol_navidad', X(46.5), 41.9, 'parpadeo', true);       // en la plaza, encima del pozo
    poner('regalos', X(45.0), 41.55, '', false); poner('regalos', X(48.1), 41.6, '', false);
    alAzar(12, 'muneco_nieve', '', true);
  }
  if (tema.carpeta === 'otono') {
    poner('caldero', X(46.5), 42.0, 'parpadeo', true);
    for (const [x, y] of casas) { poner('calabaza_halloween', x - 1.8, y - 0.35, 'parpadeo', false); poner('calabaza_halloween', x + 1.8, y - 0.35, 'parpadeo', false); }
    alAzar(10, 'calabaza_halloween', 'parpadeo', false);
    // cementerio en el sitio reservado antes de poner los árboles
    if (cementerio) {
      const [cx, cy] = cementerio;
      ocupado = ocupado.filter(([a, b]) => !(a === cx - 0.5 && b === cy - 0.5));
      for (let fila = 0; fila < 2; fila++) for (let col = 0; col < 4; col++) poner((fila + col) % 3 ? 'lapida' : 'cruz', cx + 0.6 + col * 1.2 + (rnd() - 0.5) * 0.2, cy + 0.3 + fila * 1.4, '', true);
      for (let k = 0; k < 3; k++) fiesta.push({ dibujo: 'fantasma', x: +(cx + 1 + rnd() * 3).toFixed(2), y: +(cy + 1.2 + rnd() * 1.8).toFixed(2), efecto: 'flotar', solido: false, encima: true });
    }
    alAzar(3, 'fantasma', 'flotar', false, true, true);
  }
  if (tema.carpeta === 'montana') alAzar(16, 'hito_piedras', '', true);
  if (tema.carpeta === 'bosque') {
    alAzar(12, 'seta_gigante', 'parpadeo', true);
    alAzar(7, 'casita_hadas', '', true);
    alAzar(45, 'luciernaga', 'luciernaga', false, true, true);
  }
  fs.writeFileSync(base + '/extras.json', JSON.stringify({ extras: nuevos.map(({ tipo, x, y }) => ({ tipo, x, y })), fiesta }, null, 1));

  // 5. Dibujar el mapa entero (16 px por casilla) y sacar la miniatura
  const W = ANCHO * 16, H = 70 * 16, px = new Array(W * H).fill([20, 20, 30, 255]);
  const dibujar = (sp, wx, wy) => {
    const ox = wx * 16 - sp.pivot[0] * sp.w, oy = (70 - wy) * 16 - (1 - sp.pivot[1]) * sp.h;
    for (let y = 0; y < sp.h; y++) for (let x = 0; x < sp.w; x++) { const p = sp.px[y * sp.w + x]; if (p[3] < 128) continue; const XX = Math.round(ox + x), YY = Math.round(oy + y); if (XX >= 0 && YY >= 0 && XX < W && YY < H) px[YY * W + XX] = p; }
  };
  for (const nombre of ['Suelo', ...Object.keys(capasT).filter(n => n !== 'Suelo')])
    for (const [k, t] of capasT[nombre]) { const [x, y] = k.split(',').map(Number); if (tilesTema[t]) dibujar(tilesTema[t], x, y); }
  const lista = objs.map(o => ({ ...o, sp: objTema[o.sprite] || img(o.sprite) }));
  lista.push({ x: X(36.5), y: 37, sp: objTema[RES + 'Tienda/tienda_exterior.png'] });
  lista.push({ x: X(47), y: 65.5, sp: objTema[RES + 'Mina/mina_entrada.png'] });
  lista.push({ x: X(59.5), y: 56, sp: objTema[RES + 'Hogar/muebleria_exterior.png'] });
  for (const f of fiesta) lista.push({ x: f.x, y: f.encima ? f.y - 5 : f.y, yReal: f.y, sp: fiestaImg(f.dibujo) });
  // adornos de los edificios: van encima del edificio, en su misma posición
  for (const o of lista.slice()) { const n = o.sp && o.sp.nombre; if (n && fiestaImg('adorno_' + n)) lista.push({ x: o.x, y: o.y - 0.01, sp: fiestaImg('adorno_' + n) }); }
  lista.sort((a, b) => b.y - a.y);
  for (const o of lista) dibujar(o.sp, o.x, o.yReal !== undefined ? o.yReal : o.y);
  if (VISTA) escribirPNG(__dirname + '/vista_' + tema.carpeta + '.png', W, H, px);
  // miniatura: media de cada bloque de 8x8 píxeles -> 192 x 140
  const f = 8, mw = W / f, mh = H / f, mini = [];
  for (let y = 0; y < mh; y++) for (let x = 0; x < mw; x++) {
    let r = 0, g = 0, b = 0;
    for (let j = 0; j < f; j++) for (let i = 0; i < f; i++) { const p = px[(y * f + j) * W + x * f + i]; r += p[0]; g += p[1]; b += p[2]; }
    mini.push([Math.round(r / 64), Math.round(g / 64), Math.round(b / 64), 255]);
  }
  guardarPNG(RES + 'Menu/mapa_' + tema.carpeta + '.png', mw, mh, mini, RES + 'Carga/fondo_carga.png.meta');
  console.log(tema.carpeta, '| extras:', nuevos.length, '| miniatura', mw + 'x' + mh);
}
