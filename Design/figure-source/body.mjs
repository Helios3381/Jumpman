// Heads, hands, shoes, limbs: what all figures have in common. Round and simple, like the first version of the game.
import * as S from './sdf.mjs';
const { sin, cos, sqrt, min, max, abs, PI, atan2 } = Math;
const D = PI / 180;

export function bones({ hip, leg, knee, waist, shoulder, wide, elbow, head, tail = [-0.27, 0.2, 0] }) {
  return [
    ['body', null, [0, 0, 0]], ['hip', 'body', [0, hip, 0]],
    ['legL', 'hip', [0, 0, -leg]], ['kneeL', 'legL', [0, -knee, 0]], ['legR', 'hip', [0, 0, leg]], ['kneeR', 'legR', [0, -knee, 0]],
    ['torso', 'body', [0, waist, 0]],
    ['sideL', 'torso', [0, shoulder - waist, -wide]], ['armL', 'sideL', [0, 0, 0]], ['elbowL', 'armL', [0, -elbow, 0]],
    ['sideR', 'torso', [0, shoulder - waist, wide]], ['armR', 'sideR', [0, 0, 0]], ['elbowR', 'armR', [0, -elbow, 0]],
    ['head', 'torso', [0, head - waist, 0]], ['look', 'head', [0, 0, 0]], ['tail', 'look', tail],
    ['skirt', 'body', [0, waist, 0]], ['skirtF', 'skirt', [0, 0, 0]], ['skirtB', 'skirt', [0, 0, 0]],
  ];
}

// ------------------------------------------------------------------ the head: a soft ball with full cheeks, standing on the origin
const SHAPES = {
  old: { top: [.362, .296, .284, .281], low: [.036, .210, .232, .200, .188], soft: .11 },
  A: { top: [.358, .298, .284, .286], low: [.036, .226, .244, .180, .206], soft: .11 },
  B: { top: [.352, .300, .284, .290], low: [.036, .230, .250, .170, .218], soft: .11 },
  C: { top: [.348, .302, .284, .296], low: [.032, .240, .262, .160, .240], soft: .11 },
};
export const SHAPE = SHAPES[process.env.FACE ?? 'B'];
export const CHIN = SHAPE.low[1] - SHAPE.low[3];          // how high the chin sits above the origin of the head
export function skull({ wide = 1, tall = 1, cheek = 1, k = 1 } = {}) {
  k *= 1.045; wide *= k; tall *= k;       // large heads
  // a full dome over a short, round face; the chin is soft and sits high
  const Q = SHAPE;
  const top = S.egg([0, Q.top[0] * tall, 0], [Q.top[1] * k, Q.top[2] * tall, Q.top[3] * wide]);
  const low = S.egg([Q.low[0] * k, Q.low[1] * tall, 0], [Q.low[2] * k, Q.low[3] * tall, Q.low[4] * wide * cheek]);
  const s = S.join(Q.soft, top, low), C = [0, 0.335 * tall, 0];
  const dir = (yaw, pitch) => [cos(pitch * D) * cos(yaw * D), sin(pitch * D), -cos(pitch * D) * sin(yaw * D)];
  const memo = new Map();
  const on = (yaw, pitch, lift = 0) => { const v = dir(yaw, pitch), k = yaw.toFixed(2) + '/' + pitch.toFixed(2); let r = memo.get(k); if (r === undefined) memo.set(k, r = S.leave(s, C, v, 0.6)); return [C[0] + v[0] * (r + lift), C[1] + v[1] * (r + lift), C[2] + v[2] * (r + lift)]; };
  return { s, bare: s, C, on, dir, wide, tall, k };
}
export function ear(sk, y = 0.272, k = 1) {
  const p = [-0.022, y * sk.tall, -(S.leave(sk.s, [-0.022, y * sk.tall, 0], [0, 0, -1], 0.6) + 0.006)];
  return S.put(S.minus(S.egg([0, 0, 0], [0.046, 0.058, 0.034]), S.egg([0.006, 0.002, -0.034], [0.026, 0.036, 0.022]), 0.014), p, S.turn(3, 20, -6), k);
}

// ------------------------------------------------------------------ hands and feet
/** a mitten hanging from the wrist: thumb forward */
export function mitt(k = 1) {
  const s = S.join(0.016, S.egg([-0.002, -0.044, 0], [0.046, 0.054, 0.040]), S.tube([[0.022, -0.018, 0, 0.018], [0.045, -0.040, 0.002, 0.0185], [0.050, -0.060, 0.004, 0.016]]), S.tube([[0, 0.02, 0, 0.034], [0, -0.02, 0, 0.036]]));
  return k === 1 ? s : S.put(s, [0, 0, 0], null, k);
}
/** the outline of a sole as a flat body: from the ground up to `high` */
export function sole(len, wide, high, back = 0.42, r = 0.012) {
  const x0 = -len * back + wide, x1 = len * (1 - back) - wide, w = wide - r, h = high / 2 - r;
  return S.shape((x, y, z) => {
    const t = S.clamp((x - x0) / (x1 - x0)), px = x - (x0 + (x1 - x0) * t), k = 0.9 + 0.1 * t;     // a little broader at the toes
    const a = sqrt(px * px + z * z) - w * k, b = abs(y - high / 2) - h;
    return sqrt(max(a, 0) ** 2 + max(b, 0) ** 2) + min(max(a, b), 0) - r;
  }, [-len * back, 0, -wide, len * (1 - back), high, wide]);
}
/** the upper of a round shoe on such a sole */
export function upper(len, wide, high, back = 0.42) {
  const heel = -len * back, toe = len * (1 - back);
  const front = S.egg([toe - wide * 1.12, 0.016, 0], [wide * 1.02, high * 0.74, wide * 0.93]);
  const mid = S.egg([(toe + heel) / 2 - 0.006, 0.02, 0], [len * 0.44, high * 0.80, wide * 0.88]);
  const rear = S.egg([heel + wide * 0.95, 0.03, 0], [wide * 0.9, high * 0.98, wide * 0.84]);
  return S.common(S.join(0.045, front, mid, rear), S.above(0.008), 0.012);
}

// ------------------------------------------------------------------ hair
/** a chunky lock through points on the head: [yaw, pitch, lift, half width, half thickness] … */
export function lock(sk, pts, o = {}) {
  const p = pts.map(q => [...sk.on(q[0], q[1], q[2]), q[3], q[4]]), C = sk.C;
  return S.strand(p, q => [q[0] - C[0], (q[1] - C[1]) * 0.85 + 0.02, q[2] - C[2]], { n: o.n ?? 12, grooves: o.grooves ?? 0, deep: o.deep ?? 0.1, sharp: o.sharp ?? 2 });
}
export const tress = (pts, out, o = {}) => S.strand(pts, out, { n: o.n ?? 12, grooves: o.grooves ?? 0, deep: o.deep ?? 0.1, sharp: o.sharp ?? 2 });
export function cap(sk, line, thick, edge = 0.03) {
  const R = 0.35 * D, base = sk.bare, C = sk.C;
  return S.shape((x, y, z) => {
    const d = base.f(x, y, z);
    if (d > 0.2) return d - 0.1;
    const yaw = atan2(-(z - C[2]), x - C[0]) / D, h = sqrt((x - C[0]) ** 2 + (z - C[2]) ** 2), pitch = atan2(y - C[1], h) / D;
    return S.smax(d - thick(yaw, pitch, x, y, z), (line(yaw) - pitch) * R, edge);
  }, S.grow(base.b, 0.1));
}
export function hairline(rows, far = null) { const a = S.table(rows), b = far ? S.table(far) : a; return yaw => yaw >= 0 ? a(yaw) : b(-yaw); }

/** three strands plaited along a curve: points [x, y, z, half width] */
export function plait(pts, { turns = 2.4, side = [0, 0, 1], n = 60, fat = 0.58, soft = 0.006 } = {}) {
  const p = S.curve(pts, n), out = [];
  for (let s = 0; s < 3; s++) {
    const q = [];
    for (let i = 0; i <= n; i++) {
      const t = i / n, a = t * turns * 2 * PI + s * 2 * PI / 3, T = S.norm(S.sub(p[min(n, i + 1)], p[max(0, i - 1)])), B = S.norm(S.sub(side, S.mul(T, S.dot(side, T)))), N = S.cross(T, B), w = p[i][3];
      const u = sin(a) * 0.56, v = sin(2 * a) * 0.30;
      q.push([p[i][0] + (B[0] * u + N[0] * v) * w, p[i][1] + (B[1] * u + N[1] * v) * w, p[i][2] + (B[2] * u + N[2] * v) * w, w * fat]);
    }
    out.push(S.tube(q));
  }
  return S.join(soft, ...out);
}
/** a flat band lying on another shape: points round it, pushed out from the axis (x0, z0) */
export function band(base, pts, half, fat, { lift = 0.004, n = 40, axis = [0, 0] } = {}) {
  const q = S.curve(pts, n).map(p => { const c = [axis[0], p[1], axis[1]], d = S.norm([p[0] - c[0], 0, p[2] - c[2]]), r = S.leave(base, c, d, 0.8); return [c[0] + d[0] * (r + lift), p[1], c[2] + d[2] * (r + lift), half, fat]; });
  return S.strand(q, p => S.slope(base.f, p[0], p[1], p[2], 0.006), { n: q.length });
}
/** a small flower: petals round a centre, looking along `n` */
export function blossom(at, n, r, { petals = 5, cup = 0.35, fat = 0.36, turn = 0, deep = 0.2 } = {}) {
  n = S.norm(n); const u = S.norm(S.cross(n, abs(n[1]) > 0.9 ? [1, 0, 0] : [0, 1, 0])), v = S.cross(n, u), list = [];
  for (let i = 0; i < petals; i++) {
    const a = turn + i * 2 * PI / petals, d = S.add(S.mul(u, cos(a)), S.mul(v, sin(a))), tip = S.norm(S.add(d, S.mul(n, cup)));
    const c = S.add(at, S.mul(tip, r * 0.55));
    list.push(S.strand([[...S.add(at, S.mul(tip, r * 0.08)), r * 0.2, r * deep * 0.8], [...c, r * fat, r * deep], [...S.add(at, S.mul(tip, r * 0.86)), r * fat * 0.92, r * deep], [...S.add(at, S.mul(tip, r)), r * fat * 0.5, r * deep * 0.7]], S.sub(n, S.mul(tip, S.dot(n, tip))), { n: 7 }));
  }
  return { petals: S.join(r * 0.05, ...list), heart: S.ball(S.add(at, S.mul(n, r * 0.24)), r * 0.24) };
}
