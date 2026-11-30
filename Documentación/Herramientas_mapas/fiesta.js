// Dibujos de fiesta de cada mapa (Navidad, Halloween, montaña y bosque encantado).
// dibujosFiesta(carpeta, edificios, leerOriginal) devuelve { nombreArchivo: {w, h, px, pivot} }.
// Los que tienen animación se llaman nombre_0, nombre_1...
const hex = s => [parseInt(s.slice(1, 3), 16), parseInt(s.slice(3, 5), 16), parseInt(s.slice(5, 7), 16), 255];
const O = hex('#2a1c20');

function lienzo(w, h) {
  const px = new Array(w * h).fill(null).map(() => [0, 0, 0, 0]);
  const L = { w, h, px, pivot: [0.5, 0] };
  L.put = (x, y, c) => { x = Math.round(x); y = Math.round(y); if (x >= 0 && y >= 0 && x < w && y < h && c) px[y * w + x] = c.length === 3 ? [...c, 255] : c; };
  L.get = (x, y) => (x >= 0 && y >= 0 && x < w && y < h) ? px[y * w + x] : [0, 0, 0, 0];
  L.rect = (x, y, ww, hh, c) => { for (let j = 0; j < hh; j++) for (let i = 0; i < ww; i++) L.put(x + i, y + j, c); };
  L.elipse = (cx, cy, rx, ry, c, sombra) => {
    for (let y = Math.floor(cy - ry); y <= Math.ceil(cy + ry); y++) for (let x = Math.floor(cx - rx); x <= Math.ceil(cx + rx); x++) {
      const d = ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2;
      if (d <= 1) L.put(x, y, sombra && (x - cx) / rx + (y - cy) / ry > 0.7 ? sombra : c);
    }
  };
  // Contorno oscuro alrededor de todo lo dibujado (como el resto del pixel art del juego)
  L.contorno = (col) => {
    const copia = px.map(p => p.slice());
    for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
      if (copia[y * w + x][3] > 0) continue;
      for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) {
        const xx = x + dx, yy = y + dy;
        if (xx >= 0 && yy >= 0 && xx < w && yy < h && copia[yy * w + xx][3] > 200) { px[y * w + x] = [...(col || O)]; break; }
      }
    }
  };
  L.copia = () => { const n = lienzo(w, h); n.px.forEach((_, i) => n.px[i] = px[i].slice()); n.pivot = L.pivot; return n; };
  return L;
}

// ------------------------------------------------------------------ NAVIDAD
function arbolNavidad(pino) {
  const frames = [];
  const colores = [hex('#e84a4a'), hex('#f5d35a'), hex('#5aa8f0'), hex('#f08ad0')];
  for (let f = 0; f < 2; f++) {
    const L = lienzo(pino.w, pino.h + 6); L.pivot = [0.5, 0];
    // el pino más oscuro, 6 px más abajo para dejar sitio a la estrella
    for (let y = 0; y < pino.h; y++) for (let x = 0; x < pino.w; x++) { const p = pino.px[y * pino.w + x]; if (p[3] > 100) L.put(x, y + 6, [p[0] * 0.75 | 0, p[1] * 0.85 | 0, p[2] * 0.8 | 0, 255]); }
    // bolas de colores repartidas por las ramas (cambian de color en cada fotograma: parpadean)
    let k = 0;
    for (let y = 10; y < pino.h - 6; y += 4) for (let x = 2; x < pino.w - 2; x += 3) {
      const p = L.get(x, y + 6), arriba = L.get(x, y + 5);
      if (p[3] > 0 && arriba[3] > 0 && ((x * 7 + y * 5) % 11) < 4) { L.put(x, y + 6, colores[(k + f * 2) % 4]); k++; }
    }
    // espumillón (una línea dorada en diagonal en cada piso)
    for (let y = 14; y < pino.h - 8; y += 12) for (let x = 0; x < pino.w; x++) { const yy = y + Math.round((x - pino.w / 2) * 0.35) + 6; if (L.get(x, yy)[3] > 0 && L.get(x, yy)[0] < 200) L.put(x, yy, f ? hex('#ffe9a0') : hex('#e0b850')); }
    // estrella arriba
    const cx = Math.floor(pino.w / 2), estrella = f ? hex('#fff4b0') : hex('#ffd34a');
    for (const [dx, dy] of [[0, 0], [0, 1], [0, 2], [0, 3], [0, 4], [-1, 2], [1, 2], [-2, 2], [2, 2], [-1, 3], [1, 3], [-1, 4], [1, 4]]) L.put(cx + dx, 1 + dy, estrella);
    L.put(cx, 2, hex('#ffffff'));
    frames.push(L);
  }
  return frames;
}
function munecoNieve() {
  const L = lienzo(16, 26);
  L.elipse(7.5, 19, 6, 5.5, hex('#f4f8ff'), hex('#c8d4ea'));
  L.elipse(7.5, 11.5, 4.5, 4, hex('#f4f8ff'), hex('#c8d4ea'));
  L.elipse(7.5, 5.5, 3.5, 3.2, hex('#f4f8ff'), hex('#c8d4ea'));
  L.contorno();
  L.put(6, 5, O); L.put(9, 5, O); L.put(8, 6, hex('#f08a3a')); L.put(9, 6, hex('#f08a3a')); L.put(10, 7, hex('#d06a2a'));
  L.rect(3, 8, 10, 2, hex('#d04848')); L.rect(10, 10, 2, 3, hex('#b03838'));
  for (const y of [12, 15, 18]) L.put(7, y, O);
  L.rect(4, 2, 8, 1, O); L.rect(5, 0, 6, 2, O);
  L.rect(1, 12, 2, 1, hex('#6a4a30')); L.rect(13, 12, 2, 1, hex('#6a4a30')); L.put(0, 11, hex('#6a4a30')); L.put(15, 11, hex('#6a4a30'));
  return L;
}
function regalos() {
  const L = lienzo(22, 14);
  L.rect(1, 4, 10, 9, hex('#d84a4a')); L.rect(5, 4, 2, 9, hex('#f5d35a')); L.rect(1, 7, 10, 2, hex('#f5d35a'));
  L.rect(12, 7, 9, 6, hex('#4aa860')); L.rect(15, 7, 2, 6, hex('#e84a4a')); L.rect(12, 9, 9, 1, hex('#e84a4a'));
  L.rect(4, 2, 2, 2, hex('#f5d35a')); L.rect(7, 2, 2, 2, hex('#f5d35a')); L.rect(14, 5, 2, 2, hex('#e84a4a')); L.rect(17, 5, 2, 2, hex('#e84a4a'));
  L.contorno();
  return L;
}
// Luces de Navidad siguiendo el borde del tejado (2 fotogramas: se alternan los colores)
function lucesTejado(edificio) {
  const colores = [hex('#ff5a5a'), hex('#ffd34a'), hex('#5ac8ff'), hex('#7aff8a')];
  return [0, 1].map(f => {
    const L = lienzo(edificio.w, edificio.h); L.pivot = edificio.pivot;
    let k = 0;
    for (let x = 1; x < edificio.w - 1; x++) {
      const y = arriba(edificio, x); if (y < 0) continue;
      const yy = y + 5; // por debajo de la nieve del tejado
      L.put(x, yy, hex('#2a2a2a'));
      if (x % 5 === 0) {
        // bombilla de 2x2 con un punto de brillo
        const c = colores[(k + f) % 4];
        L.rect(x, yy + 1, 2, 2, c); L.put(x, yy + 1, [255, 255, 255, 255]);
        k++;
      }
    }
    return L;
  });
}

// ------------------------------------------------------------------ HALLOWEEN
function calabazaHalloween() {
  return [hex('#ffe066'), hex('#ff9a3a')].map(luz => {
    const L = lienzo(16, 15);
    L.elipse(7.5, 9, 7, 5.5, hex('#f08a2a'), hex('#c8641a'));
    for (const x of [4, 7.5, 11]) for (let y = 4; y < 15; y++) if (L.get(Math.round(x), y)[3]) L.put(Math.round(x), y, hex('#d8741e'));
    L.contorno();
    L.rect(7, 1, 2, 3, hex('#5a7a30')); L.put(9, 1, hex('#5a7a30'));
    // cara tallada que brilla (cambia de intensidad: parpadea como una vela)
    L.put(4, 7, luz); L.put(5, 7, luz); L.put(4, 8, luz); L.put(10, 7, luz); L.put(11, 7, luz); L.put(11, 8, luz);
    L.rect(4, 11, 8, 1, luz); L.put(5, 12, luz); L.put(7, 12, luz); L.put(9, 12, luz); L.put(11, 10, luz); L.put(4, 10, luz);
    return L;
  });
}
function lapida(cruz) {
  const L = lienzo(14, 18);
  if (cruz) { L.rect(5, 1, 4, 16, hex('#8a8a96')); L.rect(1, 5, 12, 4, hex('#8a8a96')); L.rect(8, 1, 1, 16, hex('#6a6a76')); }
  else { L.elipse(6.5, 6, 5.5, 5, hex('#9a9aa6')); L.rect(1, 6, 11, 11, hex('#9a9aa6')); L.rect(10, 6, 2, 11, hex('#7a7a86')); L.rect(5, 6, 3, 1, hex('#5a5a66')); L.rect(6, 4, 1, 6, hex('#5a5a66')); }
  L.contorno();
  L.rect(0, 16, 14, 2, hex('#5a4a3a')); L.put(2, 13, hex('#6a8a4a')); L.put(3, 14, hex('#6a8a4a')); L.put(11, 15, hex('#6a8a4a'));
  return L;
}
function fantasma() {
  const L = lienzo(14, 17);
  const blanco = [240, 244, 255, 215], sombra = [200, 208, 230, 215];
  L.elipse(6.5, 6, 6, 6, blanco); L.rect(1, 6, 12, 8, blanco); L.rect(10, 6, 3, 8, sombra);
  for (const x of [1, 2, 5, 6, 9, 10]) L.put(x, 14, blanco);
  L.contorno([60, 60, 90, 180]);
  L.rect(4, 6, 2, 3, O); L.rect(8, 6, 2, 3, O); L.rect(6, 10, 2, 2, hex('#3a2a40'));
  return L;
}
function caldero() {
  return [0, 1].map(f => {
    const L = lienzo(18, 18);
    L.elipse(9, 12, 8, 5.5, hex('#2e2a36'), hex('#1e1a24'));
    L.rect(2, 7, 14, 2, hex('#3e3a48'));
    L.elipse(9, 8, 6, 1.5, hex('#7ae05a'));
    L.contorno();
    // burbujas que suben (cambian en cada fotograma)
    const b = f ? [[6, 4], [11, 2], [9, 5]] : [[7, 2], [10, 5], [12, 3]];
    for (const [x, y] of b) { L.put(x, y, hex('#a8ff7a')); L.put(x + 1, y, hex('#7ae05a')); }
    L.rect(3, 16, 2, 2, O); L.rect(13, 16, 2, 2, O);
    return L;
  });
}
// Telarañas en las esquinas del tejado
function telaranas(edificio) {
  const L = lienzo(edificio.w, edificio.h); L.pivot = edificio.pivot;
  const tela = [235, 235, 245, 200];
  const esquinas = [];
  for (let x = 2; x < edificio.w; x++) if (arriba(edificio, x) >= 0) { esquinas.push([x + 3, arriba(edificio, x) + 4, 1]); break; }
  for (let x = edificio.w - 3; x > 0; x--) if (arriba(edificio, x) >= 0) { esquinas.push([x - 3, arriba(edificio, x) + 4, -1]); break; }
  for (const [cx, cy, s] of esquinas) {
    for (let i = 0; i < 9; i++) { L.put(cx + s * i, cy, tela); L.put(cx, cy + i, tela); if (i < 7) L.put(cx + s * i, cy + i, tela); }
    for (const r of [3, 6]) for (let i = 0; i <= r; i++) L.put(cx + s * i, cy + r - i, tela);
    L.put(cx + s * 4, cy + 5, O); L.put(cx + s * 4, cy + 6, O); L.put(cx + s * 5, cy + 5, O); L.put(cx + s * 3, cy + 5, O);
  }
  // un murciélago encima del tejado
  const mx = Math.floor(edificio.w * 0.62), my = Math.max(1, arriba(edificio, mx) - 6);
  for (const [dx, dy] of [[0, 0], [1, 0], [-1, -1], [2, -1], [-2, -2], [3, -2], [-3, -1], [4, -1], [0, 1], [1, 1]]) L.put(mx + dx, my + dy, hex('#2a1a30'));
  L.put(0 + mx, my, hex('#ff5a3a'));
  return L;
}

// ------------------------------------------------------------------ MONTAÑA
function hitoPiedras() {
  const L = lienzo(16, 20);
  const piedras = [[8, 17, 6, 2.6], [7.5, 13, 5, 2.3], [8.5, 9.5, 4, 2], [8, 6.5, 3, 1.7], [8, 4, 2, 1.3]];
  const col = [hex('#9a968e'), hex('#8a867e'), hex('#a8a49c'), hex('#94908a'), hex('#b0aca4')];
  piedras.forEach(([cx, cy, rx, ry], i) => L.elipse(cx, cy, rx, ry, col[i], hex('#6e6a64')));
  L.contorno();
  return L;
}
// Banderines de colores colgados del tejado (2 fotogramas: ondean con el viento)
function banderines(edificio) {
  const colores = [hex('#e84a4a'), hex('#f5d35a'), hex('#4aa860'), hex('#4a8ae0'), hex('#f0f0f0')];
  return [0, 1].map(f => {
    const L = lienzo(edificio.w, edificio.h); L.pivot = edificio.pivot;
    let k = 0;
    for (let x = 2; x < edificio.w - 2; x++) {
      const y = arriba(edificio, x); if (y < 0) continue;
      const yy = y + 4 + Math.round(Math.sin(x / 9) * 1.5);
      L.put(x, yy, hex('#5a4030'));
      if (x % 6 === 0) {
        const c = colores[k++ % 5];
        for (let j = 1; j <= 4; j++) for (let i = 0; i < 5 - j; i++) L.put(x + i + (f && j > 2 ? 1 : 0), yy + j, c);
      }
    }
    return L;
  });
}

// ------------------------------------------------------------------ BOSQUE ENCANTADO
function setaGigante() {
  return [0, 1].map(f => {
    const L = lienzo(24, 28);
    L.rect(9, 13, 6, 14, hex('#efe3c8')); L.rect(13, 13, 2, 14, hex('#cfc0a0'));
    L.elipse(12, 10, 11, 7, f ? hex('#7a6ae8') : hex('#6a5ad0'), hex('#4a3a9a'));
    L.contorno();
    // manchas que brillan
    for (const [x, y, r] of [[7, 7, 1.5], [14, 5, 1.2], [17, 10, 1.3], [10, 11, 1]]) L.elipse(x, y, r, r, f ? hex('#d0f4ff') : hex('#9ad8f0'));
    L.rect(9, 27, 6, 1, O);
    return L;
  });
}
function casitaHadas() {
  const L = lienzo(22, 24);
  L.rect(4, 10, 14, 13, hex('#8a5a36')); L.rect(14, 10, 4, 13, hex('#6e4428'));
  for (let y = 12; y < 23; y += 3) L.rect(5, y, 9, 1, hex('#7a4e2e'));
  L.elipse(11, 8, 10, 5, hex('#d84a4a'), hex('#a83434'));
  L.contorno();
  for (const [x, y] of [[6, 6], [11, 4], [16, 7], [9, 9]]) { L.put(x, y, hex('#fff4e0')); L.put(x + 1, y, hex('#fff4e0')); }
  L.elipse(9, 19, 2.2, 3.2, hex('#4a3020')); L.put(10, 19, hex('#e0b850'));
  L.rect(13, 14, 3, 3, hex('#ffd36b')); L.put(14, 15, hex('#e0a845'));
  L.rect(2, 22, 18, 2, hex('#5a7a3a'));
  return L;
}
function luciernaga() {
  return [[255, 250, 150], [190, 220, 90]].map((c, f) => {
    const L = lienzo(7, 7); L.pivot = [0.5, 0.5];
    L.put(3, 3, [...c, 255]);
    if (!f) for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) L.put(3 + dx, 3 + dy, [...c, 140]);
    for (const [dx, dy] of [[2, 0], [-2, 0], [0, 2], [0, -2], [1, 1], [-1, -1], [1, -1], [-1, 1]]) L.put(3 + dx, 3 + dy, [...c, f ? 30 : 60]);
    return L;
  });
}
// Enredadera con flores por el borde del tejado y bajando por los lados
function enredadera(edificio) {
  const L = lienzo(edificio.w, edificio.h); L.pivot = edificio.pivot;
  const verde = hex('#3e8a3a'), verde2 = hex('#5aa84a'), flores = [hex('#f08ad0'), hex('#ffffff'), hex('#f5d35a')];
  let k = 0;
  for (let x = 1; x < edificio.w - 1; x++) {
    const y = arriba(edificio, x); if (y < 0) continue;
    L.put(x, y + 2 + (x % 4 === 0 ? 1 : 0), x % 2 ? verde : verde2);
    if (x % 5 === 0) L.put(x, y + 3, flores[k++ % 3]);
  }
  // bajando por las dos paredes
  for (const lado of [0, 1]) {
    let x = lado ? edificio.w - 1 : 0;
    while (x > 0 && x < edificio.w && arriba(edificio, x) < 0) x += lado ? -1 : 1;
    const x0 = x + (lado ? -1 : 1), yTop = arriba(edificio, x) + 4;
    for (let y = yTop; y < edificio.h - 6; y++) {
      const xx = x0 + (Math.floor(y / 3) % 2 ? 1 : 0) * (lado ? -1 : 1);
      if (edificio.px[y * edificio.w + xx] && edificio.px[y * edificio.w + xx][3] > 100) L.put(xx, y, y % 2 ? verde : verde2);
      if (y % 6 === 0) L.put(xx + (lado ? -1 : 1), y, flores[k++ % 3]);
    }
  }
  return L;
}

// primera fila con dibujo en una columna (el borde de arriba del tejado)
function arriba(img, x) { for (let y = 0; y < img.h; y++) if (img.px[y * img.w + x][3] > 100) return y; return -1; }

function dibujosFiesta(carpeta, edificios, pino) {
  const salida = {};
  const animado = (nombre, frames) => frames.forEach((L, i) => salida[nombre + '_' + i] = L);
  if (carpeta === 'nieve') {
    animado('arbol_navidad', arbolNavidad(pino));
    salida['muneco_nieve'] = munecoNieve();
    salida['regalos'] = regalos();
    for (const n in edificios) animado('adorno_' + n, lucesTejado(edificios[n]));
  }
  if (carpeta === 'otono') {
    animado('calabaza_halloween', calabazaHalloween());
    salida['lapida'] = lapida(false);
    salida['cruz'] = lapida(true);
    salida['fantasma'] = fantasma();
    animado('caldero', caldero());
    for (const n in edificios) salida['adorno_' + n] = telaranas(edificios[n]);
  }
  if (carpeta === 'montana') {
    salida['hito_piedras'] = hitoPiedras();
    for (const n in edificios) animado('adorno_' + n, banderines(edificios[n]));
  }
  if (carpeta === 'bosque') {
    animado('seta_gigante', setaGigante());
    salida['casita_hadas'] = casitaHadas();
    animado('luciernaga', luciernaga());
    for (const n in edificios) salida['adorno_' + n] = enredadera(edificios[n]);
  }
  return salida;
}
module.exports = { dibujosFiesta, lienzo, hex };
