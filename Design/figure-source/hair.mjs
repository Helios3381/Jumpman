// Hairstyles in the manner of the first version: smooth and simple, but combed. Built round the origin of the head.
import * as S from './sdf.mjs';
import * as B from './body.mjs';
import { sweep, together } from './sweep.mjs';
const { sin, cos, sqrt, min, max, abs, PI, atan2, exp } = Math, D = PI / 180;

/** hair that runs like meridians towards (or away from) one point of the head: where it is gathered, or the crown */
function combing(sk, yaw, pitch, away = false) {
  const C = sk.C, a = sk.dir(yaw, pitch), u = S.norm(S.cross(a, abs(a[1]) > 0.9 ? [1, 0, 0] : [0, 1, 0])), v = S.cross(a, u), k = away ? -1 : 1;
  return {
    psi: (x, y, z) => { x -= C[0]; y -= C[1]; z -= C[2]; return atan2(x * v[0] + y * v[1] + z * v[2], x * u[0] + y * u[1] + z * u[2]); },
    near: (x, y, z) => { x -= C[0]; y -= C[1]; z -= C[2]; const l = sqrt(x * x + y * y + z * z) || 1; return (x * a[0] + y * a[1] + z * a[2]) / l; },
    flow: (x, y, z) => [(a[0] * 0.4 + C[0] - x) * k, (a[1] * 0.4 + C[1] - y) * k, (a[2] * 0.4 + C[2] - z) * k],
  };
}
/** broad rounded strands side by side: 1 in the middle of a strand, 0 between two */
const strands = (psi, n, seed = 0) => { const s = sin(PI * (psi / (2 * PI) * n + 0.22 * sin(psi * 2 + seed))); return (sqrt(s * s + 0.05) - 0.2236) / 0.8011; };

/** field lines from a spring to a drain (both points of the head), with a constant drift */
function stream(sk, from, to, drift = [0, 0, 0], pull = 1) {
  const a = sk.on(...from), b = to && sk.on(...to);
  return (x, y, z) => {
    let p = [x - a[0], y - a[1], z - a[2]], l = S.dot(p, p) + 0.004, f = S.add(S.mul(p, 1 / l), drift);
    if (b) { p = [b[0] - x, b[1] - y, b[2] - z]; l = S.dot(p, p) + 0.004; f = S.add(f, S.mul(p, pull / l)); }
    return f;
  };
}
/** one direction passes into another where k goes from 1 to 0 */
function both(a, b, k) { return (x, y, z) => { const w = k(x, y, z), p = S.norm(a(x, y, z)), q = S.norm(b(x, y, z)), e = S.dot(p, q) < 0 ? -1 : 1; return p.map((v, i) => v * w * e + q[i] * (1 - w)); }; }
/** the direction of the hair: every lock counts by its nearness, so that the sheen flows from one into the next */
function flowOf(list, base) {
  return (x, y, z) => {
    let g = S.norm(base(x, y, z)), w = 0.16, sx = g[0] * w, sy = g[1] * w, sz = g[2] * w;
    for (const q of list) { if (!q.flow || S.away(q.b, x, y, z) > 0.03) continue; const d = q.f(x, y, z); if (d > 0.03) continue; const k = exp(-max(d, -0.02) / 0.007); g = S.norm(q.flow(x, y, z)); const e = g[0] * sx + g[1] * sy + g[2] * sz < 0 ? -k : k; sx += g[0] * e; sy += g[1] * e; sz += g[2] * e; }
    return [sx, sy, sz];
  };
}

// ------------------------------------------------------------------ groom
/** short and close at the sides, fuller on top; neat = combed up from the forehead */
export function his(sk, neat) {
  const L = (...p) => B.lock(sk, p), list = [], c = combing(sk, 176, 62, true);
  const line = B.hairline([[0, neat ? 33 : 36], [30, neat ? 29 : 29], [50, 20], [62, 9], [69, -5], [74, -13], [78, -14], [83, -7], [89, 3], [95, 7], [102, 5], [108, -4], [115, -16], [126, -28], [150, -33], [180, -34]]);
  const cap = B.cap(sk, line, (yaw, p, x, y, z) => 0.018 + 0.030 * S.smooth(-30, 40, p) - 0.0045 * (1 - strands(c.psi(x, y, z), 13, 1)) * S.smooth(0.97, 0.75, c.near(x, y, z)), 0.018);
  if (!neat) {
    // the fringe falls over the forehead to one side
    list.push(
      L([-40, 62, .016, .050, .030], [-28, 54, .036, .078, .040], [-12, 41, .042, .080, .040], [1, 27, .036, .062, .034], [10, 13, .022, .016, .016]),
      L([-34, 74, .020, .056, .034], [-4, 64, .044, .088, .044], [20, 47, .049, .088, .044], [35, 29, .040, .066, .036], [44, 12, .023, .016, .016]),
      L([-12, 84, .022, .056, .034], [34, 70, .046, .088, .044], [52, 49, .049, .088, .043], [64, 28, .040, .064, .036], [71, 8, .022, .016, .016]),
      L([-42, 66, .018, .050, .032], [-55, 51, .036, .074, .038], [-63, 31, .036, .066, .034], [-69, 11, .022, .016, .016]));
  } else {
    list.push(
      L([-32, 38, .012, .044, .022], [-27, 46.5, .030, .064, .034], [-12, 59.5, .045, .078, .040], [28, 73, .042, .072, .038], [66, 68, .032, .050, .030], [90, 58, .022, .012, .012]),
      L([-9, 41, .012, .050, .024], [-3, 48.5, .034, .072, .036], [15, 57.5, .048, .080, .040], [46, 62, .042, .072, .037], [74, 53, .030, .048, .029], [92, 42, .020, .012, .012]),
      L([15, 38, .012, .048, .024], [21, 44.5, .031, .068, .035], [37, 51.5, .041, .074, .038], [60, 51, .036, .066, .035], [80, 40, .026, .044, .027], [94, 29, .018, .012, .012]),
      L([38, 32, .010, .042, .022], [45, 37.5, .025, .058, .032], [59, 41.5, .032, .064, .035], [76, 38, .027, .054, .031], [88, 28, .020, .034, .023], [97, 20, .016, .010, .010]),
      L([-37, 39, .010, .036, .022], [-47, 41, .024, .054, .030], [-62, 37, .030, .060, .033], [-77, 30, .025, .050, .029], [-89, 20, .018, .030, .021], [-97, 14, .015, .010, .010]));
  }
  return { skull: sk.s, s: S.join(0.022, cap, ...list), flow: neat ? both(stream(sk, [-34, 30], [176, 62], [0, 0, -.6]), stream(sk, [172, 66], null, [0, -1.6, 0]), (x, y, z) => S.smooth(-.10, .10, x) * S.smooth(.36, .50, y)) : stream(sk, [172, 66], null, [0, -1.6, 0]) };
}

// ------------------------------------------------------------------ bride: parted at the side, combed close to the head and gathered low at the back
export const KNOT = { yaw: 150, pitch: -22 };
export function gathered(sk, { wisps = 1, knot = null, fringe = false } = {}) {
  const [kY, kP] = knot ?? [KNOT.yaw, KNOT.pitch], L = (...p) => B.lock(sk, p), list = [], c = combing(sk, kY, kP), P = -25;
  const line = B.hairline([[0, 37], [14, 34.5], [28, 27.5], [42, 17], [54, 4.5], [64, -5.5], [74, -13], [82, -14], [91, -7], [101, -9], [111, -20], [128, -31], [152, -40], [180, -41]],
    [[0, 37], [14, 40], [26, 40.5], [36, 32], [46, 16], [55, 2.5], [64, -7.5], [73, -14], [82, -15], [92, -7], [103, -10], [114, -22], [132, -34], [180, -41]]);
  if (fringe) return fringed(sk, L, c, [kY, kP]);
  const cap = B.cap(sk, line, (yaw, p, x, y, z) => {
    const t = c.near(x, y, z);
    return 0.022 + 0.036 * S.smooth(-16, 66, p) - 0.0050 * (1 - strands(c.psi(x, y, z), 13, 2)) * S.smooth(0.97, 0.80, abs(t));
  }, 0.018);
  // the large sweep over the forehead to the ribbon's side, and the small one on the other
  const wide = L([P + 1, 51, .004, .036, .018], [-4, 44.5, .024, .078, .032], [24, 32.5, .034, .094, .036], [50, 13.5, .034, .085, .035], [74, -3.5, .027, .060, .029], [104, -14, .020, .040, .024], [132, -21, .014, .022, .018]);
  const slim = L([P - 1, 51, .004, .034, .018], [-39, 38, .024, .066, .030], [-54, 16, .031, .070, .033], [-74, -4.5, .025, .052, .027], [-104, -14, .019, .036, .022], [-136, -22, .014, .020, .016]);
  list.push(wide, slim);
  const hair = S.join(0.026, cap, ...list), W = (...p) => { const C = sk.C; return sweep(p.map(q => [...sk.on(q[0], q[1], q[2]), q[3], q[4]]), q => [q[0] - C[0], (q[1] - C[1]) * 0.8, q[2] - C[2]], { n: 14, around: 6 }); };
  // soft loose strands frame the face
  const fine = !wisps ? [] : [
    W([60, 16, .020, .024, .012], [66, 0, .024, .026, .012], [69, -16, .019, .022, .010], [67, -31, .016, .0155, .008], [60, -44, .016, .0085, .006], [51, -53, .017, .003, .003]),
    W([-60, 16, .020, .022, .012], [-66, 0, .024, .024, .012], [-69, -16, .019, .020, .010], [-67, -30, .016, .014, .008], [-61, -42, .016, .0078, .006], [-53, -50, .017, .003, .003])];
  return { skull: sk.s, s: hair, wisps: fine.length ? together(...fine) : null, flow: stream(sk, [P, 64], [kY, kP], [0, -0.6, 0]), at: lift => sk.on(kY, kP, lift) };
}
/** directions that never oppose each other, one passing into the other */
const into = (a, b, k) => (x, y, z) => { const w = k(x, y, z), p = S.norm(a(x, y, z)), q = S.norm(b(x, y, z)); return p.map((v, i) => v * w + q[i] * (1 - w)); };
/** a short, light straight fringe that ends above the brows and leaves the face free; behind it the hair is gathered as before */
function fringed(sk, L, back, [kY, kP]) {
  const E = 12.5, crown = [-6, 66], front = combing(sk, ...crown, true);
  const near = [[0, E], [16, E - .2], [30, E - 1], [42, E - 2.8], [51, E - 6.5], [58, E - 12], [66, -7], [74, -12], [82, -13.5], [91, -7], [101, -9], [111, -20], [128, -31], [152, -40], [180, -41]];
  const line = B.hairline(near), cap = B.cap(sk, line, (yaw, p, x, y, z) => {
    const w = S.smooth(-.04, .10, x), a = 1 - strands(front.psi(x, y, z), 17, 1.2), b = 1 - strands(back.psi(x, y, z), 13, 2);
    return .022 + .034 * S.smooth(-16, 66, p) - S.lerp(.0050 * b * S.smooth(.97, .80, abs(back.near(x, y, z))), .0050 * a * S.smooth(.97, .72, front.near(x, y, z)), w);
  }, .016);
  // broad flat locks give the fringe its body, thin towards the edge
  const list = []; for (const e of [1, -1]) for (const a of [9, 27, 43]) list.push(L([e * a * .5, 60, .008, .036, .016], [e * a * .8, 46, .024, .066, .022], [e * a * .97, 31, .029, .066, .022], [e * a * 1.01, E + 13, .026, .062, .019], [e * a * 1.01, E + 7 - a * .05, .022, .054, .014]));
  const s = S.join(.026, cap, ...list);
  return { skull: sk.s, s, wisps: null, flow: into(stream(sk, crown, null, [0, -1.5, 0]), back.flow, (x, y, z) => S.smooth(-.08, .10, x)), at: lift => sk.on(kY, kP, lift) };
}
/** a low ponytail; at = the knot (space of the body) */
export function tail(at, k = 1) {
  const [x, y, z] = at, q = (a, b, c, w, t) => [x + a * k, y + b * k, z + c * k, w * k, t * k];
  return B.tress([q(.02, .012, .01, .028, .028), q(-.036, -.012, -.010, .042, .038), q(-.080, -.080, -.018, .066, .054), q(-.080, -.176, -.018, .074, .058), q(-.050, -.270, -.010, .062, .048), q(-.044, -.345, -.004, .040, .031), q(-.074, -.408, -.004, .008, .008)], (p, t) => [-0.8, 0.15, -0.6], { n: 20, grooves: 2, deep: 0.12 });
}
/** a soft bow and its two long ends; n = where it looks */
export function ribbon(c, n, k = 1) {
  n = S.norm(n); const up = [0, 1, 0], a = S.norm(S.cross(up, n)), b = S.cross(n, a), out = 0.026, P = (u, v, w = 0) => [0, 1, 2].map(i => c[i] + (a[i] * u + b[i] * v + n[i] * w) * k);
  const loop = e => S.strand([[...P(e * .006, .002, .006), .013 * k, .012 * k], [...P(e * .034, .020, .016), .030 * k, .019 * k], [...P(e * .074, .038, .014), .046 * k, .021 * k], [...P(e * .106, .044, .002), .040 * k, .016 * k], [...P(e * .120, .043, -.006), .020 * k, .011 * k]], n, { n: 10, grooves: 1, deep: 0.3 });
  const end = (e, l) => sweep([[...P(e * .006, -.004, .006), .012 * k, .0048 * k], [...P(e * .030, -.052 * l, .018 + out * .6), .022 * k, .0048 * k], [...P(e * .024, -.130 * l, .008 + out), .027 * k, .0048 * k], [...P(e * .050, -.210 * l, .018 + out), .028 * k, .0048 * k], [...P(e * .040, -.285 * l, .006 + out), .025 * k, .0045 * k]], () => n, { n: 12, around: 6, box: .5 });
  return { bow: S.join(0.004, loop(1), loop(-1), S.egg(P(0, .004, .016), [.019 * k, .022 * k, .019 * k])), ends: together(end(1, 1), end(-1, 1.12)) };
}
/** a low bun, twisted once round itself */
export function bun(c, r, n = [-0.8, -0.1, -0.55]) {
  n = S.norm(n); const u = S.norm(S.cross(n, [0, 1, 0])), v = S.cross(n, u), base = S.egg(c, [r, r * 0.96, r]);
  const s = S.shape((x, y, z) => { const p = [x - c[0], y - c[1], z - c[2]], a = atan2(S.dot(p, v), S.dot(p, u)), h = S.dot(p, n) / r, q = sqrt(max(0, 1 - h * h)); return base.f(x, y, z) + 0.012 * (1 - strands(a + q * 2.6, 6, 0)) * S.smooth(-0.9, -0.3, h) * S.smooth(1.02, 0.9, h); }, S.grow(base.b, 0.005));
  s.flow = (x, y, z) => S.cross(n, [x - c[0], y - c[1], z - c[2]]);
  return s;
}
