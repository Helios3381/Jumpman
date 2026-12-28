// What the figures share: measures, colours, which bone carries what, and the plain parts of a body.
import * as S from './sdf.mjs';
import * as B from './body.mjs';
import * as H from './hair.mjs';
import { skeleton } from './rig.mjs';
import { sweep, together, mirrored, onto } from './sweep.mjs';
const { sin, cos, sqrt, min, max, abs, PI, atan2 } = Math;
export const D = PI / 180, AWAY = 26;      // while they are sculpted the arms stand off from the body
export const BIND = { sideL: [AWAY, 0, 0], sideR: [-AWAY, 0, 0] }, REST = { sideL: [10, 0, 0], sideR: [-10, 0, 0] };

/** the chin of a round face sits high: the head comes down by almost as much, so that the neck stays short but a collar can still be seen */
export const LOWER = (B.CHIN - .010) * .80;
export const HIS = { hip: 0.72, leg: 0.098, knee: 0.335, waist: 0.74, shoulder: 1.132, wide: 0.166, elbow: 0.185, head: 1.270 - LOWER };
export const HERS = { hip: 0.68, leg: 0.084, knee: 0.32, waist: 0.80, shoulder: 1.050, wide: 0.130, elbow: 0.17, head: 1.165 - LOWER };
export const SKIN_M = '#F2C6A6', SKIN_W = '#FAD9C6', HAIR_M = '#463229', HAIR_W = '#523A30';

// ------------------------------------------------------------------ which bone carries what
export const near = (dim, e) => [0, dim.shoulder, e * dim.wide];
export const armPoint = (dim, e, s, x = 0) => [x, dim.shoulder - cos(AWAY * D) * s, e * (dim.wide + sin(AWAY * D) * s)];
export const armDir = e => [0, -cos(AWAY * D), e * sin(AWAY * D)], armTurn = e => S.turn(-e * AWAY, 0, 0);
export const along = (dim, e, y, z) => (y - dim.shoulder) * -cos(AWAY * D) + (z - e * dim.wide) * e * sin(AWAY * D);
export const hang = {
  look: () => ['look'], torso: () => ['torso'], tail: () => ['tail'],
  arm: (dim, e) => { const n = e < 0 ? 'L' : 'R'; return (x, y, z) => ['arm' + n, 'elbow' + n, S.smooth(dim.elbow - 0.045, dim.elbow + 0.045, along(dim, e, y, z))]; },
  /** a garment with sleeves: the share follows from which one is nearer, body or sleeve; hem = [from, to, share of the legs] */
  sleeved: (dim, body, sleeves, hem = null) => (x, y, z) => {
    const e = z < 0 ? 0 : 1, n = e ? 'R' : 'L', a = S.smooth(-0.045, 0.055, body.f(x, y, z) - sleeves[e].f(x, y, z));
    if (a > 0.001) { const k = S.smooth(dim.elbow - 0.045, dim.elbow + 0.045, along(dim, e ? 1 : -1, y, z)); return k > 0.001 && a > 0.98 ? ['arm' + n, 'elbow' + n, k] : ['torso', 'arm' + n, a]; }
    return hem && y < hem[0] ? ['torso', 'leg' + n, hem[2] * S.smooth(hem[0], hem[1], y) * S.smooth(0, 0.08, abs(z))] : ['torso'];
  },
  leg: dim => (x, y, z) => { const n = z < 0 ? 'L' : 'R', k = dim.hip - dim.knee, b = S.smooth(k + 0.05, k - 0.05, y); if (b > 0) return ['leg' + n, 'knee' + n, b];
    // hip, left and right leg together: the two that count most
    const s = S.smooth(dim.hip + 0.03, dim.hip - 0.10, y), w = S.smooth(-0.04, 0.04, z), q = [['hip', 1 - s], ['legL', s * (1 - w)], ['legR', s * w]].sort((a, b) => b[1] - a[1]);
    return [q[0][0], q[1][0], q[1][1] / (q[0][1] + q[1][1])]; },
  foot: (x, y, z) => ['knee' + (z < 0 ? 'L' : 'R')],
};

export const raise = (m, y) => { for (let i = 1; i < m.pos.length; i += 3) m.pos[i] += y; return m; };
export const lift = (dim, a) => S.put(a, [0, dim.head, 0]);
export const headUv = (dim, k) => (x, y, z) => [(z / k + 0.32) / 0.64, (y - dim.head) / k / 0.64];
export function head(dim, sk, skin, ears) {
  return { name: 'head', s: lift(dim, ears ? S.join(0.012, sk.s, ...S.pair(ears)) : sk.s), mat: 'face', color: skin, h: 0.0125, err: 0.0006, hold: hang.look, uv: headUv(dim, sk.k), amount: x => S.smooth(-0.02, 0.05, x), soft: 0.004 };      // the painted face ends at the sides
}
export const strands = (name, s, tone, flow, more = {}) => ({ name, s, mat: 'hair', color: tone, amount: 0.42, h: 0.0095, err: 0.0008, soft: 0.004, hold: hang.look, flow, ...more });
export const hairOf = (dim, style, tone) => strands('hair', lift(dim, style.s), tone, (x, y, z) => style.flow(x, y - dim.head, z), { under: [lift(dim, style.skull)], deep: 0.020 });
/** a round ring, thinner than wide if wanted */
export function hoop(c, axis, R, r, n = 20, around = 6, flat = 1) {
  axis = S.norm(axis); const u = S.norm(S.cross(axis, Math.abs(axis[2]) > .99 ? [0, 1, 0] : [0, 0, 1])), v = S.cross(axis, u), q = []; for (let i = 0; i < n; i++) { const a = i / n * 2 * PI; q.push([0, 1, 2].map(k => c[k] + (u[k] * cos(a) + v[k] * sin(a)) * R).concat([r, r * flat])); }
  return sweep(q, p => S.sub(p, c), { n, around, closed: true, curve: false });
}
export const cordOf = (pts, r, n, around = 6) => sweep(pts.map(q => [...q, r, r]), () => [0.31, 0.2, 0.93], { n, around, tip: r * .7, end: r * .7 });
/** bare arms with mittens */
export function arms(dim, skin, { r, reach, k = 1, from = -0.02, top = 0, under = top ? [] : ['tee'] }) {
  return [-1, 1].map(e => ({ name: e < 0 ? 'armL' : 'armR', mat: 'skin', color: skin, h: 0.011, err: 0.0006, open: .45, hold: hang.arm(dim, e), under, deep: 0.028,
    s: S.join(0.014, S.tube([[...armPoint(dim, e, from), top || r[0]], ...(top ? [[...armPoint(dim, e, reach * .34), r[0]]] : []), [...armPoint(dim, e, reach * 0.55), r[1]], [...armPoint(dim, e, reach), r[2]]], 8), S.put(B.mitt(k), armPoint(dim, e, reach), armTurn(e))) }));
}
/** a sleeve: rows of [distance from the shoulder, radius], cut straight at `end` with a shallow hollow round the arm */
export function sleeve(dim, e, rows, end, hollow) {
  const c = armPoint(dim, e, end), d = armDir(e), t = S.tube(rows.map(q => [...armPoint(dim, e, q[0]), q[1]]), 8);
  const s = S.common(t, S.where((x, y, z) => (y - c[1]) * d[1] + (z - c[2]) * d[2]), 0.014);
  return hollow ? S.minus(s, S.tube([[...armPoint(dim, e, end + hollow - 0.016), hollow], [...armPoint(dim, e, end + 0.2), hollow]]), 0.010) : s;
}
export function sneakers(dim, at, len, wide, high, tone, soleTone, under) {
  const out = [];
  for (const e of [-1, 1]) {
    const n = e < 0 ? 'L' : 'R', p = [at[0], 0, e * at[2]], up = B.upper(len, wide, high);
    out.push({ name: 'shoe' + n, s: S.put(up, p), mat: 'plain', amount: 0.22, color: tone, h: 0.010, hold: hang.foot, under: ['sole' + n, ...under.map(u => u.replace('*', n))], deep: 0.008 });
    out.push({ name: 'sole' + n, s: S.put(B.sole(len * 1.055, wide * 1.09, high * 0.31), p), mat: 'plain', amount: 0.12, color: soleTone, h: 0.010, hold: hang.foot });
  }
  return out;
}

