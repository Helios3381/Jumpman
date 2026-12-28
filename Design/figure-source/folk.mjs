// The people in the street, the guests and the relatives: made like the couple, with fewer triangles and with colours that change from person to person.
// Colour slots: 1 upper clothes, 2 lower clothes or tie, 3 hair, 4 skin.
import * as S from './sdf.mjs';
import * as B from './body.mjs';
import * as H from './hair.mjs';
import * as F from './formal.mjs';
import { skeleton } from './rig.mjs';
import { sweep, together, mirrored, onto, patch, ahead, sheet, flipped } from './sweep.mjs';
import { pig, scooter } from './ride.mjs';
import { LOWER, HIS, HERS, BIND, REST, D, hang, armPoint, armDir, armTurn, lift, head, strands, hairOf, hoop, cordOf, arms, sleeve, sneakers } from './parts.mjs';
const { sin, cos, sqrt, min, max, abs, PI, atan2, pow } = Math, W = '#FFFFFF';
const HE = HIS, SHE = HERS;
const GRANDPA = { hip: .64, leg: .094, knee: .295, waist: .66, shoulder: 1.030, wide: .156, elbow: .172, head: 1.160 - LOWER }, GRANDMA = { hip: .60, leg: .082, knee: .28, waist: .71, shoulder: .955, wide: .130, elbow: .160, head: 1.066 - LOWER };

function folk(dim, pieces, { face, tints, tail }) {
  const plain = q => ({ ...q, ...(q.mat === 'skin' || q.mat === 'face' ? { color: W, tint: 4 } : q.mat === 'hair' ? { color: W, tint: 3 } : {}), ...(q.s && !q.mesh ? { h: (q.h ?? .012) * (q.keep ? 1.1 : 1.42), err: (q.err ?? .0011) * 2.0 } : {}) });
  return { sk: skeleton(B.bones({ ...dim, ...(tail ? { tail } : {}) })), bind: BIND, rest: REST, face, tints: { 3: '#2B2427', 4: '#F6D2B8', ...tints }, pieces: pieces.filter(Boolean).map(plain) };
}
const neck = (dim, r, under) => ({ name: 'neck', s: S.tube([[0, dim.shoulder + .015, 0, r], [0, dim.head + .04, 0, r]]), mat: 'skin', h: .014, open: .62, hold: hang.torso, under: ['head', ...under] });

// ------------------------------------------------------------------ hair
const down = [0, -1.6, 0];
const flowDown = sk => { const a = sk.on(172, 72); return (x, y, z) => { const p = [x - a[0], y - a[1], z - a[2]], l = S.dot(p, p) + .004; return S.add(S.mul(p, 1 / l), down); }; };
/** chin length, with a straight fringe */
function bob(sk, { low = .050, fringe = .405, part = 0 } = {}) {
  const shell = S.loft([[low, .222, .262, -.034, 0], [low + .06, .258, .292, -.026, 0], [.20, .292, .309, -.016, 0], [.32, .318, .318, -.008, 0], [.42, .322, .314, -.004, 0], [.51, .292, .282, -.006, 0], [.59, .222, .216, -.008, 0], [.640, .130, .128, -.006, 0], [.662, .035, .035, -.004, 0]], { round: .014, fold: (a, y) => .0045 * cos(a * 11) * S.smooth(.62, .3, y), pad: .01 });
  const open = S.table([[low - .1, 76], [.10, 73], [.20, 67], [.30, 61], [fringe, 57]]), r = .045;
  const s = S.common(shell, S.where((x, y, z) => { const a = abs(atan2(z, x + .03)) * .29 - (open(y) * D * .29 - r), b = y - (fringe + .05 * z * part + .012 * S.smooth(.05, .2, abs(z)) - r); return -(min(max(a, b), 0) + sqrt(max(a, 0) ** 2 + max(b, 0) ** 2) - r); }), .016);
  return { skull: sk.s, s, flow: flowDown(sk) };
}
/** very short */
function crop(sk, front = 35, flat = false) {
  const line = B.hairline([[0, front], [30, front - 5], [50, 24], [62, 10], [70, -4], [76, -12], [83, -8], [90, 3], [97, 7], [106, -2], [116, -18], [128, -30], [180, -35]]);
  const tuft = S.join(.02, B.lock(sk, [[-24, 41, .010, .040, .022], [-8, 50, .032, .066, .032], [16, 59.5, .036, .070, .034], [46, 66, .026, .050, .028]]), B.lock(sk, [[4, 39, .008, .040, .022], [18, 47, .028, .060, .030], [40, 53, .032, .064, .032], [66, 52, .022, .044, .026]]));
  return { skull: sk.s, s: flat ? B.cap(sk, line, () => .016, .014) : S.join(.025, B.cap(sk, line, (yaw, p) => .013 + .022 * S.smooth(-20, 60, p), .016), tuft), flow: flowDown(sk) };
}
/** what is left on an old man's head */
function wreath(sk) {
  const puffs = [-1, 1].flatMap(e => [[76, 20, .036], [88, 27, .050], [101, 24, .060], [116, 15, .066], [133, 6, .070], [152, 0, .072], [171, -2, .072], [108, 38, .042], [128, 30, .056], [150, 24, .060], [171, 22, .060]].map(([yaw, p, r]) => S.ball(sk.on(e * yaw, p, -.012), r)));
  return { skull: sk.s, s: S.join(.022, ...puffs), flow: flowDown(sk) };
}
function knotted(dim, sk, { knot = [172, 8], r = .092, k = 1 } = {}) {
  const st = H.gathered(sk, { wisps: 0, knot }), at = S.add(st.at(.030), [0, dim.head, 0]), n = S.norm([at[0], (at[1] - dim.head - .3) * .6, at[2]]), b = H.bun(S.add(at, S.mul(n, .030 * k)), r * k, n);
  return { st, at, piece: strands('bun', b, W, b.flow, { hold: hang.look, h: .0125 }) };
}

// ------------------------------------------------------------------ clothes
/** a pullover, blouse or jacket with sleeves */
function top(dim, man, { mat = 'cloth', color = W, tint = 1, short = false, wide = 1, low = 0, amount = .5, extra = {} } = {}) {
  const up = dim.shoulder - (man ? 1.132 : 1.050), Y = y => y + up;
  const body = S.loft((man ? [[.655 - low, .158, .204, 0, .2], [.70 - low * .8, .166, .212, 0, .2], [.85, .168, .209, 0, .18], [1.00, .164, .201, 0, .14], [1.10, .152, .187, 0, .08], [1.175, .123, .154, 0, 0], [1.225, .090, .104, 0, 0], [1.255, .077, .082, 0, 0]]
    : [[.690 - low, .146, .176, 0, .1], [.73 - low * .8, .152, .182, 0, .1], [.82, .139, .167, 0, .1], [.90, .135, .161, 0, .08], [.97, .138, .162, .002, .05], [1.045, .124, .150, 0, 0], [1.095, .099, .125, 0, 0], [1.13, .075, .087, 0, 0], [1.15, .064, .070, 0, 0]]).map(r => [Y(r[0]), r[1] * wide, r[2] * wide, ...r.slice(3)]), { round: .018, fold: (a, y) => .003 * sin(a * 4 + y * 11) * S.smooth(Y(1), Y(.7), y), pad: .01 });
  const end = short ? (man ? .180 : .112) : (man ? .298 : .268), rows = man ? [[-.05, .058], [.03, .077], [.16, .073], [.32, .063]] : short ? [[-.04, .048], [.03, .066], [.16, .074]] : [[-.04, .047], [.03, .063], [.14, .060], [.30, .051]];
  const sl = [-1, 1].map(e => sleeve(dim, e, rows, end, man ? (short ? .062 : .047) : (short ? .048 : .038))), s = S.join(.04, body, ...sl);
  const p = [{ name: 'top', s, mat, amount, color, tint, h: .0125, err: .0009, hold: hang.sleeved(dim, body, sl, [dim.hip + .05, dim.hip - .10, .8]), ...extra }];
  p.push(...arms(dim, W, { r: man ? [short ? .052 : .040, .044, .044] : [short ? .040 : .034, .037, .035], reach: man ? .334 : .306, k: man ? 1.08 : .95, from: short ? .04 : man ? .21 : .19, top: short ? .034 : 0, under: [] }));
  return { p, body, s, Y };
}
const collar = (dim, man, y, tone, more = {}) => ({ name: 'collar', mesh: hoop([0, y, 0], [.14, 1, 0], man ? .079 : .065, man ? .0135 : .0115, 16, 5, 1.2), mat: 'cloth', color: tone, open: .3, hold: hang.torso, ...more });
/** a turned-down collar of two wings */
function wings(body, y, w, tone, more = {}) {
  const g = []; for (let i = 0; i <= 3; i++) { const t = i / 3; g.push([0, 1, 2].map(k => { const u = k / 2; return [y - w * .62 * t - .010 * u * (1 - t), .004 + w * .24 * t + u * (w - w * .36 * t)]; })); }
  const m = patch(body, g, ahead, { lift: .009, fat: .013 }); return { name: 'wings', mesh: together(m, mirrored(m)), mat: 'cloth', color: tone, open: .35, hold: hang.torso, ...more };
}
/** below the waist a dress hangs on the joints of the skirt */
const dressed = (dim, body, sl, y1, y0, low) => { const up = hang.sleeved(dim, body, sl); return (x, y, z) => y > y1 ? up(x, y, z) : y > y0 ? ['torso', 'skirt', S.smooth(y1, y0, y)] : ['skirt', x > 0 ? 'skirtF' : 'skirtB', S.smooth(y0, low, y) * S.smooth(0, .10, abs(x))]; };
const calves = (dim, { from = .50, k = 1 } = {}) => [-1, 1].map(e => { const q = [[0, from, e * dim.leg, .060 * k], [.003, .36, e * dim.leg, .055 * k], [-.002, .26, e * dim.leg, .053 * k], [-.004, .15, e * dim.leg, .044 * k], [-.004, .06, e * dim.leg, .038 * k]]; return { name: 'leg' + (e < 0 ? 'L' : 'R'), s: S.tube(q, 8), mesh: sweep(q.map(v => [...v, v[3]]), () => [1, 0, 0], { n: 8, around: 9 }), mat: 'skin', open: .3, hold: hang.leg(dim) }; });
const pumps = (dim, tone, sole) => F.shoes(dim, tone, sole, { len: .212, wide: .058, high: .074, shine: .55 }).map(q => ({ ...q, under: [] }));
const hemBand = (body, y, half, tone, hold, more = {}) => { const q = []; for (let i = 0; i < 40; i++) { const a = i / 40 * 2 * PI; q.push([cos(a) * .2, y, sin(a) * .2]); } return { name: 'band' + Math.round(y * 1000), mesh: sweep(onto(body, q, half, .0055, { lift: .001 }), c => S.slope(body.f, c[0], c[1], c[2], .01), { n: 40, around: 4, box: .6, closed: true, curve: false }), mat: 'silk', amount: .4, color: tone, open: .45, hold, ...more }; };

// ------------------------------------------------------------------ in the street
function mate() {
  const dim = HE, sk = B.skull({ k: 1 }), t = top(dim, true, { mat: 'cloth' }), Y = t.Y, dark = '#4B463F';
  const ride = e => {
    const q = []; for (let i = 0; i <= 9; i++) { const a = (158 - 165 * i / 9) * D, d = [cos(a), sin(a), 0], z = e * (.108 + .022 * S.smooth(20, -8, a / D)), o = [0, 1.0, z], r = S.leave(t.body, o, d, .5); q.push([o[0] + d[0] * (r + .004), o[1] + d[1] * (r + .004), z, .021, .008]); }
    for (let i = 0; i <= 5; i++) { const w = (62 + 90 * i / 5) * D, y = .930 - .065 * S.smooth(0, 3, i), d = [cos(w), 0, e * sin(w)], r = S.leave(t.body, [0, y, 0], d, .5); q.push([d[0] * (r + .004), y, d[2] * (r + .004), .017, .007]); }
    return sweep(q, p => S.slope(t.body.f, p[0], p[1], p[2], .01), { n: 22, around: 5, box: .5 });
  };
  return folk(dim, [head(dim, sk, W, B.ear(sk)), hairOf(dim, H.his(sk, false), W), neck(dim, .068, ['top']), ...t.p, collar(dim, true, 1.247, W, { tint: 1 }), wings(t.body, 1.232, .058, '#F8F5F0'),
    F.trousers(dim, { mat: 'denim', color: W, tint: 2 }, { under: ['top'] }), ...sneakers(dim, [0, 0, dim.leg + .004], .265, .076, .102, '#F8F5F0', '#D6CBBd', ['trousers']),
    { name: 'pack', s: S.join(.018, S.brick([-.210, .985, 0], [.066, .150, .124], .046), S.brick([-.274, .925, 0], [.030, .072, .092], .028)), mat: 'cloth', color: dark, h: .013, hold: hang.torso, under: ['top'], deep: .01 },
    { name: 'flap', s: S.common(S.brick([-.214, .990, 0], [.072, .155, .130], .048), S.above(1.058), .008), mat: 'leather', amount: .25, color: '#8A6440', h: .013, hold: hang.torso, under: ['pack'], deep: .004 },
    { name: 'belts', mesh: together(ride(-1), ride(1)), mat: 'leather', amount: .2, color: '#6E4F35', open: .35, hold: hang.torso }], { face: 8, tints: { 1: '#7FA08A', 2: '#5C6E92' } });
}
/** a cap, a wide tee and shorts */
function lad() {
  const dim = HE, sk = B.skull({ k: 1 }), t = top(dim, true, { short: true }), at = [0, dim.head, 0], C = sk.C;
  const line = B.hairline([[0, 35], [40, 33], [80, 27], [120, 20], [180, 15]]), dome = S.common(S.swell(sk.s, .036), S.where((x, y, z) => { const yaw = atan2(-(z - C[2]), x - C[0]) / D, p = atan2(y - C[1], Math.hypot(x - C[0], z - C[2])) / D; return (line(yaw) - p) * D * .33; }), .012);
  const peak = S.common(S.put(S.egg([0, 0, 0], [.235, .020, .205]), [.255, .505, 0], S.turn(0, 0, -9)), S.front(.16), .02);
  const hips = S.loft([[dim.hip - .22, .088, .150, 0, .1], [dim.hip - .15, .122, .182, 0, .15], [dim.hip - .06, .148, .196, 0, .2], [dim.hip + .07, .146, .190, 0, .2]], { round: .03 }), legs = [-1, 1].map(e => S.common(S.tube([[0, dim.hip - .05, e * (dim.leg - .004), .106], [.004, .50, e * (dim.leg + .003), .106], [.004, .33, e * (dim.leg + .006), .102]], 8), S.above(.395), .014));
  return folk(dim, [head(dim, sk, W, B.ear(sk)), { ...hairOf(dim, crop(sk, 41, true), W), under: [lift(dim, sk.s), 'cap'] }, neck(dim, .068, ['top']), ...t.p, collar(dim, true, 1.247, '#FFFFFF'),
    { name: 'cap', s: S.put(S.join(.012, dome, peak), at), mat: 'cloth', color: W, tint: 2, h: .0125, err: .0008, open: .1, hold: hang.look }, { name: 'button', s: S.ball(S.add(at, sk.on(0, 88, .032)), .018), mat: 'cloth', color: '#FFFFFF', h: .010, hold: hang.look },
    { name: 'badge', mesh: (() => { const c = S.add(at, sk.on(0, 47, .034)), n = sk.dir(0, 47); return F.knob(c, .040, .010, 12); })(), mat: 'cloth', color: '#FFFFFF', open: .5, hold: hang.look },
    { name: 'shorts', s: S.join(.045, S.join(.015, ...legs), hips), mat: 'cloth', color: W, tint: 2, h: .0125, err: .0009, hold: hang.leg(dim), under: ['top'], deep: .02 },
    ...calves({ ...dim }, { from: .46, k: 1.24 }), ...[-1, 1].map(e => ({ name: 'sock' + e, s: S.common(S.tube([[-.004, .20, e * dim.leg, .064], [-.004, .06, e * dim.leg, .062]]), S.below(.175), .01), mat: 'cloth', color: '#FFFFFF', h: .011, hold: hang.foot })), ...sneakers(dim, [0, 0, dim.leg + .002], .265, .076, .104, '#F6F2EC', '#CFC4B6', ['sock*']),
    { name: 'pocket', mesh: patch(t.body, [0, .5, 1].map(q => [0, 1, 2].map(k => [1.05 - .070 * q, -.118 + .062 * k / 2])), ahead, { lift: .004, fat: .008 }), mat: 'cloth', color: '#E8E4DE', tint: 1, open: .3, hold: hang.torso }], { face: 8, tints: { 1: '#E8B04A', 2: '#4C6A8C', 3: '#33282A' } });
}
function miss() {
  const dim = SHE, sk = B.skull({ wide: .985, k: .965 }), rows = [[.365, .214, .242, -.003, 0], [.42, .203, .231, -.002, 0], [.55, .170, .199, 0, 0], [.68, .140, .170, 0, 0], [.77, .119, .147, 0, 0], [.82, .115, .142, 0, 0], [.90, .124, .150, 0, 0], [.97, .131, .157, .003, 0], [1.045, .122, .148, 0, 0], [1.095, .098, .124, 0, 0], [1.13, .074, .086, 0, 0], [1.15, .063, .069, 0, 0]];
  const body = S.loft(rows, { round: .010, fold: (a, y) => .011 * cos(a * 10 + .4 * sin(a * 2)) * S.smooth(.74, .44, y), pad: .02 }), sl = [-1, 1].map(e => sleeve(dim, e, [[-.04, .050], [.03, .072], [.085, .076], [.14, .060]], .118, .046));
  const lining = S.loft([[.30, .180, .208, 0, 0], [.41, .162, .190, 0, 0]], { round: .03 }), hold = dressed(dim, body, sl, .84, .74, .46);
  return folk(dim, [head(dim, sk, W, B.ear(sk, .262, .84)), hairOf(dim, bob(sk), W), neck(dim, .053, ['dress']), { name: 'dress', s: S.minus(S.join(.03, body, ...sl), lining, .01), mat: 'cloth', color: W, tint: 1, h: .0125, err: .0009, open: .15, hold },
    hemBand(body, .386, .0125, '#FFFFFF', hold), hemBand(body, .805, .0165, '#FFFFFF', hold), wings(body, 1.128, .070, '#FFFFFF', { mat: 'silk', amount: .3 }),
    ...arms(dim, W, { r: [.040, .039, .035], reach: .306, k: .95, from: .02, top: .030, under: [] }), ...calves(dim), ...pumps(dim, '#8A5642', '#5E3A2C')], { face: 12, tints: { 1: '#F2A9C0', 3: '#4A3029' } });
}
function girl() {
  const dim = SHE, sk = B.skull({ wide: .985, k: .965 }), h = H.gathered(sk, { wisps: 0, knot: [176, 26] }), at = S.add(h.at(.022), [0, dim.head, 0]), tl = H.tail(at, .92), t = top(dim, false, { mat: 'knit', extra: { uv: (x, y, z) => [(atan2(-z, x) / (2 * PI) + .5) * 18, y / .05], period: 18 } });
  const strap = []; for (let i = 0; i < 20; i++) { const w = i / 20 * 2 * PI, f = (1 + cos(w)) / 2, q = [sin(w) * .2, .74 + .37 * f, -.19 + .27 * f], c = [0, .93, -.05], d = S.norm(S.sub(q, c)), r = S.leave(t.s, c, d, .8) + .004; strap.push([...S.add(c, S.mul(d, r)), .013, .006]); }
  return folk(dim, [head(dim, sk, W, B.ear(sk, .262, .84)), hairOf(dim, h, W), strands('tail', tl, W, tl.flow, { hold: hang.tail, h: .0115 }), { name: 'band', mesh: hoop(S.add(at, [-.014, .004, 0]), [-1, .1, 0], .034, .013, 12, 5), mat: 'silk', color: W, tint: 1, open: .5, hold: hang.look }, neck(dim, .053, ['top']), ...t.p, collar(dim, false, 1.143, W, { tint: 1 }),
    F.trousers(dim, { mat: 'denim', color: W, tint: 2 }, { under: ['top'], w: .88 }), ...sneakers(dim, [.004, 0, dim.leg + .004], .222, .065, .090, '#FBF8F3', '#E2D3BC', ['trousers']),
    { name: 'strap', mesh: sweep(strap, q => S.slope(t.s.f, q[0], q[1], q[2], .01), { n: 24, around: 4, box: .6, closed: true }), mat: 'leather', amount: .3, color: '#9A6B45', open: .35, hold: hang.torso },
    { name: 'purse', s: S.put(S.join(.01, S.brick([0, 0, 0], [.074, .056, .034], .022), S.brick([.0, .012, -.020], [.070, .042, .026], .020)), [.045, .715, -.232], S.turn(0, 12, 4)), mat: 'leather', amount: .35, color: '#B07C50', h: .011, hold: hang.torso }], { face: 12, tail: S.sub(at, [0, dim.head, 0]), tints: { 1: '#F3E1BD', 2: '#6C88B4', 3: '#3A2824' } });
}
// ------------------------------------------------------------------ guests in their best clothes
const cut = (low, mid, high, button) => S.table([[.55, low], [.66, low * .92], [button - .04, mid], [button, mid], [1.00, (mid + high) / 2], [1.10, high], [1.20, high * .92], [1.25, high * .8]]);
function gent() {
  const dim = HE, sk = B.skull({ k: 1 }), cloth = { mat: 'suit', color: W, tint: 1, amount: 0 };
  const q = F.suit(dim, { cloth, open: cut(.030, .003, .058, .87), lapel: [1.205, 1.095, .885, .066], button: [[.865, '#1D1A20']], tie: W, flower: null });
  return folk(dim, [head(dim, sk, W, B.ear(sk)), hairOf(dim, H.his(sk, true), W), ...q.p.map(o => o.name === 'tie' ? { ...o, tint: 2 } : o), F.trousers(dim, cloth, { under: ['coat', 'shirt'] }), ...F.shoes(dim, '#2A2428', '#17151A')], { face: 8, tints: { 1: '#3E4C6E', 2: '#B8455E' } });
}
/** round glasses in front of the painted eyes */
function spectacles(sk, Y, R, r) {
  const k = sk.k, y = (.64 - 318 / 800) * k, z = 88 / 800 * k, at = (q, w, out) => S.leave(sk.s, [0, q, w], [1, 0, 0], .6) + out, side = (x, q) => S.leave(sk.s, [x, q, 0], [0, 0, 1], .6), x = at(y, z, .029), P = (a, b, c) => [a, Y + b, c];
  return together(...[-1, 1].map(e => hoop(P(x, y, e * (z - .003)), [1, 0, e * .34], R, r, 16, 5)), cordOf([P(x + .012, y + .008, .055 - z), P(at(y + .015, 0, .009), y + .015, 0), P(x + .012, y + .008, z - .055)], r * .88, 5, 5),
    ...[-1, 1].map(e => cordOf([P(x - .020, y + .008, e * (z + R - .004)), P(.18, y + .015, e * (side(.18, y + .015) + .009)), P(.02, y + .020, e * (side(.02, y + .02) + .004))], r * .84, 6, 5)));
}
function uncle() {
  const dim = HE, sk = B.skull({ k: 1 }), cloth = { mat: 'suit', color: W, tint: 1, amount: .5 };
  const q = F.suit(dim, { cloth, open: cut(.105, .062, .070, .86), lapel: [1.205, 1.105, .80, .066], vest: { v: .985, foot: .728, stud: '#2B2226', tone: '#D8D2CC' }, bow: W });
  const rims = spectacles(sk, dim.head, .060, .0062);
  return folk(dim, [head(dim, sk, W, B.ear(sk)), hairOf(dim, crop(sk), W), ...q.p.map(o => o.name === 'bowtie' ? { ...o, tint: 2 } : o), F.trousers(dim, cloth, { under: ['coat', 'shirt'] }), ...F.shoes(dim, '#4A3226', '#211813'),
    { name: 'glasses', mesh: rims, mat: 'gold', color: '#6B5A48', open: .7, hold: hang.look }], { face: 8, tints: { 1: '#6A6A74', 2: '#2E5E4E', 3: '#3A3032' } });
}
function lady() {
  const dim = SHE, sk = B.skull({ wide: .985, k: .965 }), h = knotted(dim, sk, { knot: [168, 34], r: .100 }), skin = F.bareTop(dim, W);
  const rows = [[.045, .226, .258, -.012, 0], [.12, .212, .244, -.008, 0], [.26, .186, .218, -.004, 0], [.42, .160, .191, 0, 0], [.58, .143, .173, 0, 0], [.70, .128, .157, 0, 0], [.79, .112, .138, 0, 0], [.86, .113, .138, 0, 0], [.93, .127, .151, .003, 0], [.99, .125, .150, .003, 0], [1.04, .118, .144, 0, 0]];
  const body = S.loft(rows, { round: .012, fold: (a, y) => .011 * cos(a * 9 + .5 * sin(a * 2)) * S.smooth(.60, .16, y), pad: .02 }), hold = (x, y, z) => y > .72 ? ['torso', 'skirt', S.smooth(.84, .72, y)] : ['skirt', x > 0 ? 'skirtF' : 'skirtB', S.smooth(.72, .40, y) * S.smooth(0, .10, abs(x))];
  const edge = (x, y, z) => y - 1.000 + .030 * S.smooth(.05, .0, abs(z)) * S.smooth(0, .1, x);
  const over = e => { const q = []; for (let i = 0; i <= 8; i++) { const a = -PI / 2 + i / 8 * PI, z = e * (.092 - .016 * cos(a)), c = [0, .96, z], d = S.norm([sin(a) * .13, .05 + .125 * pow(cos(a), .7), 0]), r = S.leave(skin.s, c, d, .4); q.push([c[0] + d[0] * (r + .003), c[1] + d[1] * (r + .003), z, .019, .007]); } return sweep(q, p => S.slope(skin.s.f, p[0], p[1], p[2], .01), { n: 10, around: 5, box: .5 }); };
  return folk(dim, [head(dim, sk, W, B.ear(sk, .262, .84)), hairOf(dim, h.st, W), h.piece, { ...skin, under: ['gown', 'head'] }, { name: 'gown', s: S.common(body, S.where(edge), .010), mat: 'silk', amount: .42, color: W, tint: 1, h: .0125, err: .0009, open: .15, apart: ['skin'], hold }, { name: 'straps', mesh: together(over(1), over(-1)), mat: 'silk', amount: .42, color: W, tint: 1, open: .4, hold: hang.torso },
    hemBand(body, .795, .015, '#F4D48A', hold, { mat: 'gold' }), { name: 'pearls', s: S.join(0, ...[-1, 1].map(e => S.ball([.004, dim.head + .170, e * (S.leave(sk.s, [0, .17, 0], [0, 0, 1], .6) + .012)], .0165))), mat: 'pearl', color: '#FFFFFF', h: .0075, keep: true, open: .5, hold: hang.look },
    { name: 'necklace', mesh: F.draped(skin.s, { zw: .060, top: dim.shoulder + .040, low: dim.shoulder - .010, back: dim.shoulder + .072, lift: .004, n: 24, r: [.0066, .0092] }), mat: 'pearl', color: '#FFFFFF', open: .6, hold: hang.torso },
    ...pumps(dim, '#D8B77A', '#8E6E3C')], { face: 12, tints: { 1: '#B9A7E0', 3: '#4A3029' } });
}
function madam() {
  const dim = SHE, sk = B.skull({ wide: .985, k: .965 }), h = knotted(dim, sk, { knot: [160, -10], r: .092 }), gold = '#EBC469';
  const rows = [[.275, .150, .178, 0, 0], [.34, .147, .175, 0, 0], [.46, .140, .170, 0, 0], [.60, .143, .173, 0, 0], [.70, .128, .157, 0, 0], [.79, .113, .139, 0, 0], [.86, .114, .139, 0, 0], [.94, .128, .153, .003, 0], [1.045, .118, .144, 0, 0], [1.095, .092, .116, 0, 0], [1.13, .068, .078, 0, 0], [1.175, .0605, .064, 0, 0], [1.195, .0605, .064, 0, 0]];
  const body = S.loft(rows, { round: .008, pad: .02 }), sl = [-1, 1].map(e => sleeve(dim, e, [[-.04, .046], [.03, .060], [.12, .058]], .088, .044)), hold = dressed(dim, body, sl, .84, .74, .44), lining = S.loft([[.20, .125, .150, 0, 0], [.315, .110, .135, 0, 0]], { round: .03 });
  const line = pts => sweep(pts.map(([y, z]) => [S.leave(body, [0, y, z], [1, 0, 0], .5) + .003, y, z, .0062, .0062]), () => [1, 0, 0], { n: 8, around: 5 });
  return folk(dim, [head(dim, sk, W, B.ear(sk, .262, .84)), hairOf(dim, h.st, W), h.piece, { name: 'dress', s: S.minus(S.join(.028, body, ...sl), lining, .01), mat: 'silk', amount: .5, color: W, tint: 1, h: .0122, err: .0009, open: .15, hold },
    { name: 'piping', mesh: together(line([[1.150, .004], [1.110, -.018], [1.075, -.048], [1.040, -.082], [.99, -.108]]), hoop([0, 1.192, 0], [0, 1, 0], .063, .0066, 16, 5)), mat: 'gold', color: gold, open: .5, hold: hang.torso }, hemBand(body, .292, .0105, gold, hold, { mat: 'gold' }),
    { name: 'knots', mesh: together(...[[1.128, -.010], [1.075, -.050]].map(([y, z]) => F.knob([S.leave(body, [0, y, z], [1, 0, 0], .5) + .010, y, z], .0125, .008))), mat: 'gold', color: gold, open: .5, hold: hang.torso },
    { name: 'pin', s: S.join(.002, ...[0, 1, 2].map(i => { const q = sk.on(128 + i * 13, 14 + i * 5, .060); return S.ball([q[0], q[1] + dim.head, q[2]], .019 - .003 * i); })), mat: 'pearl', color: '#FFFFFF', h: .0078, keep: true, open: .5, hold: hang.look },
    ...arms(dim, W, { r: [.039, .038, .034], reach: .306, k: .95, from: .02, top: .030, under: [] }), ...calves(dim, { from: .40 }), ...pumps(dim, '#C9A05A', '#7E6234')], { face: 12, tints: { 1: '#2F7F78', 3: '#2B2427' } });
}
// ------------------------------------------------------------------ the old people of Kinmen
function grandpa() {
  const dim = GRANDPA, sk = B.skull({ k: .985, cheek: 1.06 }), t = top(dim, true, { mat: 'cloth', low: .03 }), Y = t.Y, dot = (y, z = .012) => S.put(S.egg([0, 0, 0], [.007, .0125, .0125]), [S.leave(t.body, [0, Y(y), z], [1, 0, 0], .5) + .004, Y(y), z]);
  const pocket = (y, z, w, h) => { const m = patch(t.body, [0, .5, 1].map(q => [0, 1, 2, 3].map(k => [Y(y - h * q), z + w * k / 3])), ahead, { lift: .005, fat: .009 }); return together(m, mirrored(m)); };
  const fold = []; for (let i = 0; i <= 9; i++) fold.push([S.leave(t.body, [0, Y(1.20 - i * .058), .0], [1, 0, 0], .5) + .001, Y(1.20 - i * .058), 0, .0045, .0045]);
  const M = S.tube([[.286, dim.head + .180, -.050, .008], [.307, dim.head + .194, -.022, .0135], [.311, dim.head + .197, 0, .012], [.307, dim.head + .194, .022, .0135], [.286, dim.head + .180, .050, .008]]);
  return folk(dim, [head(dim, sk, W, B.ear(sk, .262, 1.1)), { ...hairOf(dim, wreath(sk), W), keep: true }, { ...strands('moustache', M, W, () => [0, -1, 0], { h: .0088, keep: true }) }, neck(dim, .066, ['top']), ...t.p, collar(dim, true, Y(1.250), W, { tint: 1 }), wings(t.body, Y(1.232), .062, W, { tint: 1 }),
    { name: 'pockets', mesh: together(pocket(1.045, .062, .078, .062), pocket(.830, .058, .100, .080)), mat: 'cloth', color: '#EDEAE6', tint: 1, open: .3, hold: hang.torso }, { name: 'buttons', s: S.join(0, ...[1.13, 1.03, .93, .83, .73].map(y => dot(y))), mat: 'plain', amount: .5, color: '#3B3530', h: .0072, keep: true, open: .5, hold: hang.torso },
    { name: 'edge', mesh: sweep(fold, () => [1, 0, 0], { n: 9, around: 4 }), mat: 'cloth', color: '#B9B4AE', tint: 1, open: .4, hold: hang.torso },
    F.trousers(dim, { mat: 'cloth', color: W, tint: 2 }, { under: ['top'] }), ...F.shoes(dim, '#2E2A2C', '#E9E2D6', { len: .25, wide: .074, high: .080, shine: .15 })], { face: 11, tints: { 1: '#6E7C88', 2: '#4A4650', 3: '#EFECE6', 4: '#EFC4A0' } });
}
function grandma() {
  const dim = GRANDMA, sk = B.skull({ wide: 1.0, k: .955, cheek: 1.08 }), h = knotted(dim, sk, { knot: [176, 18], r: .088 }), t = top(dim, false, { mat: 'silk', amount: .16, low: .05, wide: 1.06 }), Y = t.Y, tone = '#F6E6C8';
  const line = pts => sweep(pts.map(([y, z]) => [S.leave(t.body, [0, Y(y), z], [1, 0, 0], .5) + .003, Y(y), z, .0062, .0062]), () => [1, 0, 0], { n: 8, around: 5 });
  const spots = []; for (let i = 0; i < 46; i++) { const a = i * 137.5 * D, y = .665 + .385 * ((i + .5) / 46), c = [0, Y(y), 0], d = [cos(a), 0, sin(a)]; if (abs(d[2]) > .90 && y > .76) continue; const r = S.leave(t.body, c, d, .6), at = [d[0] * r, Y(y), d[2] * r], n = S.norm(S.slope(t.body.f, ...at, .01)), u = S.norm(S.cross(n, [0, 1, 0])), v = S.cross(n, u), m = 5, R = .017; const pos = [], uv = [], tri = []; pos.push(...S.add(at, S.mul(n, .0045))); uv.push(.5, .5); for (let k = 0; k < m * 2; k++) { const w = k / (m * 2) * 2 * PI + i, q = R * (k % 2 ? .52 : 1); pos.push(...S.add(S.add(at, S.mul(n, .003)), S.add(S.mul(u, cos(w) * q), S.mul(v, sin(w) * q)))); uv.push(0, 0); } for (let k = 0; k < m * 2; k++) tri.push(0, 1 + (k + 1) % (m * 2), 1 + k); spots.push({ pos, uv, tri, n }); }
  const flowers = together(...spots.map(q => { const g = S.cross(S.sub(q.pos.slice(3 * q.tri[1], 3 * q.tri[1] + 3), q.pos.slice(0, 3)), S.sub(q.pos.slice(3 * q.tri[2], 3 * q.tri[2] + 3), q.pos.slice(0, 3))); if (S.dot(g, q.n) < 0) for (let i = 0; i < q.tri.length; i += 3) [q.tri[i + 1], q.tri[i + 2]] = [q.tri[i + 2], q.tri[i + 1]]; return q; }));
  return folk(dim, [head(dim, sk, W, B.ear(sk, .255, .9)), hairOf(dim, h.st, W), h.piece, neck(dim, .052, ['top']), ...t.p, { name: 'stand', mesh: hoop([0, Y(1.152), 0], [.10, 1, 0], .0655, .0150, 16, 5, .7), mat: 'silk', amount: .2, color: W, tint: 1, open: .3, hold: hang.torso },
    { name: 'flowers', mesh: flowers, mat: 'petal', color: '#FFF1E2', open: .6, hold: hang.torso }, { name: 'piping', mesh: line([[1.135, .004], [1.105, -.020], [1.070, -.052], [1.030, -.086], [.96, -.112], [.86, -.110], [.76, -.118]]), mat: 'silk', amount: .3, color: tone, open: .5, hold: hang.torso },
    { name: 'knots', mesh: together(...[[1.115, -.012], [1.060, -.060], [.94, -.112], [.83, -.112]].map(([y, z]) => F.knob([S.leave(t.body, [0, Y(y), z], [1, 0, 0], .5) + .010, Y(y), z], .0115, .008))), mat: 'silk', color: tone, open: .5, hold: hang.torso },
    { name: 'jade', mesh: (() => { const c = armPoint(dim, -1, .262); return hoop(c, armDir(-1), .043, .0085, 14, 5); })(), mat: 'plain', amount: .8, color: '#5FAE86', open: .5, hold: hang.arm(dim, -1) },
    F.trousers(dim, { mat: 'cloth', color: W, tint: 2 }, { under: ['top'], w: .92 }), ...F.shoes(dim, '#6B3440', '#EDE3D4', { len: .215, wide: .064, high: .070, shine: .15 })], { face: 15, tints: { 1: '#8A5F86', 2: '#4B4350', 3: '#E9E6E0', 4: '#F1CBAA' } });
}
// ------------------------------------------------------------------ on the scooter
function rider() {
  const dim = HE, sk = B.skull({ k: 1 }), t = top(dim, true, { mat: 'cloth' }), Y = t.Y, C = [-.012, dim.head + .335, 0];
  const shell = S.egg(C, [.352, .345, .336]), hole = S.where((x, y, z) => { const yaw = abs(atan2(z, x + .03)) / D, h = y - dim.head; return (yaw - S.lerp(86, 64, S.smooth(.10, .44, h))) * D * .3; }), window = S.common(hole, S.below(dim.head + .455), .03), helmet = S.minus(S.common(shell, S.above(dim.head + .045), .02), S.common(window, S.egg(C, [.5, .5, .5])), .012);
  const visor = sheet(5, 15, (u, v) => { const a = (v - .5) * 150 * D, p = (6 + 34 * (1 - u)) * D, R = .366; return [C[0] + cos(a) * cos(p) * R + .004, C[1] + sin(p) * R, -sin(a) * cos(p) * (R - .014)]; });
  const band = []; for (let i = 0; i <= 14; i++) { const p = (52 + 138 * i / 14) * D; band.push([C[0] + cos(p) * .354, C[1] + sin(p) * .347, 0, .040, .005]); }
  return folk(dim, [head(dim, sk, W, null), { name: 'helmet', s: helmet, mat: 'plain', amount: .85, color: '#F5F1EA', h: .0115, err: .0006, keep: true, open: .1, hold: hang.look, under: [lift(dim, sk.s)], deep: .03 }, { name: 'stripe', mesh: sweep(band, p => S.sub(p, C), { n: 14, around: 4, box: .6 }), mat: 'plain', amount: .8, color: '#E24A55', open: .5, hold: hang.look },
    { name: 'visor', mesh: together(visor), sheer: true, mat: 'glass', color: [.60, .78, .88, .34], hold: hang.look },
    neck(dim, .068, ['top']), ...t.p, collar(dim, true, 1.247, W, { tint: 1 }), { name: 'chest', mesh: (() => { const m = patch(t.body, [0, 1, 2].map(q => [0, 1, 2, 3, 4].map(k => [1.03 - .045 * q, .004 + .150 * k / 4])), ahead, { lift: .004, fat: .008 }); return together(m, mirrored(m)); })(), mat: 'cloth', color: '#F6F2EC', open: .4, hold: hang.torso },
    F.trousers(dim, { mat: 'denim', color: W, tint: 2 }, { under: ['top'] }), ...sneakers(dim, [0, 0, dim.leg + .004], .265, .076, .102, '#F8F5F0', '#D6CBBd', ['trousers'])], { face: 8, tints: { 1: '#3E5C8E', 2: '#5A5F70' } });
}
// ------------------------------------------------------------------ what they carry
const alone = pieces => () => { const q = pieces(); return { sk: skeleton([['body', null, [0, 0, 0]]]), bind: {}, rest: {}, face: 0, tints: q.tints ?? {}, pieces: (q.list ?? q).map(p => ({ ...p, hold: () => ['body'] })) }; };
/** a paper bag; the hand holds its two cords at the origin */
const bag = () => ({ tints: { 1: '#F2A9C0' }, list: [
  { name: 'paper', s: S.brick([0, -.250, 0], [.105, .125, .046], .008), mat: 'plain', amount: .15, color: W, tint: 1, h: .016, err: .002, open: .3 },
  { name: 'mark', mesh: sheet(1, 14, (t, a) => { const w = a * 2 * PI; return [cos(w) * .040 * t, -.255 + sin(w) * .040 * t, -.0475]; }, true), mat: 'plain', amount: .1, color: '#FFFFFF', open: .8 },
  { name: 'cords', mesh: together(...[-1, 1].map(e => cordOf([[-.045, -.126, e * .034], [-.030, -.040, e * .012], [0, -.004, 0], [.030, -.040, e * .012], [.045, -.126, e * .034]], .0050, 10, 4))), mat: 'cloth', color: '#FFFDF6', open: .6 }] });
/** a walking stick; the hand holds it at the origin, `long` metres above the ground */
const cane = () => { const long = .66; return [{ name: 'stick', mesh: sweep([[.030, .052, 0, .0125, .0125], [.052, .060, 0, .0130, .0130], [.066, .036, 0, .0130, .0130], [.052, .012, 0, .0130, .0130], [.026, .040, 0, .013, .013], [.004, .044, 0, .0135, .0135], [0, .0, 0, .0135, .0135], [0, -long * .5, 0, .0125, .0125], [0, -long + .02, 0, .0115, .0115]].slice(4), () => [0, 0, 1], { n: 10, around: 6, tip: .010 }), mat: 'plain', amount: .5, color: '#7A5230', open: .5 },
  { name: 'crook', mesh: sweep([[0, -.02, 0, .0138, .0138], [0, .034, 0, .0138, .0138], [.016, .062, 0, .0138, .0138], [.046, .070, 0, .0138, .0138], [.072, .054, 0, .0138, .0138], [.078, .026, 0, .0130, .0130]], () => [0, 0, 1], { n: 12, around: 6, tip: .010, end: .010 }), mat: 'plain', amount: .5, color: '#8A5E38', open: .5 }, { name: 'foot', mesh: sweep([[0, -long + .035, 0, .016, .016], [0, -long, 0, .017, .017]], () => [0, 0, 1], { n: 1, around: 7, curve: false }), mat: 'plain', amount: .1, color: '#2B2622', open: .4 }]; };
/** the pointed straw hat of the island, standing on the head (origin = foot of the head) */
const outside = m => { const r = flipped(m); r.volume = 1; return r; };
const strawhat = () => { const y0 = .511, R = .470, H0 = .315, m = sheet(7, 32, (t, a) => { const w = a * 2 * PI, r = R * t; return [cos(w) * r - .01, y0 + H0 * pow(1 - t, .84) - .012 * t + .004 * cos(t * 44), -sin(w) * r]; }, true), under = sheet(4, 24, (t, a) => { const w = -a * 2 * PI, r = R * (.985 - .38 * (1 - t)); return [cos(w) * r - .01, y0 - .014 + H0 * pow(1 - r / R, .84), -sin(w) * r]; }, true), rim = hoop([-.01, y0 - .010, 0], [0, 1, 0], R, .0105, 32, 5);
  return [{ name: 'straw', mesh: outside(m), mat: 'cloth', color: (x, y, z, n, u, v) => { const r = Math.hypot(x + .01, z) / R; return S.mix(S.hex('#EFD694'), S.hex('#D2AE62'), .5 + .5 * cos(r * 44)); }, open: .7 }, { name: 'below', mesh: outside(under), mat: 'cloth', color: '#B89350', open: .35 }, { name: 'rim', mesh: rim, mat: 'cloth', color: '#C29A52', open: .6 }, { name: 'tie', mesh: hoop([-.012, y0 + .134, 0], [0, 1, 0], .312, .0115, 28, 5, 1.5), mat: 'silk', amount: .3, color: '#9E3B34', open: .5 }]; };
const glasses = () => [{ name: 'rims', mesh: spectacles(B.skull({ k: .985, cheek: 1.06 }), 0, .058, .0060), mat: 'gold', color: '#8A7048', open: .7 }];

export const people = { lad, pig, scooter, mate, miss, girl, gent, uncle, lady, madam, grandpa, grandma, rider, bag: alone(bag), cane: alone(cane), strawhat: alone(strawhat), glasses: alone(glasses) };
