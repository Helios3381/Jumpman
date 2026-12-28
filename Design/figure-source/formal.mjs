// Suits and gowns: parts for the wedding, the engagement, and the guests.
import * as S from './sdf.mjs';
import * as B from './body.mjs';
import * as H from './hair.mjs';
import { sweep, together, mirrored, onto, patch, ahead, sheet } from './sweep.mjs';
import { hang, armPoint, armDir, armTurn, arms, hoop, sleeve, SKIN_M, SKIN_W } from './parts.mjs';
const { sin, cos, sqrt, min, max, abs, PI, atan2, pow } = Math, D = PI / 180;
const both = m => together(m, mirrored(m));

/** a pair of trousers down to the shoes */
export function trousers(dim, cloth, { hem = 0.072, w = 1, under = [] } = {}) {
  const hips = S.loft([[dim.hip - .22, .086 * w, .148 * w, 0, .1], [dim.hip - .15, .116 * w, .174 * w, 0, .15], [dim.hip - .06, .143 * w, .184 * w, 0, .2], [dim.hip + .03, .144 * w, .178 * w, 0, .2], [dim.hip + .075, .141 * w, .175 * w, 0, .2]], { round: .02 });
  const legs = [-1, 1].map(e => S.common(S.tube([[0, dim.hip - .05, e * (dim.leg - .006), .098 * w], [.002, dim.hip - dim.knee, e * (dim.leg + .003), .081 * w], [.000, 0, e * (dim.leg + .005), .078 * w]], 8), S.above(hem), 0.012));
  return { name: 'trousers', s: S.join(0.045, S.join(0.015, ...legs), hips), h: 0.012, err: 0.0009, hold: hang.leg(dim), under, deep: 0.02, ...cloth, uv: (x, y, z) => [(atan2(-z, x) / (2 * PI) + .5) * 20, y / 0.12], period: 20 };
}
export function shoes(dim, tone, sole, { len = 0.275, wide = 0.076, high = 0.098, shine = 0.6, at = [0, 0.004] } = {}) {
  return [-1, 1].flatMap(e => { const n = e < 0 ? 'L' : 'R', p = [at[0], 0, e * (dim.leg + at[1])]; return [
    { name: 'shoe' + n, s: S.put(B.upper(len, wide, high), p), mat: 'leather', amount: shine, color: tone, h: 0.010, hold: hang.foot, under: ['sole' + n, 'trousers'], deep: .008 },
    { name: 'sole' + n, s: S.put(B.sole(len * 1.04, wide * 1.05, .026), p), mat: 'plain', amount: .1, color: sole, h: 0.010, hold: hang.foot }]; });
}

/** jacket, shirt, waistcoat or tie. open(y) = half width of the front opening */
export function suit(dim, { cloth, shirt = '#FCFAF6', open, vest = null, button = [], lapel, flower = null, tie = null, bow = null, chain = null, cuff = '#FCFAF6', skin = SKIN_M }) {
  const p = [], add = q => (p.push(q), q), up = dim.shoulder - 1.132, Y = y => y + up;
  const chest = S.loft([[.70, .118, .156, 0, .15], [.76, .132, .168, 0, .15], [.86, .143, .176, 0, .12], [1.00, .149, .180, 0, .1], [1.08, .144, .174, 0, .05], [1.15, .120, .148, 0, 0], [1.205, .088, .100, 0, 0], [1.245, .073, .077, 0, 0]].map(r => [Y(r[0]), ...r.slice(1)]), { round: .012 });
  const coat = S.loft([[.605, .174, .211, -.002, .2], [.68, .170, .206, 0, .2], [.78, .160, .193, 0, .16], [.87, .160, .193, 0, .12], [1.00, .168, .200, 0, .1], [1.08, .162, .193, 0, .05], [1.15, .137, .165, 0, 0], [1.205, .102, .116, 0, 0], [1.232, .084, .090, -.004, 0]].map(r => [Y(r[0]), ...r.slice(1)]), { round: .016, fold: (a, y) => .003 * sin(a * 3 + y * 13) * S.smooth(Y(.9), Y(.66), y), pad: .01 });
  add({ name: 'shirt', s: S.common(chest, S.front(-.02), .004), mat: 'cloth', color: shirt, h: .0125, err: .0009, hold: hang.torso, under: ['coat'], deep: .012 });
  const gap = S.shape((x, y, z) => S.smax((abs(z) - open(y - up)) * 0.92, -x, .01), [0, Y(.5), -.2, .3, Y(1.3), .2]);
  const sl = [-1, 1].map(e => sleeve(dim, e, [[-.050, .056], [.03, .073], [.16, .068], [.32, .060]], .296, .046)), jacket = S.join(.040, coat, ...sl);
  add({ name: 'coat', s: S.minus(jacket, gap, .008), h: .0118, err: .0008, ...cloth, hold: hang.sleeved(dim, coat, sl, [dim.hip + .05, dim.hip - .11, .9]), uv: (x, y, z) => [(atan2(-z, x) / (2 * PI) + .5) * 22, y / .12], period: 22 });
  add({ name: 'neck', s: S.tube([[0, Y(1.15), 0, .068], [0, Y(1.31), 0, .068]]), mat: 'skin', color: skin, h: .014, open: .62, hold: hang.torso, under: ['head', 'shirt'] });
  // lapels: rows from the neck down to the button; the notch sits between collar and lapel
  const [top, notch, low, wide] = lapel, rows = [];
  const lay = (y, a, b) => rows.push([0, 1, 2, 3].map(k => [Y(y), a + (b - a) * k / 3]));
  for (const [y, w] of [[top, .036], [(top + notch) / 2, .044], [notch + .012, .050], [notch + .009, wide * .56], [notch - .004, wide * .56], [notch - .008, wide * 1.06], [notch - .03, wide * 1.04]]) lay(y, open(y) - .003, open(y) + w);
  for (let i = 1; i <= 6; i++) { const y = notch - .03 + (low - notch + .03) * i / 6, w = wide * (1.04 - .98 * pow(i / 6, 1.5)); lay(y, open(y) - .003, open(y) + w); }
  add({ name: 'lapels', mesh: both(patch(coat, rows, ahead, { lift: .008, fat: .012 })), ...cloth, uv: (x, y, z) => [z / .05, y / .12], color: cloth.trim ?? cloth.color, open: .25, hold: hang.torso });
  add({ name: 'pockets', mesh: both(patch(coat, [0, .5, 1].map(t => [0, 1, 2, 3].map(k => [Y(.775 - .034 * t), .098 + .064 * k / 3])), ([y, z]) => [[0, y, 0], S.norm([.75, 0, z * 4.4])], { lift: .006, fat: .009 })), ...cloth, uv: (x, y, z) => [z / .05, y / .12], open: .25, hold: hang.torso });
  for (const [i, [y, dark]] of button.entries()) add({ name: 'button' + i, s: S.put(S.egg([0, 0, 0], [.007, .0125, .0125]), [S.leave(coat, [0, Y(y), .012], [1, 0, 0], .5) + .004, Y(y), .012]), mat: 'plain', amount: .7, color: dark, h: .006, open: .4, hold: hang.torso });
  // cuffs
  for (const e of [-1, 1]) { const n = e < 0 ? 'L' : 'R';
    add({ name: 'cuff' + n, s: S.common(S.tube([[...armPoint(dim, e, .26), .050], [...armPoint(dim, e, .34), .052]]), S.where((x, y, z) => { const c = armPoint(dim, e, .314), d = armDir(e); return (y - c[1]) * d[1] + (z - c[2]) * d[2]; }), .008), mat: 'cloth', color: cuff, h: .0095, hold: hang.arm(dim, e), under: ['coat'], deep: .012 }); }
  p.push(...arms(dim, skin, { r: [.040, .040, .042], reach: .332, k: 1.08, from: .22, under: [] }).map((q, i) => ({ ...q, under: ['cuff' + 'LR'[i], 'coat'], deep: .008 })));
  if (vest) {
    const edge = z => vest.v + z * 1.45, foot = z => vest.foot - .026 * (1 - min(1, abs(z - .045) / .05)), g = [];
    for (let i = 0; i <= 10; i++) g.push([0, 1, 2, 3, 4].map(k => { const z = -.006 + .116 * k / 4; return [Y(foot(z) + (min(edge(z), 1.17) - foot(z)) * i / 10), z]; }));
    add({ name: 'vest', mesh: both(patch(chest, g, ahead, { lift: .009, fat: .012 })), ...cloth, color: vest.tone ?? cloth.color, uv: (x, y, z) => [z / .05 + .5, y / .12], open: .25, hold: hang.torso });
    add({ name: 'studs', mesh: together(...[0, 1, 2, 3].map(i => { const y = Y(vest.v - .022 - i * .058); return knob([S.leave(chest, [0, y, 0], [1, 0, 0], .5) + .012, y, .004], .0098, .006); })), mat: 'plain', amount: .7, color: vest.stud, open: .5, hold: hang.torso });
  }
  // collar of the shirt
  const wing = []; for (let i = 0; i <= 3; i++) { const t = i / 3; wing.push([0, 1, 2].map(k => { const u = k / 2; return [Y(1.236 - .050 * t - .010 * u * (1 - t)), .006 + .012 * t + u * (.052 - .018 * t)]; })); }
  add({ name: 'collar', mesh: together(hoop([-.002, Y(1.238), 0], [.16, 1, 0], .0755, .0125, 20, 6, 1.25), both(patch(chest, wing, ahead, { lift: .010, fat: .014 }))), mat: 'cloth', color: shirt, open: .35, hold: hang.torso });
  if (bow) { const c = [S.leave(chest, [0, Y(1.208), 0], [1, 0, 0], .5) + .016, Y(1.212), 0], w = e => S.strand([[c[0], c[1], e * .004, .012, .012], [c[0] + .004, c[1] + .001, e * .026, .021, .013], [c[0] - .002, c[1] + .001, e * .056, .031, .012], [c[0] - .012, c[1], e * .072, .029, .008]], [1, 0, 0], { n: 7, grooves: 1, deep: .25 });
    add({ name: 'bowtie', s: S.join(.003, w(1), w(-1), S.brick(c, [.014, .015, .012], .008)), mat: 'silk', amount: .4, color: bow, h: .0075, open: .3, hold: hang.torso }); }
  if (tie) { const g = [[1.196, .013], [1.182, .019], [1.166, .015], [1.158, .013], [1.10, .021], [1.02, .028], [.92, .031]].map(([y, w], i) => [-1, -.5, .5, 1].map(k => [Y(y), k * w])), knot = g.slice(0, 4), blade = g.slice(3);
    add({ name: 'tie', mesh: together(patch(chest, blade, ahead, { lift: .010, fat: .014, puff: .003 }), patch(chest, knot, ahead, { lift: .018, fat: .022, puff: .004 })), mat: 'silk', amount: .5, color: tie, open: .35, hold: hang.torso }); }
  if (flower) p.push(...corsage(coat, [Y(1.055), open(1.055) + .052], flower));
  if (chain) add({ name: 'chain', mesh: draped(S.join(0, coat, chest), { zw: .098, top: Y(1.200), low: Y(1.000), back: Y(1.222), lift: .013, n: 58, r: [.0056, .0092] }), mat: 'gold', color: chain, open: .5, hold: hang.torso });
  return { p, chest, coat };
}
/** a chain lying round the neck and hanging down in front */
export function draped(base, { zw, top, low, back, lift, n, r }) {
  const q = [], m = Math.round(n * .62);
  for (let i = 0; i < m; i++) { const t = -1 + 2 * i / (m - 1), z = zw * sin(t * PI / 2), y = low + (top - low) * pow(abs(t), 2.4); q.push([S.leave(base, [0, y, z], [1, 0, 0], .5) + lift, y, z]); }
  const a0 = atan2(zw, q[m - 1][0]); for (let i = 1; i < n - m; i++) { const a = a0 + (2 * PI - 2 * a0) * i / (n - m), y = S.lerp(top, back, min(1, 7 * min(i, n - m - i) / (n - m))), c = [0, y, 0], d = [cos(a), 0, sin(a)], k = S.leave(base, c, d, .5) + lift; q.push([d[0] * k, y, d[2] * k]); }
  return sweep(q.map((p, i) => [...p, i % 2 ? r[0] : r[1], i % 2 ? r[0] : r[1]]), p => [p[0], .4, p[2]], { n: q.length, around: 5, closed: true, curve: false });
}
/** a small round stud looking forward */
export function knob(c, r, d, n = 8) { const m = sheet(3, n, (t, a) => [c[0] + (t < .75 ? 0 : -d) + (t === 0 ? d * .35 : 0), c[1] + sin(a * 2 * PI) * r * (t === 0 ? .02 : 1), c[2] + cos(a * 2 * PI) * r * (t === 0 ? .02 : 1)], true); const s = m.tri, v = k => [m.pos[k * 3], m.pos[k * 3 + 1], m.pos[k * 3 + 2]], g = S.cross(S.sub(v(s[1]), v(s[0])), S.sub(v(s[2]), v(s[0]))); const t = m.tri.length > 3 ? S.cross(S.sub(v(s[4]), v(s[3])), S.sub(v(s[5]), v(s[3]))) : g; if (g[0] + t[0] < 0) for (let i = 0; i < s.length; i += 3) { const q = s[i + 1]; s[i + 1] = s[i + 2]; s[i + 2] = q; } return m; }
/** flower, two leaves and a little ribbon at the lapel */
export function corsage(coat, [y, z], { petal, heart, leaf, ribbon }) {
  const at = [S.leave(coat, [0, y, z], [1, 0, 0], .5) + .018, y, z], n = S.norm([1, .12, .25]), a = B.blossom(at, n, .052, { petals: 5, fat: .48, cup: .3 }), b = B.blossom(S.add(at, S.mul(n, .010)), n, .034, { petals: 5, fat: .5, cup: .9, turn: .6 });
  const L = (dy, dz, w) => sweep([[at[0] - .008, y, z, .004, .003], [at[0] - .004, y + dy * .5, z + dz * .5, w, .003], [at[0] - .012, y + dy, z + dz, .003, .002]], () => [1, 0, 0], { n: 4, around: 5 });
  const R = (dy, dz) => sweep([[at[0] + .002, y - .03, z, .006, .003], [at[0] + .006, y - .03 + dy * .5, z + dz * .6, .010, .003], [at[0] - .002, y - .03 + dy, z + dz, .010, .003]], () => [1, 0, 0], { n: 4, around: 5 });
  return [{ name: 'corsage', s: S.join(.003, a.petals, b.petals), mat: 'petal', color: petal, h: .0068, open: .35, hold: hang.torso }, { name: 'corheart', s: S.ball(S.add(at, S.mul(n, .020)), .011), mat: 'plain', amount: .1, color: heart, h: .006, hold: hang.torso },
    { name: 'leaves', mesh: together(L(.062, .036, .016), L(.030, .070, .015), L(.060, -.020, .013)), mat: 'petal', color: leaf, open: .4, hold: hang.torso }, { name: 'corribbon', mesh: together(R(-.060, -.016), R(-.052, .022)), mat: 'silk', amount: .4, color: ribbon, open: .4, hold: hang.torso }];
}

// ------------------------------------------------------------------ gowns
/** bare shoulders and arms in one piece */
export function bareTop(dim, skin, { r = [.042, .040, .036], reach = .308, k = .95 } = {}) {
  const up = dim.shoulder - 1.050, Y = y => y + up;
  const body = S.loft([[.88, .110, .134, 0, 0], [.94, .118, .142, 0, 0], [1.00, .112, .138, 0, 0], [1.045, .094, .126, 0, 0], [1.080, .070, .092, 0, 0], [1.112, .054, .060, 0, 0], [1.21, .052, .054, 0, 0]].map(q => [Y(q[0]), ...q.slice(1)]), { round: .01 });
  const limb = [-1, 1].map(e => S.join(.014, S.tube([[...armPoint(dim, e, -.012), r[0]], [...armPoint(dim, e, reach * .55), r[1]], [...armPoint(dim, e, reach), r[2]]], 8), S.put(B.mitt(k), armPoint(dim, e, reach), armTurn(e))));
  return { name: 'skin', s: S.join(.040, body, ...limb), mat: 'skin', color: skin, h: .0112, err: .0008, open: .2, hold: hang.sleeved(dim, body, limb), under: ['gown', 'head'], deep: .014 };
}
export function shins(dim, skin) { return [-1, 1].map(e => ({ name: 'shin' + (e < 0 ? 'L' : 'R'), mesh: sweep([[0, dim.hip - dim.knee - .07, e * dim.leg, .042, .042], [-.004, .20, e * dim.leg, .045, .045], [-.002, .05, e * dim.leg, .036, .036]], () => [1, 0, 0], { n: 4, around: 9 }), mat: 'skin', color: skin, open: .45, hold: hang.foot })); }
/** a strapless mermaid gown: lace down to the knee, then a flare of tulle */
export function gown(dim, { tone, veil, sash = null, edge }) {
  const up = dim.shoulder - 1.050, W = 8, top = (x, y, z) => y - (.985 + up) - .018 * S.smooth(-.02, .12, x) * (abs(cos(atan2(z, .13) * 2.0)) - .5) + .030 * S.smooth(.02, -.12, x);
  const rows = [[.020, .262, .300, -.020, 0], [.070, .236, .272, -.016, 0], [.140, .200, .234, -.010, 0], [.220, .160, .192, -.004, 0], [.300, .128, .158, 0, 0], [.370, .114, .142, 0, 0], [.460, .117, .145, 0, 0], [.560, .130, .160, 0, 0], [.660, .135, .165, 0, 0], [.735, .123, .150, 0, 0], [.800, .111, .134, 0, 0], [.860, .114, .137, 0, 0], [.930, .128, .152, .003, 0], [.985, .124, .149, .003, 0], [1.03, .118, .144, 0, 0]].map(r => [r[0] > .7 ? r[0] + up : r[0], ...r.slice(1)]);
  const body = S.loft(rows, { round: .012, fold: (a, y) => .013 * cos(a * 11 + .4 * sin(a * 2)) * S.smooth(.34, .06, y), pad: .02 });
  const hold = (x, y, z) => y > .72 + up ? ['torso', 'skirt', S.smooth(.84 + up, .72 + up, y)] : ['skirt', x > 0 ? 'skirtF' : 'skirtB', S.smooth(.72 + up, .46, y) * S.smooth(0, .11, abs(x))];
  const uv = (x, y, z) => [(atan2(-z, x) / (2 * PI) + .5) * W, y / .125], p = [];
  p.push({ name: 'gown', s: S.common(body, S.where(top), .010), mat: 'lace', amount: (x, y) => S.lerp(.25, .8, S.smooth(.08, .42, y)), color: tone, h: .0122, err: .0009, open: .15, apart: ['skin', 'armL', 'armR'], hold, uv, period: W });
  // the finished edge at the top, and a band at the waist
  const rim = []; for (let i = 0; i < 32; i++) { const a = i / 32 * 2 * PI, x = cos(a) * .13; let y = .985 + up; y -= top(x, y, sin(a) * .15); rim.push([x, y - .004, sin(a) * .15]); }
  p.push({ name: 'rim', mesh: sweep(onto(body, rim, .0095, .0062, { lift: .002 }), q => S.slope(body.f, q[0], q[1], q[2], .01), { n: 32, around: 5, closed: true, curve: false }), mat: 'silk', amount: .4, color: edge, open: .4, hold: hang.torso });
  if (sash) { const q = []; for (let i = 0; i < 28; i++) { const a = i / 28 * 2 * PI; q.push([cos(a) * .1, .802 + up, sin(a) * .12]); } p.push({ name: 'sash', mesh: sweep(onto(body, q, .019, .0065, { lift: .002 }), c => S.slope(body.f, c[0], c[1], c[2], .01), { n: 28, around: 6, box: .6, closed: true, curve: false }), mat: 'silk', amount: .55, color: sash, open: .4, hold: hang.torso }); }
  // the airy layer over the flare
  const flare = sheet(6, 44, (t, a) => { const w = a * 2 * PI, y = .345 - .330 * pow(t, .9), k = S.smooth(.34, .02, y), r = 1 + .02 + .13 * k + .050 * k * cos(w * 13 + 1); let i = rows.length - 2; while (i > 0 && rows[i][0] > y) i--; const f = (y - rows[i][0]) / (rows[i + 1][0] - rows[i][0]), rx = S.lerp(rows[i][1], rows[i + 1][1], f), rz = S.lerp(rows[i][2], rows[i + 1][2], f), cx = S.lerp(rows[i][3], rows[i + 1][3], f); return [cx + cos(w) * rx * r, y + .012 * k * cos(w * 13 + 1), -sin(w) * rz * r]; }, true);
  p.push({ name: 'airy', mesh: flare, sheer: true, mat: 'tulle', color: (x, y) => [...S.hex(veil), S.lerp(.10, .42, S.smooth(.34, .12, y))], hold });
  return { p, body, hold };
}
/** a rose, wound round itself */
export function rose(c, n, r) {
  n = S.norm(n); const u = S.norm(S.cross(n, abs(n[1]) > .9 ? [1, 0, 0] : [0, 1, 0])), v = S.cross(n, u), base = S.egg(c, [r, r, r]);
  return S.shape((x, y, z) => { const q = [x - c[0], y - c[1], z - c[2]], h = S.dot(q, n) / r, a = atan2(S.dot(q, v), S.dot(q, u)), k = Math.acos(S.clamp(h, -1, 1)); const w = sin(k * 7.5 - a * 1 + .5 * sin(a * 3)); return base.f(x, y, z) + r * .10 * S.smooth(.2, -1, w) * S.smooth(2.4, 1.6, k); }, S.grow(base.b, .003));
}
/** a round bouquet standing on the origin of the hand, looking along +y */
export function bouquet(tones, leaf, ribbon) {
  const R = .052, list = [[[0, .150, 0], [0, 1, 0]]]; for (let i = 0; i < 6; i++) { const a = i * PI / 3; list.push([[cos(a) * .072, .122, sin(a) * .072], [cos(a) * .7, .75, sin(a) * .7]]); } for (let i = 0; i < 6; i++) { const a = (i + .5) * PI / 3; list.push([[cos(a) * .100, .070, sin(a) * .100], [cos(a), .2, sin(a)]]); }
  const roses = list.map(([c, n], i) => rose(c, n, R * (i % 3 === 1 ? .92 : 1.02))), F = roses.map(q => q.f), leaves = [];
  for (let i = 0; i < 9; i++) { const a = i * 2 * PI / 9 + .2, k = i % 2 ? 1 : .86; leaves.push(sweep([[cos(a) * .05, .045, sin(a) * .05, .010, .003], [cos(a) * .115 * k, .045, sin(a) * .115 * k, .024, .003], [cos(a) * .168 * k, .030 + .02 * (i % 3), sin(a) * .168 * k, .003, .002]], () => [0, 1, 0], { n: 4, around: 5 })); }
  return [{ name: 'roses', s: S.join(.002, ...roses), mat: 'petal', h: .0092, err: .0008, open: .3, color: (x, y, z) => { let b = 1e9, k = 0; F.forEach((f, i) => { const d = f(x, y, z); if (d < b) { b = d; k = i; } }); return S.hex(tones[k % tones.length]); } },
    { name: 'greens', mesh: together(...leaves), mat: 'petal', color: leaf, open: .4 }, { name: 'stems', s: S.join(.004, S.tube([[0, .05, 0, .032], [0, -.05, 0, .020], [0, -.10, 0, .026]])), mat: 'silk', amount: .5, color: ribbon, h: .009 }];
}
