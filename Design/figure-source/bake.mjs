// Packs figures into small files for the game: node bake.mjs <folder> [names]
import { pathToFileURL } from 'node:url';
import { writeFileSync, mkdirSync } from 'node:fs';
import { brotliCompressSync } from 'node:zlib';
import { sculpt } from './work.mjs';
const { min, max, abs, round, atan2, PI, cos, sin, sqrt } = Math;
export const LIMBS = ['body', 'hip', 'legL', 'kneeL', 'legR', 'kneeR', 'torso', 'sideL', 'armL', 'elbowL', 'sideR', 'armR', 'elbowR', 'head', 'look', 'tail', 'skirt', 'skirtF', 'skirtB'];
const out = process.argv[2], t0 = performance.now(), from = pathToFileURL(new URL('./cast.mjs', import.meta.url).pathname.replace(/^\/(\w:)/, '$1')).href;
const { cast } = await import(from), names = process.argv[3]?.split(',') ?? Object.keys(cast);
mkdirSync(out, { recursive: true });
const made = await sculpt(names, from, {}); let all = 0, packed = 0;

/** any direction perpendicular to n; the tangent is stored as an angle from it (the same in Figure.cs) */
export function basis(n) { const s = n[2] >= 0 ? 1 : -1, a = -1 / (s + n[2]), b = n[0] * n[1] * a; return [[1 + s * n[0] * n[0] * a, s * b, -s * n[0]], [b, s + n[1] * n[1] * a, -n[1]]]; }
/** Triangles in an order that goes round one vertex after another (Sander's tipsify): neighbours stay together, in the file and in the graphics chip. */
export function ordered(tri, v, k = 16) {
  const n = tri.length / 3, live = new Int32Array(v), first = new Int32Array(v + 1), list = new Int32Array(tri.length), seen = new Uint8Array(n), stamp = new Int32Array(v), out = [], dead = [];
  for (const a of tri) live[a]++;
  for (let i = 0; i < v; i++) first[i + 1] = first[i] + live[i];
  const at = first.slice(); tri.forEach((a, i) => { list[at[a]++] = i / 3 | 0; });
  let f = tri[0], s = k + 1, next = 0;
  while (f >= 0) {
    const ring = [];
    for (let i = first[f]; i < first[f + 1]; i++) {
      const t = list[i]; if (seen[t]) continue; seen[t] = 1;
      // the same way round, beginning with the vertex the fan turns about
      const r = [0, 1, 2].find(q => tri[t * 3 + q] === f);
      for (let q = 0; q < 3; q++) { const a = tri[t * 3 + (r + q) % 3]; out.push(a); dead.push(a); ring.push(a); live[a]--; if (s - stamp[a] > k) stamp[a] = s++; }
    }
    let best = -1, m = -1;
    for (const a of ring) if (live[a] > 0) { const p = s - stamp[a] + 2 * live[a] <= k ? s - stamp[a] : 0; if (p > m) { m = p; best = a; } }
    while (best < 0 && dead.length) { const a = dead.pop(); if (live[a] > 0) best = a; }
    while (best < 0 && next < v) { if (live[next] > 0) best = next; next++; }
    f = best;
  }
  return out;
}
/** a number of 16 bits without the digits nobody can see: steps no wider than `step` */
const coarse = (v, range, step) => { let g = 1; while (g < 256 && range / 65535 * g * 2 <= step) g *= 2; return min(65535, round(v / g) * g); };
const dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];

for (const name of names) {
  const { fig, meshes } = made[name], parts = [meshes.filter(m => !m.sheer), meshes.filter(m => m.sheer)];
  const names1 = fig.sk.bones.map(b => b.name), order = [...parts[0], ...parts[1]], count = k => parts[k].reduce((a, m) => a + m.pos.length / 3, 0), tris = k => parts[k].reduce((a, m) => a + m.tri.length / 3, 0);
  const n = count(0) + count(1), lo = [1e9, 1e9, 1e9], hi = [-1e9, -1e9, -1e9], ulo = [1e9, 1e9], uhi = [-1e9, -1e9];
  for (const m of order) { m.pos.forEach((v, i) => { lo[i % 3] = min(lo[i % 3], v); hi[i % 3] = max(hi[i % 3], v); }); m.uv.forEach((v, i) => { ulo[i % 2] = min(ulo[i % 2], v); uhi[i % 2] = max(uhi[i % 2], v); }); }
  const U16 = () => new Uint16Array(n), U8 = () => new Uint8Array(n), P = [U16(), U16(), U16()], T = [U16(), U16()], N = [U8(), U8()], A = U8(), C = U8(), O = U8(), M = U8(), Q = U8(), L = U8(), J = U8(), K = U8(), W = U8(), D = U8(), palette = [], index = new Map(), tri = [[], []];
  let o = 0;
  parts.forEach((list, k) => { const start = o; for (const m of list) {
    // vertices in the order in which the triangles use them
    const v = m.pos.length / 3, to = new Int32Array(v).fill(-1); let c = 0; if (!m.sheer) m.tri = ordered(m.tri, v);
    for (let i = 0; i < m.tri.length; i++) { const a = m.tri[i]; if (to[a] < 0) to[a] = c++; tri[k].push(to[a] + o - start); }
    for (let i = 0; i < v; i++) {
      if (to[i] < 0) to[i] = c++;
      const q = o + to[i], nn = [m.nor[i * 3], m.nor[i * 3 + 1], m.nor[i * 3 + 2]];
      for (let a = 0; a < 3; a++) P[a][q] = coarse((m.pos[i * 3 + a] - lo[a]) / max(1e-6, hi[a] - lo[a]) * 65535, hi[a] - lo[a], 0.0007);
      for (let a = 0; a < 2; a++) T[a][q] = coarse((m.uv[i * 2 + a] - ulo[a]) / max(1e-6, uhi[a] - ulo[a]) * 65535, uhi[a] - ulo[a], 1 / 6000);
      let l = abs(nn[0]) + abs(nn[1]) + abs(nn[2]) || 1, x = nn[0] / l, y = nn[1] / l; if (nn[2] < 0) { const t = x; x = (1 - abs(y)) * (t >= 0 ? 1 : -1); y = (1 - abs(t)) * (y >= 0 ? 1 : -1); }
      N[0][q] = round((x * .5 + .5) * 254); N[1][q] = round((y * .5 + .5) * 254);
      const [e, f] = basis(nn), t = [m.tan[i * 3], m.tan[i * 3 + 1], m.tan[i * 3 + 2]]; A[q] = round((atan2(dot(t, f), dot(t, e)) / (2 * PI) + 1) % 1 * 255.99) & 255;
      const h = [0, 1, 2].map(a => round(min(1, max(0, m.col[i * 3 + a])) * 63) * 255 / 63 | 0), key = h.join(); if (!index.has(key)) { index.set(key, palette.length); palette.push(h); }
      C[q] = index.get(key); O[q] = round(min(1, m.ao[i]) * 255); M[q] = m.mat[i]; Q[q] = round(min(1, m.amount[i]) * 255); L[q] = round(min(1, m.alpha[i]) * 255);
      J[q] = LIMBS.indexOf(names1[m.bone[i * 2]]); K[q] = LIMBS.indexOf(names1[m.bone[i * 2 + 1]]); W[q] = round(m.share[i] * 255); D[q] = m.tint?.[i] ?? 0;
    }
    o += v;
  } });
  if (palette.length > 256) throw new Error(name + ': too many colours: ' + palette.length);
  const buf = [], u8 = v => buf.push(v & 255), u16 = v => { u8(v); u8(v >> 8); }, f32 = v => { const b = Buffer.alloc(4); b.writeFloatLE(v); buf.push(...b); };
  buf.push(87, 82, 70, 49);
  const used = LIMBS.filter(b => names1.includes(b)); u8(used.length);
  for (const b of used) { const q = fig.sk.bones[fig.sk.id[b]]; u8(LIMBS.indexOf(b)); u8(q.parent < 0 ? 255 : LIMBS.indexOf(names1[q.parent])); q.pos.forEach(f32); }
  f32(fig.bind.sideL?.[0] ?? 0); f32(fig.rest.sideL?.[0] ?? 0); u8(fig.face);
  u16(count(0)); u16(count(1)); u16(tris(0)); u16(tris(1)); lo.forEach(f32); hi.forEach((v, a) => f32(v - lo[a])); ulo.forEach(f32); uhi.forEach((v, a) => f32(v - ulo[a]));
  u8(palette.length - 1); palette.flat().forEach(u8);
  const flat = [Buffer.from(buf)], delta8 = a => { const r = Buffer.alloc(a.length); let p = 0; a.forEach((v, i) => { r[i] = v - p; p = v; }); return r; }, delta16 = a => { const l = Buffer.alloc(a.length), h = Buffer.alloc(a.length); let p = 0; a.forEach((v, i) => { let d = (v - p) << 16 >> 16; p = v; d = (d << 1) ^ (d >> 15); l[i] = d; h[i] = d >> 8; }); return Buffer.concat([h, l]); };
  for (const a of P) flat.push(delta16(a)); for (const a of T) flat.push(delta16(a)); for (const a of [N[0], N[1], A, C, O, M, Q, L, J, K, W, D]) flat.push(delta8(a));
  for (const t of tri) flat.push(delta16(Uint16Array.from(t)));
  const bin = Buffer.concat(flat); writeFileSync(`${out}/${name}.bytes`, bin); const z = brotliCompressSync(bin).length; all += bin.length; packed += z;
  console.log(`${name.padEnd(9)} ${count(0)}+${count(1)} v  ${tris(0)}+${tris(1)} t  ${palette.length} colours  ${(bin.length / 1024).toFixed(0)} KB  packed ${(z / 1024).toFixed(0)} KB`);
}
console.log(`all ${(all / 1024).toFixed(0)} KB, packed ${(packed / 1024).toFixed(0)} KB, ${Math.round(performance.now() - t0)} ms`);
