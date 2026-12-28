// Thin things (bands, cords, ribbons, loose strands, limbs) are not carved but drawn along a path: clean edges, few vertices.
import * as S from './sdf.mjs';
const { sin, cos, sqrt, min, max, abs, PI, pow, sign, ceil } = Math;

/** rows [x, y, z, half width, half thickness]; out(p, i) = where the flat side looks; box 0 = round … 1 = square */
export function sweep(rows, out, { n = 16, around = 8, box = 0, closed = false, tip = 0, end = 0, curve = true } = {}) {
  let p = rows; const m = closed ? n : n + 1;
  if (curve) p = closed ? S.curve([...rows.slice(-2), ...rows, ...rows.slice(0, 3)], n * (rows.length + 4) / rows.length).slice(0) : S.curve(rows, n);
  if (curve && closed) { p = []; const k = rows.length; for (let i = 0; i < n; i++) { const t = i / n * k, a = Math.floor(t), f = t - a, q = j => rows[((a + j) % k + k) % k]; p.push(q(0).map((_, c) => S.spline1(q(-1)[c], q(0)[c], q(1)[c], q(2)[c], f))); } }
  const pos = [], tri = [], uv = [], L = p.length, e = 1 - 0.62 * box; let run = 0;
  const at = i => closed ? p[(i + L) % L] : p[max(0, min(L - 1, i))];
  const T0 = i => S.norm(S.sub(at(i + 1), at(i - 1)));
  for (let i = 0; i < L; i++) {
    const c = p[i], t = T0(i), o = out(c, i / (L - 1)); let N = S.sub(o, S.mul(t, S.dot(o, t))); N = S.norm(N); const B = S.cross(t, N);
    if (i) run += S.len(S.sub(p[i], p[i - 1]));
    for (let j = 0; j < around; j++) {
      const a = j / around * 2 * PI + (box ? PI / around : 0), u = sign(cos(a)) * pow(abs(cos(a)), e), v = sign(sin(a)) * pow(abs(sin(a)), e), w = c[3], h = c[4] ?? c[3];
      pos.push(c[0] + B[0] * u * w + N[0] * v * h, c[1] + B[1] * u * w + N[1] * v * h, c[2] + B[2] * u * w + N[2] * v * h); uv.push(j / around, run);
    }
  }
  const quad = (a, b, c, d) => tri.push(a, b, c, a, c, d);
  for (let i = 0; i < (closed ? L : L - 1); i++) for (let j = 0; j < around; j++) { const a = i * around + j, b = i * around + (j + 1) % around, k = ((i + 1) % L) * around; quad(a, k + j, k + (j + 1) % around, b); }
  if (!closed) for (const [i, w, dir] of [[0, tip, -1], [L - 1, end, 1]]) {      // ends: pushed out a little
    const c = p[i], t = T0(i), k = pos.length / 3; pos.push(c[0] + t[0] * w * dir, c[1] + t[1] * w * dir, c[2] + t[2] * w * dir); uv.push(0.5, i ? run : 0);
    for (let j = 0; j < around; j++) { const a = i * around + j, b = i * around + (j + 1) % around; dir > 0 ? tri.push(a, k, b) : tri.push(a, b, k); }
  }
  return fix({ pos: Float64Array.from(pos), tri: Uint32Array.from(tri), uv });
}
/** outside must be outside */
function fix(m) {
  let v = 0; const P = m.pos, T = m.tri;
  for (let i = 0; i < T.length; i += 3) { const a = T[i] * 3, b = T[i + 1] * 3, c = T[i + 2] * 3; v += P[a] * (P[b + 1] * P[c + 2] - P[b + 2] * P[c + 1]) - P[a + 1] * (P[b] * P[c + 2] - P[b + 2] * P[c]) + P[a + 2] * (P[b] * P[c + 1] - P[b + 1] * P[c]); }
  m.volume = v / 6; return m;
}
export const flipped = m => { for (let i = 0; i < m.tri.length; i += 3) { const a = m.tri[i + 1]; m.tri[i + 1] = m.tri[i + 2]; m.tri[i + 2] = a; } m.volume = -m.volume; return m; };
export function together(...list) {
  const pos = [], tri = [], uv = []; let vol = 0;
  for (const m of list) { const o = pos.length / 3; for (const v of m.pos) pos.push(v); for (const v of m.tri) tri.push(v + o); for (const v of m.uv) uv.push(v); vol += m.volume; }
  return { pos: Float64Array.from(pos), tri: Uint32Array.from(tri), uv, volume: vol };
}
export function mirrored(m) { const r = { pos: m.pos.slice(), tri: m.tri.slice(), uv: m.uv.slice(), volume: m.volume }; for (let i = 2; i < r.pos.length; i += 3) r.pos[i] = -r.pos[i]; for (let i = 0; i < r.tri.length; i += 3) { const a = r.tri[i + 1]; r.tri[i + 1] = r.tri[i + 2]; r.tri[i + 2] = a; } return r; }
/** smooth normals, weighted by angle */
export function smoothNormals(m) {
  const P = m.pos, T = m.tri, N = new Float32Array(P.length);
  for (let i = 0; i < T.length; i += 3) {
    const v = [0, 1, 2].map(k => [P[T[i + k] * 3], P[T[i + k] * 3 + 1], P[T[i + k] * 3 + 2]]), g = S.norm(S.cross(S.sub(v[1], v[0]), S.sub(v[2], v[0])));
    for (let k = 0; k < 3; k++) { const a = S.norm(S.sub(v[(k + 1) % 3], v[k])), b = S.norm(S.sub(v[(k + 2) % 3], v[k])), w = Math.acos(max(-1, min(1, S.dot(a, b)))); for (let c = 0; c < 3; c++) N[T[i + k] * 3 + c] += g[c] * w; }
  }
  for (let i = 0; i < N.length; i += 3) { const l = Math.hypot(N[i], N[i + 1], N[i + 2]) || 1; N[i] /= l; N[i + 1] /= l; N[i + 2] /= l; }
  return N;
}
/** points on another shape, pushed out from the axis */
export function onto(base, pts, half, fat, { lift = 0.004, axis = [0, 0] } = {}) {
  return pts.map(p => { const c = [axis[0], p[1], axis[1]], d = S.norm([p[0] - c[0], 0, p[2] - c[2]]), r = S.leave(base, c, d, 0.8); return [c[0] + d[0] * (r + lift), p[1], c[2] + d[2] * (r + lift), half, fat]; });
}
/** a flat piece of cloth lying on another shape: grid = rows of points; to(point) = [origin, direction] of the look onto the shape */
export function patch(base, grid, to, { lift = 0.005, fat = 0.010, puff = 0 } = {}) {
  const R = grid.length, K = grid[0].length, pos = [], tri = [], uv = [], seat = [], nor = [];
  for (const [i, row] of grid.entries()) for (const [j, g] of row.entries()) {
    const [o, d] = to(g), r = S.leave(base, o, d, 0.7), p = S.add(o, S.mul(d, r)), n = S.norm(S.slope(base.f, p[0], p[1], p[2], 0.008)), rim = min(1, min(i, R - 1 - i, j, K - 1 - j));
    seat.push(p); nor.push(n); pos.push(...S.add(p, S.mul(n, lift + puff * rim))); uv.push(j / (K - 1), i / (R - 1));
  }
  const quad = (a, b, c, d) => tri.push(a, b, c, a, c, d);
  for (let i = 0; i < R - 1; i++) for (let j = 0; j < K - 1; j++) quad(i * K + j, i * K + j + 1, (i + 1) * K + j + 1, (i + 1) * K + j);
  const loop = []; for (let j = 0; j < K; j++) loop.push(j); for (let i = 1; i < R; i++) loop.push(i * K + K - 1); for (let j = K - 2; j >= 0; j--) loop.push((R - 1) * K + j); for (let i = R - 2; i > 0; i--) loop.push(i * K);
  const s = pos.length / 3, L = loop.length;
  for (const v of loop) { pos.push(pos[v * 3], pos[v * 3 + 1], pos[v * 3 + 2]); uv.push(uv[v * 2], uv[v * 2 + 1]); }
  for (const v of loop) { pos.push(...S.add(seat[v], S.mul(nor[v], lift - fat))); uv.push(uv[v * 2], uv[v * 2 + 1]); }
  for (let i = 0; i < L; i++) { const k = (i + 1) % L; quad(s + k, s + i, s + L + i, s + L + k); }
  // the side that looks away from the shape is the outside
  const a = tri[0] * 3, b = tri[1] * 3, c = tri[2] * 3, v = k => [pos[k], pos[k + 1], pos[k + 2]], g = S.cross(S.sub(v(b), v(a)), S.sub(v(c), v(a)));
  const m = { pos: Float64Array.from(pos), tri: Uint32Array.from(tri), uv, volume: 1 };
  if (S.dot(g, nor[0]) < 0) { flipped(m); m.volume = 1; }
  return m;
}
export const ahead = g => [[0, g[0], g[1]], [1, 0, 0]];      // seen from the front: [y, z]
/** a sheet of cloth: grid of points in space */
export function sheet(R, K, f, closed = false) {
  const pos = [], tri = [], uv = [], w = closed ? K : K - 1;
  for (let i = 0; i < R; i++) for (let j = 0; j < K; j++) { pos.push(...f(i / (R - 1), j / w)); uv.push(j / w, i / (R - 1)); }
  for (let i = 0; i < R - 1; i++) for (let j = 0; j < w; j++) { const a = i * K + j, b = i * K + (j + 1) % K, c = (i + 1) * K + (j + 1) % K, d = (i + 1) * K + j; tri.push(a, b, c, a, c, d); }
  return { pos: Float64Array.from(pos), tri: Uint32Array.from(tri), uv, volume: 1 };
}
