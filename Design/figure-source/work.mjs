// Turns the pieces of a figure into meshes, several at a time.
import { Worker, isMainThread, parentPort, workerData } from 'node:worker_threads';
import { fileURLToPath } from 'node:url';
import { surface, strip, simplify, settle, normals, shade } from './mesh.mjs';
import { away, hex, linear, unite, grow } from './sdf.mjs';
import { smoothNormals } from './sweep.mjs';
import { FULL, widen, joints } from './full.mjs';
const { min, max, abs } = Math;
const INF = 1e9, SLIM = !!process.env.SLIM;      // SLIM=1: as sculpted, to compare

export const MATS = { plain: 0, skin: 1, face: 2, hair: 3, cloth: 4, knit: 5, denim: 6, suit: 7, silk: 8, lace: 9, leather: 10, gold: 11, pearl: 12, tulle: 13, glass: 14, petal: 15 };

/** the whole figure as one shape, for the soft shade */
function sceneOf(fig, without = []) {
  const all = fig.pieces.filter(p => !p.sheer && !p.noShade && p.s && !without.includes(p.name)), F = all.map(p => p.s.f), B = all.map(p => p.s.b), box = grow(unite(B), 0.02), n = F.length;
  return (x, y, z) => {
    const far = away(box, x, y, z);
    if (far > 0.05) return far;
    let d = INF;
    for (let i = 0; i < n; i++) { if (away(B[i], x, y, z) >= d) continue; const e = F[i](x, y, z); if (e < d) d = e; }
    return d;
  };
}

export function make(fig, p, scene) {
  const t0 = performance.now();
  if (p.mesh && p.mesh.volume < 0) for (let i = 0; i < p.mesh.tri.length; i += 3) { const a = p.mesh.tri[i + 1]; p.mesh.tri[i + 1] = p.mesh.tri[i + 2]; p.mesh.tri[i + 2] = a; }
  const h = p.h ?? 0.012, f = p.s?.f;
  let m = p.mesh ?? surface(p.s, h);
  const raw = m.tri.length / 3;
  // what lies inside other pieces is never seen
  const others = (p.under ?? []).map(q => typeof q === 'string' ? fig.pieces.find(o => o.name === q)?.s : q).filter(Boolean), deep = p.deep ?? 0.012;
  if (!p.mesh && (others.length || p.hide)) m = strip(m, (x, y, z) => (p.hide && p.hide(x, y, z)) || others.some(o => away(o.b, x, y, z) <= 0 && o.f(x, y, z) < -deep));
  if (!m.tri.length) return null;
  if (!p.mesh) { m = simplify(m, p.err ?? 0.0011, p.most ?? 1e9); settle(m.pos, f, h, 2); }
  let P = m.pos, T = m.tri;
  const N = p.mesh ? smoothNormals(m) : normals(P, f, p.soft ?? h * 0.5), A = p.sheer ? new Float32Array(P.length / 3).fill(1) : shade(P, N, p.apart ? sceneOf(fig, p.apart) : scene, p.reach);
  if (p.open) for (let i = 0; i < A.length; i++) A[i] = p.open + (1 - p.open) * A[i];      // never quite dark
  let n = P.length / 3;
  const uv = new Float32Array(n * 2), tan = new Float32Array(n * 3), col = new Float32Array(n * 3), bone = new Uint8Array(n * 2), share = new Float32Array(n), alpha = new Float32Array(n).fill(1);
  const fixed = Array.isArray(p.color) ? p.color : typeof p.color === 'string' ? hex(p.color) : null;
  for (let i = 0; i < n; i++) {
    const x = P[i * 3], y = P[i * 3 + 1], z = P[i * 3 + 2], nn = [N[i * 3], N[i * 3 + 1], N[i * 3 + 2]];
    const c = fixed ?? p.color(x, y, z, nn, m.uv ? m.uv[i * 2] : 0, m.uv ? m.uv[i * 2 + 1] : 0); col[i * 3] = c[0]; col[i * 3 + 1] = c[1]; col[i * 3 + 2] = c[2]; if (c.length > 3) alpha[i] = c[3];
    if (p.mesh && !p.uv) { uv[i * 2] = m.uv[i * 2]; uv[i * 2 + 1] = m.uv[i * 2 + 1]; }
    if (p.uv) { const q = p.uv(x, y, z, nn); uv[i * 2] = q[0]; uv[i * 2 + 1] = q[1]; }
    let t = p.flow ? p.flow(x, y, z, nn) : [0, 1, 0]; const k = t[0] * nn[0] + t[1] * nn[1] + t[2] * nn[2]; t = [t[0] - nn[0] * k, t[1] - nn[1] * k, t[2] - nn[2] * k];
    const l = Math.hypot(...t) || 1; tan[i * 3] = t[0] / l; tan[i * 3 + 1] = t[1] / l; tan[i * 3 + 2] = t[2] / l;
    const w = p.hold(x, y, z); bone[i * 2] = fig.sk.id[w[0]]; bone[i * 2 + 1] = fig.sk.id[w[1] ?? w[0]]; share[i] = w[2] ?? 0;
    if (bone[i * 2] === undefined) throw new Error('bone ' + w);
  }
  let r = { pos: Float32Array.from(P), nor: N, tan, col, ao: A, uv, bone, share, alpha, tri: T };
  if (fig.full) r = widen(fig, fig.full, p, r);
  // where a pattern runs round the body it needs a seam
  if (p.period) r = seam(r, p.period);
  n = r.pos.length / 3;
  r.mat = new Uint8Array(n).fill(MATS[p.mat ?? 'plain']); r.amount = new Float32Array(n).fill(p.amount ?? 0.5);
  if (typeof p.amount === 'function') for (let i = 0; i < n; i++) r.amount[i] = p.amount(r.pos[i * 3], r.pos[i * 3 + 1], r.pos[i * 3 + 2]);
  r.tint = new Uint8Array(n).fill(p.tint ?? 0); r.sheer = !!p.sheer; r.name = p.name; r.stat = { raw, verts: n, tris: r.tri.length / 3, ms: Math.round(performance.now() - t0) };
  return r;
}

function seam(r, period) {
  const n = r.pos.length / 3, twin = new Map(), extra = [];
  for (let i = 0; i < r.tri.length; i += 3) {
    const u = [0, 1, 2].map(k => r.uv[r.tri[i + k] * 2]), hi = max(...u);
    if (hi - min(...u) <= period / 2) continue;
    for (let k = 0; k < 3; k++) if (hi - u[k] > period / 2) { const v = r.tri[i + k]; if (!twin.has(v)) { twin.set(v, n + extra.length); extra.push(v); } r.tri[i + k] = twin.get(v); }
  }
  if (!extra.length) return r;
  const o = { ...r };
  for (const [k, w] of [['pos', 3], ['nor', 3], ['tan', 3], ['col', 3], ['ao', 1], ['uv', 2], ['bone', 2], ['share', 1], ['alpha', 1]]) {
    const a = new r[k].constructor((n + extra.length) * w); a.set(r[k]);
    extra.forEach((v, i) => { for (let j = 0; j < w; j++) a[(n + i) * w + j] = r[k][v * w + j]; });
    o[k] = a;
  }
  extra.forEach((v, i) => { o.uv[(n + i) * 2] += period; });
  return o;
}

const me = fileURLToPath(import.meta.url);
if (!isMainThread && workerData?.sculpt) {
  const { cast } = await import(workerData.from);
  const ready = new Map();
  parentPort.on('message', ({ job, name, piece }) => {
    try {
      if (!ready.has(name)) { const fig = cast[name](); fig.full = SLIM ? null : FULL[name]; ready.set(name, { fig, scene: sceneOf(fig) }); }
      const { fig, scene } = ready.get(name), r = make(fig, fig.pieces[piece], scene);
      parentPort.postMessage({ job, r });
    } catch (e) { parentPort.postMessage({ job, error: `${name}/${piece}: ${e.stack}` }); }
  });
}

/** sculpts figures; only = names of pieces */
export async function sculpt(names, from, { threads = 9, only = null } = {}) {
  const { cast } = await import(from), jobs = [], out = {};
  for (const name of names) {
    if (!cast[name]) throw new Error('no figure ' + name);
    const fig = cast[name](); out[name] = { fig: !SLIM && FULL[name] ? { ...fig, sk: joints(fig, FULL[name]) } : fig, meshes: [] };
    fig.pieces.forEach((p, i) => { if (!only || only.includes(p.name)) jobs.push({ name, piece: i, big: p.mesh ? 0 : (p.s.b[3] - p.s.b[0]) * (p.s.b[4] - p.s.b[1]) * (p.s.b[5] - p.s.b[2]) / (p.h ?? 0.012) ** 2 }); });
  }
  jobs.sort((a, b) => b.big - a.big);
  await new Promise((done, fail) => {
    let next = 0, left = jobs.length; const pool = [];
    const stop = e => { pool.forEach(w => w.terminate()); e ? fail(e) : done(); };
    if (!left) return done();
    for (let i = 0; i < min(threads, jobs.length); i++) {
      const w = new Worker(me, { workerData: { sculpt: true, from } }); pool.push(w);
      const give = () => { if (next < jobs.length) { const j = next++; w.postMessage({ job: j, name: jobs[j].name, piece: jobs[j].piece }); } };
      w.on('message', ({ job, r, error }) => { if (error) return stop(new Error(error)); if (r) out[jobs[job].name].meshes.push({ order: jobs[job].piece, ...r }); if (--left === 0) stop(); else give(); });
      w.on('error', stop); give();
    }
  });
  for (const n of names) out[n].meshes.sort((a, b) => a.order - b.order);
  return out;
}
