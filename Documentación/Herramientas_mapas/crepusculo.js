// Fondo pixel art "crepúsculo" (320x180) para la creación de personaje y la elección de mapa.
// Es un paso intermedio entre el menú (noche azul) y la pantalla de carga (atardecer naranja).
const fs = require('fs'), crypto = require('crypto');
const { escribirPNG } = require('./png.js');
const SALIDA = process.argv[2];
const W = 320, H = 180, px = new Array(W * H);
const hex = s => [parseInt(s.slice(1, 3), 16), parseInt(s.slice(3, 5), 16), parseInt(s.slice(5, 7), 16), 255];
const bayer = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]];
let semilla = 11; const rnd = () => (semilla = (semilla * 1103515245 + 12345) & 0x7fffffff) / 0x7fffffff;
const put = (x, y, c) => { x = Math.round(x); y = Math.round(y); if (x >= 0 && y >= 0 && x < W && y < H) px[y * W + x] = c; };
const get = (x, y) => px[y * W + x];
const rect = (x, y, w, h, c) => { for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) put(x + i, y + j, c); };

// Cielo: del azul noche del menú al rosa del atardecer
const cielo = ['#0e1230', '#141a40', '#1d2350', '#282c60', '#383469', '#4a3b72', '#5f4478', '#7a4f7e', '#965c80', '#b06a82'].map(hex);
for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
  const t = Math.min(1, y / 125) * (cielo.length - 1), i = Math.floor(t), f = t - i;
  put(x, y, (f * 16 > bayer[y & 3][x & 3] && i + 1 < cielo.length) ? cielo[i + 1] : cielo[i]);
}
// Estrellas (más arriba hay más)
for (let i = 0; i < 130; i++) { const x = Math.floor(rnd() * W), y = Math.floor(rnd() * 90 * rnd()); put(x, y, rnd() < 0.3 ? hex('#fff6d8') : hex('#aab0e8')); }
for (const [x, y] of [[30, 12], [96, 26], [150, 8], [214, 18], [300, 30], [262, 6]]) { put(x, y, hex('#fff6d8')); for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) put(x + dx, y + dy, hex('#8f94d0')); }
// Luna grande y pálida (como la del menú) con halo
const lx = 70, ly = 44, lr = 18;
for (let y = -lr - 12; y <= lr + 12; y++) for (let x = -lr - 12; x <= lr + 12; x++) {
  const d = Math.hypot(x, y);
  if (d > lr && d < lr + 12 && (1 - (d - lr) / 12) * 10 > bayer[(y + 64) & 3][(x + 64) & 3]) { const o = get(lx + x, ly + y); if (o) put(lx + x, ly + y, [o[0] + 18, o[1] + 20, o[2] + 32, 255]); }
  if (d <= lr) put(lx + x, ly + y, x + y > 10 ? hex('#cfd6f5') : hex('#e8ecff'));
}
for (const [cx, cy, r] of [[-6, -5, 3], [5, 4, 2], [-1, 8, 2], [7, -7, 2]]) for (let y = -r; y <= r; y++) for (let x = -r; x <= r; x++) if (x * x + y * y <= r * r) put(lx + cx + x, ly + cy + y, hex('#bcc5ea'));

// Capas de montañas y colinas
function capa(base, amp, fr, fase, color, luz) {
  const alto = [];
  for (let x = 0; x < W; x++) {
    const h = Math.round(base - amp * (Math.sin(x * fr + fase) * 0.6 + Math.sin(x * fr * 2.3 + fase * 2) * 0.3 + Math.sin(x * fr * 5.1) * 0.1));
    alto.push(h); for (let y = h; y < H; y++) put(x, y, color); if (luz) put(x, h, luz);
  }
  return alto;
}
const nieve = capa(100, 30, 0.017, 2.1, hex('#3c3466'), hex('#5a4d86'));
// nieve en las cumbres más altas
for (let x = 0; x < W; x++) for (let k = 0; k < 4; k++) if (nieve[x] < 82 && nieve[x] + k < 86) put(x, nieve[x] + k, k < 2 ? hex('#d9dcf2') : hex('#a9a8d4'));
capa(114, 13, 0.03, 0.7, hex('#2e2a55'), hex('#463e72'));
const colina = capa(130, 8, 0.024, 1.6, hex('#23304a'), hex('#34485e'));
// pinos oscuros sobre la colina
function pino(x, yBase, alto, c1, c2) { for (let i = 0; i < alto; i++) { const a = Math.floor((i / alto) * (alto * 0.36)) + (i % 3 === 0 ? 0 : 1); for (let dx = -a; dx <= a; dx++) put(x + dx, yBase - alto + i, dx < 0 ? c1 : c2); } }
for (let x = 3; x < W; x += 4 + Math.floor(rnd() * 6)) if (x < 130 || x > 245) pino(x, colina[x] + 2, 8 + Math.floor(rnd() * 9), hex('#18243a'), hex('#1f2e46'));
// Pueblo con las ventanas encendidas
function casa(x, yb, w, h, techo, techo2) {
  rect(x, yb - h, w, h, hex('#4d3a4a')); for (let j = 0; j < h; j += 3) rect(x, yb - h + j, w, 1, hex('#433241'));
  for (let i = 0; i < Math.ceil(w / 2) + 2; i++) rect(x - 2 + i, yb - h - 1 - i, w + 4 - i * 2, 1, i % 2 ? techo : techo2);
  for (let k = 0; k < Math.floor(w / 8); k++) { rect(x + 3 + k * 8, yb - h + 3, 4, 3, hex('#ffd36b')); put(x + 4 + k * 8, yb - h + 4, hex('#e0a845')); }
  // luz de las ventanas en el suelo
  for (let i = 0; i < w; i++) if (rnd() < 0.5) put(x + i, yb + 1, hex('#6b5a5a'));
}
casa(140, colina[150] + 3, 22, 11, hex('#6e3a4a'), hex('#5c2f3e'));
casa(170, colina[180] + 4, 30, 13, hex('#3d4a7a'), hex('#33406a'));
casa(208, colina[215] + 3, 18, 10, hex('#6e3a4a'), hex('#5c2f3e'));
rect(186, colina[180] - 22, 3, 6, hex('#4a3a48'));
for (const [dx, dy] of [[1, -3], [3, -6], [2, -10], [5, -13]]) rect(186 + dx, colina[180] - 22 + dy, 2, 2, hex('#7a6f96'));
// Pradera delantera con camino que lleva al pueblo
const prado = 150;
for (let y = prado; y < H; y++) for (let x = 0; x < W; x++) put(x, y, ((x + (y >> 1)) % 7 === 0) ? hex('#2c4a48') : hex('#33554e'));
for (let x = 0; x < W; x++) { put(x, prado, hex('#4a7a62')); if (rnd() < 0.35) put(x, prado - 1, hex('#4a7a62')); }
for (let y = prado; y < H; y++) { const ancho = 6 + (y - prado) * 1.6, c = 178 - (y - prado) * 0.6; for (let x = Math.round(c - ancho / 2); x < c + ancho / 2; x++) put(x, y, (x + y) % 5 ? hex('#6e5866') : hex('#5f4b58')); }
// farolillos a los lados del camino
for (const [x, y] of [[160, 156], [196, 156], [150, 170], [206, 170]]) { rect(x, y - 7, 1, 7, hex('#2a2030')); rect(x - 1, y - 10, 3, 3, hex('#ffd36b')); }
// luciérnagas
for (let i = 0; i < 26; i++) { const x = Math.floor(rnd() * W), y = 118 + Math.floor(rnd() * 58); put(x, y, hex('#f7f59a')); if (i % 3 === 0) { put(x + 1, y, hex('#b9d26a')); put(x - 1, y, hex('#b9d26a')); } }
// Viñeta suave abajo para que se lean los paneles
for (let y = H - 30; y < H; y++) for (let x = 0; x < W; x++) if ((y - (H - 30)) / 30 * 16 > bayer[y & 3][x & 3] + 4) { const o = get(x, y); put(x, y, [o[0] * 0.75 | 0, o[1] * 0.75 | 0, o[2] * 0.8 | 0, 255]); }

escribirPNG(SALIDA, W, H, px);
const meta = fs.readFileSync('C:/Users/dam2/Documents/Moonveil/Assets/Resources/Carga/fondo_carga.png.meta', 'utf8')
  .replace(/^guid: .*$/m, 'guid: ' + crypto.randomBytes(16).toString('hex')).replace(/spriteID: \w+/, 'spriteID: ' + crypto.randomBytes(16).toString('hex'));
fs.writeFileSync(SALIDA + '.meta', meta);
// vista x4
const big = []; for (let y = 0; y < H * 4; y++) for (let x = 0; x < W * 4; x++) big.push(px[(y >> 2) * W + (x >> 2)]);
escribirPNG(__dirname + '/ver_crepusculo.png', W * 4, H * 4, big);
console.log('ok');
