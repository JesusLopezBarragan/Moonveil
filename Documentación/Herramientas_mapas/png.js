const fs = require('fs'), z = require('zlib');
function leerPNG(f) {
  const b = fs.readFileSync(f); let i = 8, id = [], w, h, ct, pal, trns;
  while (i < b.length) { const l = b.readUInt32BE(i), t = b.toString('ascii', i + 4, i + 8), d = b.slice(i + 8, i + 8 + l); if (t == 'IHDR') { w = d.readUInt32BE(0); h = d.readUInt32BE(4); ct = d[9]; } if (t == 'PLTE') pal = d; if (t == 'tRNS') trns = d; if (t == 'IDAT') id.push(d); i += 12 + l; }
  const bpp = { 6: 4, 2: 3, 3: 1, 0: 1, 4: 2 }[ct], st = w * bpp, r = z.inflateSync(Buffer.concat(id)); let prev = Buffer.alloc(st); const px = [];
  for (let y = 0; y < h; y++) { const f = r[y * (st + 1)], line = r.slice(y * (st + 1) + 1, (y + 1) * (st + 1)), cur = Buffer.alloc(st);
    for (let x = 0; x < st; x++) { const a = x >= bpp ? cur[x - bpp] : 0, up = prev[x], c = x >= bpp ? prev[x - bpp] : 0; let v = line[x]; if (f == 1) v += a; else if (f == 2) v += up; else if (f == 3) v += (a + up) >> 1; else if (f == 4) { const p = a + up - c, pa = Math.abs(p - a), pb = Math.abs(p - up), pc = Math.abs(p - c); v += (pa <= pb && pa <= pc) ? a : (pb <= pc ? up : c); } cur[x] = v & 255; }
    for (let x = 0; x < w; x++) { let q; if (ct == 6) q = [cur[x * 4], cur[x * 4 + 1], cur[x * 4 + 2], cur[x * 4 + 3]]; else if (ct == 2) q = [cur[x * 3], cur[x * 3 + 1], cur[x * 3 + 2], 255]; else if (ct == 3) { const k = cur[x]; q = [pal[k * 3], pal[k * 3 + 1], pal[k * 3 + 2], trns && k < trns.length ? trns[k] : 255]; } else q = [cur[x * bpp], cur[x * bpp], cur[x * bpp], 255]; px.push(q); }
    prev = cur; }
  return { w, h, px };
}
function escribirPNG(f, w, h, px) {
  const T = []; for (let n = 0; n < 256; n++) { let c = n; for (let k = 0; k < 8; k++) c = c & 1 ? 0xedb88320 ^ (c >>> 1) : c >>> 1; T[n] = c >>> 0; }
  const crc = d => { let c = 0xffffffff; for (const x of d) c = T[(c ^ x) & 255] ^ (c >>> 8); return (c ^ 0xffffffff) >>> 0; };
  const ch = (t, d) => { const l = Buffer.alloc(4); l.writeUInt32BE(d.length); const td = Buffer.concat([Buffer.from(t), d]); const c = Buffer.alloc(4); c.writeUInt32BE(crc(td)); return Buffer.concat([l, td, c]); };
  const ih = Buffer.alloc(13); ih.writeUInt32BE(w, 0); ih.writeUInt32BE(h, 4); ih[8] = 8; ih[9] = 6;
  const raw = Buffer.alloc(h * (w * 4 + 1)); for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const p = px[y * w + x]; const o = y * (w * 4 + 1) + 1 + x * 4; raw[o] = p[0]; raw[o + 1] = p[1]; raw[o + 2] = p[2]; raw[o + 3] = p.length > 3 ? p[3] : 255; }
  fs.writeFileSync(f, Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), ch('IHDR', ih), ch('IDAT', z.deflateSync(raw)), ch('IEND', Buffer.alloc(0))]));
}

module.exports = { leerPNG, escribirPNG };
