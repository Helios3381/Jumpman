// From shapes to a light mesh: surface nets on a sparse grid, moved exactly onto the surface, simplified with quadric errors.
import { away } from './sdf.mjs';
const { sqrt, min, max, abs, floor, ceil } = Math;

export function surface(s, h) {
  const b = s.b, m = h * 2.5, x0 = b[0] - m, y0 = b[1] - m, z0 = b[2] - m;
  const nx = ceil((b[3] + m - x0) / h) + 1, ny = ceil((b[4] + m - y0) / h) + 1, nz = ceil((b[5] + m - z0) / h) + 1;
  const f = s.f, V = new Float32Array(nx * ny * nz).fill(NaN), sy = nx, sz = nx * ny;
  const B = 6, R = B * h * 0.5 * 1.7321 * 1.8;
  const live = [];
  for (let k = 0; k < nz - 1; k += B) for (let j = 0; j < ny - 1; j += B) for (let i = 0; i < nx - 1; i += B) {
    const d = f(x0 + (i + B / 2) * h, y0 + (j + B / 2) * h, z0 + (k + B / 2) * h);
    if (abs(d) > R) continue;
    live.push(i, j, k);
    const ie = min(nx - 1, i + B), je = min(ny - 1, j + B), ke = min(nz - 1, k + B);
    for (let c = k; c <= ke; c++) for (let q = j; q <= je; q++) { let o = c * sz + q * sy + i; for (let p = i; p <= ie; p++, o++) if (V[o] !== V[o]) V[o] = f(x0 + p * h, y0 + q * h, z0 + c * h); }
  }
  const cell = new Map(), pos = [], quads = [];
  const corner = [0, 1, sy, sy + 1, sz, sz + 1, sz + sy, sz + sy + 1];
  const edges = [[0, 1], [2, 3], [4, 5], [6, 7], [0, 2], [1, 3], [4, 6], [5, 7], [0, 4], [1, 5], [2, 6], [3, 7]];
  const v = new Float64Array(8);
  for (let q = 0; q < live.length; q += 3) {
    const I = live[q], J = live[q + 1], K = live[q + 2];
    for (let k = K; k < min(nz - 1, K + B); k++) for (let j = J; j < min(ny - 1, J + B); j++) for (let i = I; i < min(nx - 1, I + B); i++) {
      const o = k * sz + j * sy + i;
      let mask = 0;
      for (let c = 0; c < 8; c++) { v[c] = V[o + corner[c]]; if (v[c] < 0) mask |= 1 << c; }
      if (mask === 0 || mask === 255) continue;
      let x = 0, y = 0, z = 0, n = 0;
      for (const [a, c] of edges) {
        if ((v[a] < 0) === (v[c] < 0)) continue;
        const t = v[a] / (v[a] - v[c]);
        x += (a & 1) + ((c & 1) - (a & 1)) * t; y += (a >> 1 & 1) + ((c >> 1 & 1) - (a >> 1 & 1)) * t; z += (a >> 2) + ((c >> 2) - (a >> 2)) * t; n++;
      }
      cell.set(o, pos.length / 3);
      pos.push(x0 + (i + x / n) * h, y0 + (j + y / n) * h, z0 + (k + z / n) * h);
    }
  }
  const tri = [];
  const quad = (a, b2, c, d, flip) => {
    const A = cell.get(a), B2 = cell.get(b2), C = cell.get(c), D = cell.get(d);
    if (A === undefined || B2 === undefined || C === undefined || D === undefined) return;
    const dist = (p, q) => { p *= 3; q *= 3; const x = pos[p] - pos[q], y = pos[p + 1] - pos[q + 1], z = pos[p + 2] - pos[q + 2]; return x * x + y * y + z * z; };
    const l = flip ? [A, D, C, B2] : [A, B2, C, D];
    if (dist(l[0], l[2]) <= dist(l[1], l[3])) tri.push(l[0], l[1], l[2], l[0], l[2], l[3]); else tri.push(l[0], l[1], l[3], l[1], l[2], l[3]);
  };
  for (const o of cell.keys()) {
    const a = V[o] < 0;
    if ((V[o + 1] < 0) !== a) quad(o, o - sy, o - sy - sz, o - sz, !a);
    if ((V[o + sy] < 0) !== a) quad(o, o - sz, o - sz - 1, o - 1, !a);
    if ((V[o + sz] < 0) !== a) quad(o, o - 1, o - 1 - sy, o - sy, !a);
  }
  const P = Float64Array.from(pos), T = Int32Array.from(tri);
  settle(P, f, h, 3);
  orient(P, T, f, h);
  return { pos: P, tri: T };
}

/** moves every point onto the surface */
export function settle(P, f, h, times) {
  const e = h * 0.2;
  for (let i = 0; i < P.length; i += 3) for (let n = 0; n < times; n++) {
    const x = P[i], y = P[i + 1], z = P[i + 2], d = f(x, y, z);
    if (abs(d) < 1e-5) break;
    const gx = (f(x + e, y, z) - f(x - e, y, z)) / (2 * e), gy = (f(x, y + e, z) - f(x, y - e, z)) / (2 * e), gz = (f(x, y, z + e) - f(x, y, z - e)) / (2 * e);
    const g = gx * gx + gy * gy + gz * gz;
    if (g < 0.01) break;
    let k = d / g; const l = abs(k) * sqrt(g), lim = h * 0.6; if (l > lim) k *= lim / l;
    P[i] = x - gx * k; P[i + 1] = y - gy * k; P[i + 2] = z - gz * k;
  }
}

function orient(P, T, f, h) {
  // all faces share one orientation; find out which way it points
  let s = 0;
  for (let i = 0; i < T.length; i += 3 * max(1, floor(T.length / 900))) {
    const [n, c] = face(P, T, i);
    const l = sqrt(n[0] * n[0] + n[1] * n[1] + n[2] * n[2]); if (l < 1e-12) continue;
    const k = h * 0.5 / l;
    s += Math.sign(f(c[0] + n[0] * k, c[1] + n[1] * k, c[2] + n[2] * k) - f(c[0] - n[0] * k, c[1] - n[1] * k, c[2] - n[2] * k));
  }
  if (s < 0) for (let i = 0; i < T.length; i += 3) { const a = T[i + 1]; T[i + 1] = T[i + 2]; T[i + 2] = a; }
}
function face(P, T, i) {
  const a = T[i] * 3, b = T[i + 1] * 3, c = T[i + 2] * 3;
  const ux = P[b] - P[a], uy = P[b + 1] - P[a + 1], uz = P[b + 2] - P[a + 2], vx = P[c] - P[a], vy = P[c + 1] - P[a + 1], vz = P[c + 2] - P[a + 2];
  return [[uy * vz - uz * vy, uz * vx - ux * vz, ux * vy - uy * vx], [(P[a] + P[b] + P[c]) / 3, (P[a + 1] + P[b + 1] + P[c + 1]) / 3, (P[a + 2] + P[b + 2] + P[c + 2]) / 3]];
}

/** removes faces for which hidden(x, y, z) is true at all corners and the middle */
export function strip(mesh, hidden) {
  const { pos: P, tri: T } = mesh, n = P.length / 3, h = new Uint8Array(n), keep = [];
  for (let i = 0; i < n; i++) h[i] = hidden(P[i * 3], P[i * 3 + 1], P[i * 3 + 2]) ? 1 : 0;
  for (let i = 0; i < T.length; i += 3) if (!(h[T[i]] && h[T[i + 1]] && h[T[i + 2]])) keep.push(T[i], T[i + 1], T[i + 2]);
  return pack({ pos: P, tri: Int32Array.from(keep) });
}
export function pack({ pos, tri }) {
  const map = new Int32Array(pos.length / 3).fill(-1), P = [], T = new Int32Array(tri.length);
  for (let i = 0; i < tri.length; i++) { const v = tri[i]; if (map[v] < 0) { map[v] = P.length / 3; P.push(pos[v * 3], pos[v * 3 + 1], pos[v * 3 + 2]); } T[i] = map[v]; }
  return { pos: Float64Array.from(P), tri: T };
}

/** fewer triangles, as long as the surface moves by less than `error`; at most `most` triangles stay */
export function simplify({ pos, tri }, error, most = 1e9) {
  const P = Float64Array.from(pos), F = Int32Array.from(tri), nv = P.length / 3, nf = F.length / 3;
  const Q = new Float64Array(nv * 10), W = new Float64Array(nv), alive = new Uint8Array(nf).fill(1), stamp = new Int32Array(nv), dead = new Uint8Array(nv);
  const at = Array.from({ length: nv }, () => []);
  const addPlane = (v, a, b, c, d, w) => { const o = v * 10; Q[o] += w * a * a; Q[o + 1] += w * a * b; Q[o + 2] += w * a * c; Q[o + 3] += w * a * d; Q[o + 4] += w * b * b; Q[o + 5] += w * b * c; Q[o + 6] += w * b * d; Q[o + 7] += w * c * c; Q[o + 8] += w * c * d; Q[o + 9] += w * d * d; };
  const edge = new Map(), key = (a, b) => a < b ? a * nv + b : b * nv + a;
  for (let i = 0; i < nf; i++) {
    const [n, c] = face(P, F, i * 3), l = sqrt(n[0] * n[0] + n[1] * n[1] + n[2] * n[2]);
    for (let k = 0; k < 3; k++) { at[F[i * 3 + k]].push(i); const e = key(F[i * 3 + k], F[i * 3 + (k + 1) % 3]); edge.set(e, (edge.get(e) ?? 0) + 1); }
    if (l < 1e-14) continue;
    const a = n[0] / l, b = n[1] / l, q = n[2] / l, d = -(a * c[0] + b * c[1] + q * c[2]), w = l * 0.5;
    for (let k = 0; k < 3; k++) { addPlane(F[i * 3 + k], a, b, q, d, w); W[F[i * 3 + k]] += w; }
  }
  // open edges stay where they are
  for (let i = 0; i < nf; i++) for (let k = 0; k < 3; k++) {
    const a = F[i * 3 + k], b = F[i * 3 + (k + 1) % 3];
    if (edge.get(key(a, b)) !== 1) continue;
    const [n] = face(P, F, i * 3), ex = P[b * 3] - P[a * 3], ey = P[b * 3 + 1] - P[a * 3 + 1], ez = P[b * 3 + 2] - P[a * 3 + 2];
    let x = ey * n[2] - ez * n[1], y = ez * n[0] - ex * n[2], z = ex * n[1] - ey * n[0]; const l = sqrt(x * x + y * y + z * z); if (l < 1e-16) continue;
    x /= l; y /= l; z /= l; const d = -(x * P[a * 3] + y * P[a * 3 + 1] + z * P[a * 3 + 2]), w = (ex * ex + ey * ey + ez * ez) * 6;
    addPlane(a, x, y, z, d, w); addPlane(b, x, y, z, d, w);
  }
  const cost = (q, x, y, z) => q[0] * x * x + 2 * q[1] * x * y + 2 * q[2] * x * z + 2 * q[3] * x + q[4] * y * y + 2 * q[5] * y * z + 2 * q[6] * y + q[7] * z * z + 2 * q[8] * z + q[9];
  const q = new Float64Array(10), best = [0, 0, 0, 0];
  function weigh(a, b) {
    for (let i = 0; i < 10; i++) q[i] = Q[a * 10 + i] + Q[b * 10 + i];
    const w = W[a] + W[b] || 1e-12, ax = P[a * 3], ay = P[a * 3 + 1], az = P[a * 3 + 2], bx = P[b * 3], by = P[b * 3 + 1], bz = P[b * 3 + 2];
    const L = (ax - bx) ** 2 + (ay - by) ** 2 + (az - bz) ** 2;
    best[3] = Infinity;
    const c00 = q[4] * q[7] - q[5] * q[5], c01 = q[2] * q[5] - q[1] * q[7], c02 = q[1] * q[5] - q[2] * q[4], det = q[0] * c00 + q[1] * c01 + q[2] * c02;
    const reach = L * 1.2;
    if (abs(det) > 1e-9 * w * w * w) {
      const c11 = q[0] * q[7] - q[2] * q[2], c12 = q[1] * q[2] - q[0] * q[5], c22 = q[0] * q[4] - q[1] * q[1];
      const x = -(c00 * q[3] + c01 * q[6] + c02 * q[8]) / det, y = -(c01 * q[3] + c11 * q[6] + c12 * q[8]) / det, z = -(c02 * q[3] + c12 * q[6] + c22 * q[8]) / det;
      const mx = (ax + bx) / 2, my = (ay + by) / 2, mz = (az + bz) / 2;
      if ((x - mx) ** 2 + (y - my) ** 2 + (z - mz) ** 2 < reach) { best[0] = x; best[1] = y; best[2] = z; best[3] = max(0, cost(q, x, y, z)) / w; }
    }
    if (best[3] === Infinity) for (const t of [0.5, 0, 1]) {
      const x = ax + (bx - ax) * t, y = ay + (by - ay) * t, z = az + (bz - az) * t, c = max(0, cost(q, x, y, z)) / w;
      if (c < best[3]) { best[0] = x; best[1] = y; best[2] = z; best[3] = c; }
    }
    best[3] += L * 2e-5;      // short edges first, so the triangles stay well shaped
    return best[3];
  }
  // heap of [cost, a, b, stamp a + stamp b]
  const H = []; const up = i => { const e = H[i]; while (i > 0) { const p = i - 1 >> 1; if (H[p][0] <= e[0]) break; H[i] = H[p]; i = p; } H[i] = e; };
  const down = i => { const e = H[i], n = H.length; for (; ;) { let c = 2 * i + 1; if (c >= n) break; if (c + 1 < n && H[c + 1][0] < H[c][0]) c++; if (H[c][0] >= e[0]) break; H[i] = H[c]; i = c; } H[i] = e; };
  for (const e of edge.keys()) { const a = floor(e / nv), b = e - a * nv; H.push([weigh(a, b), a, b, 0]); }
  for (let i = (H.length >> 1) - 1; i >= 0; i--) down(i);
  const limit = error * error;
  let left = nf;
  const mark = new Int32Array(nv).fill(-1); let round = 0;
  while (H.length) {
    const e = H[0], last = H.pop(); if (H.length) { H[0] = last; down(0); }
    const [c, a, b, s] = e;
    if (dead[a] || dead[b] || stamp[a] + stamp[b] !== s) continue;
    if (c > limit && left <= most) break;
    if (left <= most && c > limit) break;
    // both ends may share only the two neighbours of the edge
    round++;
    let shared = 0, faces = 0;
    for (const i of at[a]) if (alive[i]) for (let k = 0; k < 3; k++) { const v = F[i * 3 + k]; if (v !== a) mark[v] = round; }
    const seen = new Set();
    for (const i of at[b]) if (alive[i]) { let has = false; for (let k = 0; k < 3; k++) { const v = F[i * 3 + k]; if (v === a) has = true; else if (v !== b && mark[v] === round && !seen.has(v)) { seen.add(v); shared++; } } if (has) faces++; }
    if (shared !== faces || faces === 0) continue;
    weigh(a, b);
    const nxp = best[0], nyp = best[1], nzp = best[2];
    let ok = true;
    for (const [v, o] of [[a, b], [b, a]]) {
      for (const i of at[v]) {
        if (!alive[i]) continue;
        const i0 = F[i * 3], i1 = F[i * 3 + 1], i2 = F[i * 3 + 2];
        if (i0 === o || i1 === o || i2 === o) continue;
        const [n0] = face(P, F, i * 3), ox = P[v * 3], oy = P[v * 3 + 1], oz = P[v * 3 + 2];
        P[v * 3] = nxp; P[v * 3 + 1] = nyp; P[v * 3 + 2] = nzp;
        const [n1] = face(P, F, i * 3);
        P[v * 3] = ox; P[v * 3 + 1] = oy; P[v * 3 + 2] = oz;
        const l0 = sqrt(n0[0] ** 2 + n0[1] ** 2 + n0[2] ** 2), l1 = sqrt(n1[0] ** 2 + n1[1] ** 2 + n1[2] ** 2);
        if (n0[0] * n1[0] + n0[1] * n1[1] + n0[2] * n1[2] < 0.35 * l0 * l1 || l1 < 1e-13) { ok = false; break; }
      }
      if (!ok) break;
    }
    if (!ok) continue;
    P[a * 3] = nxp; P[a * 3 + 1] = nyp; P[a * 3 + 2] = nzp;
    for (let i = 0; i < 10; i++) Q[a * 10 + i] += Q[b * 10 + i]; W[a] += W[b];
    dead[b] = 1; stamp[a]++;
    for (const i of at[b]) {
      if (!alive[i]) continue;
      const o = i * 3;
      if (F[o] === a || F[o + 1] === a || F[o + 2] === a) { alive[i] = 0; left--; continue; }
      for (let k = 0; k < 3; k++) if (F[o + k] === b) F[o + k] = a;
      at[a].push(i);
    }
    at[a] = at[a].filter(i => alive[i]); at[b] = [];
    round++;
    for (const i of at[a]) for (let k = 0; k < 3; k++) { const v = F[i * 3 + k]; if (v !== a && mark[v] !== round) { mark[v] = round; H.push([weigh(a, v), a, v, stamp[a] + stamp[v]]); up(H.length - 1); } }
  }
  const T = []; for (let i = 0; i < nf; i++) if (alive[i]) T.push(F[i * 3], F[i * 3 + 1], F[i * 3 + 2]);
  return pack({ pos: P, tri: Int32Array.from(T) });
}

/** how things feel at a vertex: its normal from the shape itself */
export function normals(P, f, e) {
  const N = new Float32Array(P.length);
  for (let i = 0; i < P.length; i += 3) {
    const x = P[i], y = P[i + 1], z = P[i + 2];
    const gx = f(x + e, y, z) - f(x - e, y, z), gy = f(x, y + e, z) - f(x, y - e, z), gz = f(x, y, z + e) - f(x, y, z - e), l = sqrt(gx * gx + gy * gy + gz * gz) || 1;
    N[i] = gx / l; N[i + 1] = gy / l; N[i + 2] = gz / l;
  }
  return N;
}

const DIRS = Array.from({ length: 44 }, (_, i) => { const y = 1 - (i + 0.5) / 22, r = sqrt(1 - y * y), a = i * 2.39996; return [r * Math.cos(a), y, r * Math.sin(a)]; });
/** how much of the sky a point sees (soft shade in every fold and under the chin) */
export function shade(P, N, scene, reach = 0.42) {
  const A = new Float32Array(P.length / 3);
  for (let i = 0; i < A.length; i++) {
    const nx = N[i * 3], ny = N[i * 3 + 1], nz = N[i * 3 + 2], ox = P[i * 3] + nx * 0.008, oy = P[i * 3 + 1] + ny * 0.008, oz = P[i * 3 + 2] + nz * 0.008;
    let sum = 0, all = 0;
    for (const d of DIRS) {
      const w = nx * d[0] + ny * d[1] + nz * d[2];
      if (w < 0.08) continue;
      all += w;
      let t = 0.012, open = 1;
      for (let s = 0; s < 14 && t < reach; s++) {
        const e = scene(ox + d[0] * t, oy + d[1] * t, oz + d[2] * t);
        if (e < 0.0015) { open = 0.75 * (t / reach) ** 0.7; break; }
        t += max(e, 0.008);
      }
      sum += w * open;
    }
    A[i] = all ? sum / all : 1;
  }
  return A;
}
