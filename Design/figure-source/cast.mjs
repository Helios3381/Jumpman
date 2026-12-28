// All figures.
import { goods1, goods2, goods3, goods4, goods5 } from './goods.mjs';
import * as S from './sdf.mjs';
import * as B from './body.mjs';
import * as H from './hair.mjs';
import * as F from './formal.mjs';
import { skeleton } from './rig.mjs';
import { people } from './folk.mjs';
import { sweep, together, mirrored, onto, patch, ahead, sheet } from './sweep.mjs';
import { HIS, HERS, BIND, REST, SKIN_M, SKIN_W, HAIR_M, HAIR_W, D, hang, armPoint, armDir, armTurn, raise, lift, head, strands, hairOf, hoop, cordOf, arms, sleeve, sneakers } from './parts.mjs';
const { sin, cos, sqrt, min, max, abs, PI, atan2 } = Math;

// ------------------------------------------------------------------ groom, everyday clothes: charcoal tee, blue jeans with a turn-up, sling bag, watch
function hisCasual() {
  const dim = HIS, sk = B.skull({ k: 1.0 }), p = [], add = q => (p.push(q), q);
  add(head(dim, sk, SKIN_M, B.ear(sk)));
  add(hairOf(dim, H.his(sk, false), HAIR_M));
  add({ name: 'neck', s: S.tube([[0, 1.15, 0, .070], [0, 1.31, 0, .070]]), mat: 'skin', color: SKIN_M, h: 0.014, open: .62, hold: hang.torso, under: ['head', 'tee'] });
  // the tee: wide and soft
  const body = S.loft([[0.650, .170, .222, 0, .22], [0.71, .175, .227, 0, .22], [0.85, .176, .223, 0, .2], [1.00, .172, .214, 0, .16], [1.10, .160, .198, 0, .1], [1.175, .128, .163, 0, 0], [1.225, .092, .106, 0, 0], [1.255, .078, .083, 0, 0]], { round: 0.022, fold: (a, y) => 0.004 * sin(a * 4 + y * 11) * S.smooth(1.0, 0.68, y), pad: .01 });
  const sl = [-1, 1].map(e => sleeve(dim, e, [[-0.050, .058], [0.03, .076], [0.24, .092]], 0.180, 0.066)), tee = S.join(0.045, body, ...sl), charcoal = '#5F595E', trim = '#524C52';
  add({ name: 'tee', s: tee, mat: 'cloth', color: charcoal, h: 0.012, err: 0.0009, hold: hang.sleeved(dim, body, sl, [dim.hip + .06, dim.hip - .10, .6]) });
  add({ name: 'collar', mesh: hoop([0.002, 1.250, 0], [0.12, 1, 0], .0815, .0150, 22), mat: 'cloth', color: trim, open: .2, hold: hang.torso });
  // straight blue jeans down to the shoes, turned up once so that the pale inside of the denim shows
  const denim = { mat: 'denim', color: '#54709A' }, hem = .078, leg = e => S.tube([[0, dim.hip - .05, e * .094, .097], [.002, dim.hip - dim.knee, e * .101, .078], [-.002, 0, e * .102, .0725]], 8);
  const hips = S.loft([[dim.hip - .22, .086, .148, 0, .1], [dim.hip - .15, .116, .174, 0, .15], [dim.hip - .06, .140, .184, 0, .2], [dim.hip + .03, .140, .178, 0, .2], [dim.hip + .075, .136, .173, 0, .2]], { round: .02 });
  add({ name: 'jeans', s: S.join(0.045, S.join(0.015, ...[-1, 1].map(e => S.common(leg(e), S.above(hem), 0.010))), hips), h: 0.012, err: 0.0009, hold: hang.leg(dim), under: ['tee'], deep: 0.02, ...denim, uv: (x, y, z) => [(atan2(-z, x) / (2 * PI) + .5) * 20, y / 0.12], period: 20 });
  for (const e of [-1, 1]) add({ name: 'turnup' + (e < 0 ? 'L' : 'R'), s: S.wear(leg(e), -.010, .0125, S.both(S.above(hem - .006), S.below(hem + .050)), .009), mat: 'denim', color: '#A9BCD6', h: 0.0080, err: .0008, hold: hang.foot, under: ['jeans'], deep: .004, uv: (x, y, z) => [(atan2(-(z - e * .102), x) / (2 * PI) + .5) * 9, y / .12], period: 9 });
  p.push(...sneakers(dim, [0, 0, .1], 0.275, 0.080, 0.114, '#FBF8F4', '#E3DACE', ['jeans', 'turnup*']));
  p.push(...arms(dim, SKIN_M, { r: [0.055, 0.052, 0.047], reach: 0.335, k: 1.10, from: .01, top: .038 }));
  // sling bag: from the far shoulder to the hip on the camera side
  const a = [0, 1.215, 0.100], b = [0, 0.800, -0.225], n = S.norm([0, b[2] - a[2], a[1] - b[1]]), dark = '#2B2930';
  const loop = []; for (let i = 0; i <= 24; i++) { const w = i / 24 * 2 * PI + .1, f = (1 + cos(w)) / 2, y = b[1] + (a[1] - b[1]) * f, z = b[2] + (a[2] - b[2]) * f; loop.push([sin(w) * .2, y, z]); }
  add({ name: 'strap', mesh: sweep(loop.slice(0, 24).map(q => { const c = [0, 1.0, -.055], d = S.norm(S.sub(q, c)), r = S.leave(tee, c, d, .8) + .004; return [...S.add(c, S.mul(d, r)), .029, .0065]; }), q => S.slope(tee.f, q[0], q[1], q[2], .01), { n: 40, around: 6, box: .6, closed: true }), mat: 'cloth', color: dark, open: .3, hold: hang.torso });
  const R = S.turn(0, 56, 8), at = [0.158, 0.772, -0.186];
  add({ name: 'bag', s: S.join(0.010, S.put(S.brick([0, 0, 0], [0.080, 0.096, 0.050], 0.034), at, R), S.put(S.brick([0.004, -0.030, -0.046], [0.060, 0.052, 0.024], 0.019), at, R)), mat: 'leather', amount: 0.2, color: dark, h: 0.010, hold: hang.torso, under: ['tee'], deep: .01 });
  add({ name: 'zip', s: S.join(0, S.put(S.tube([[-0.058, .060, -.044, .0058], [0, .070, -.047, .0058], [0.058, .060, -.044, .0058]], 8), at, R), S.put(S.tube([[-0.038, .014, -.068, .005], [0.046, .014, -.068, .005]]), at, R)), mat: 'plain', amount: .6, color: '#7B7882', h: 0.0065, hold: hang.torso, under: ['bag'], deep: .002 });
  const fore = S.tube([[...armPoint(dim, -1, 0.1), .0535], [...armPoint(dim, -1, 0.335), .047]]), w = 0.290, wp = armPoint(dim, -1, w);
  add({ name: 'watch', s: S.join(0.004, S.wear(fore, -0.006, 0.017, S.slab(wp, armDir(-1), 0.018), 0.006), S.put(S.brick([0, 0, -0.055], [0.027, 0.030, 0.013], 0.009), wp, armTurn(-1))), mat: 'leather', amount: 0.45, color: '#26252B', h: 0.009, hold: hang.arm(dim, -1), under: ['armL'], deep: .002 });
  add({ name: 'screen', s: S.put(S.brick([0, 0, -0.0675], [0.018, 0.021, 0.0045], 0.004), wp, armTurn(-1)), mat: 'plain', amount: .8, color: '#86AECE', h: 0.006, hold: hang.arm(dim, -1) });
  return { sk: skeleton(B.bones(dim)), bind: BIND, rest: REST, face: 0, pieces: p };
}

// ------------------------------------------------------------------ bride
function herHead(dim, { wisps = 1, knot: spot = null, fringe = false } = {}) {
  const sk = B.skull({ wide: 0.985, k: 0.965 }), style = H.gathered(sk, { wisps, knot: spot, fringe }), p = [];
  p.push(head(dim, sk, SKIN_W, B.ear(sk, .262, .84)), hairOf(dim, style, HAIR_W));
  if (style.wisps) p.push({ ...strands('wisps', null, HAIR_W, () => [0, 1, 0], { open: .4 }), mesh: raise(style.wisps, dim.head) });
  const knot = S.add(style.at(0.022), [0, dim.head, 0]);
  return { sk, p, knot, tail: S.sub(knot, [0, dim.head, 0]) };
}
/** the low ponytail with a soft pink ribbon, and little flowers at the ears */
function pony(dim, h, tone) {
  const at = h.knot, n = [-0.42, 0.10, -0.90], c = S.add(at, [-0.030, 0.024, -0.054]), r = H.ribbon(c, n, 1.16), p = [], t = H.tail(at, 0.98);
  p.push(strands('tail', t, HAIR_W, t.flow, { hold: hang.tail, h: 0.010 }));
  p.push({ name: 'bow', s: r.bow, mat: 'silk', amount: .55, color: tone, h: 0.0085, err: .0007, hold: hang.look }, { name: 'ends', mesh: r.ends, mat: 'silk', amount: .5, color: tone, open: .4, hold: (x, y, z) => ['look', 'tail', S.smooth(at[1] + .01, at[1] - .06, y)] });
  return p;
}
function earrings(dim, h, tone, heart, r = 0.056) {
  const p = [];
  for (const e of [-1, 1]) { const y = 0.170, b = B.blossom([0.002, dim.head + y, e * (S.leave(h.sk.s, [0.002, y, 0], [0, 0, 1], 0.6) + 0.016)], [0.34, 0.04, e], r, { fat: .46, cup: .22 }); p.push({ name: 'ear' + (e < 0 ? 'L' : 'R'), s: b.petals, mat: 'petal', color: tone, h: 0.0062, hold: hang.look }, { name: 'pearl' + (e < 0 ? 'L' : 'R'), s: b.heart, mat: 'pearl', color: heart, h: 0.006, hold: hang.look }); }
  return p;
}

// everyday clothes: yellow T-shirt, pink skirt, canvas bag
function herCasual() {
  const dim = HERS, h = herHead(dim, { fringe: true }), p = [...h.p, ...pony(dim, h, '#FACBD8'), ...earrings(dim, h, '#FDDAE1', '#FFF8F0')], add = q => (p.push(q), q);
  add({ name: 'neck', s: S.tube([[0, 1.06, 0, .054], [0, 1.21, 0, .054]]), mat: 'skin', color: SKIN_W, h: 0.013, open: .62, hold: hang.torso, under: ['head', 'tee'] });
  const body = S.loft([[0.730, .152, .184, 0, .06], [0.78, .142, .171, 0, .06], [0.86, .137, .163, 0, .05], [0.95, .144, .169, .004, .04], [1.03, .134, .159, .002, 0], [1.085, .106, .132, 0, 0], [1.125, .077, .091, 0, 0], [1.15, .063, .069, 0, 0]], { round: 0.012, fold: (a, y) => 0.0052 * sin(a * 7 + .8 * sin(a * 2 + 1)) * S.smooth(0.90, 0.735, y) + .0030 * sin(a * 3 + y * 26) * S.smooth(1.02, .90, y) * S.smooth(.74, .82, y), pad: .015 });
  const sl = [-1, 1].map(e => sleeve(dim, e, [[-0.040, .050], [0.03, .066], [0.18, .078]], 0.124, 0.052)), tee = S.join(0.038, body, ...sl);
  add({ name: 'tee', s: tee, mat: 'cloth', color: '#FFE47C', h: 0.0110, err: 0.0008, hold: hang.sleeved(dim, body, sl, [0.84, 0.735, 0.3]) });
  add({ name: 'collar', mesh: hoop([0.001, 1.143, 0], [0.12, 1, 0], .0660, .0130, 24), mat: 'cloth', color: '#FFD75E', open: .2, hold: hang.torso });
  // a pink skirt down to the knee: satin in soft folds with a lighter ribbon along the edge, white socks with a little frill
  const pink = '#F59DB8', W = 14, rows = [[.386, .236, .262, -.004, 0], [.43, .224, .250, -.003, 0], [.50, .201, .228, 0, 0], [.58, .172, .201, 0, 0], [.66, .145, .176, 0, 0], [.72, .129, .159, 0, 0], [.785, .118, .146, 0, 0]];
  const fold = (a, y) => .0125 * cos(a * W + .5 * sin(a * 2)) * S.smooth(.755, .47, y), outer = S.loft(rows, { round: .007, fold, pad: .02 });
  const lining = S.loft([[.33, .208, .234, -.004, 0], [.42, .192, .218, -.003, 0], [.455, .172, .198, 0, 0]], { round: .03, pad: .02 });
  const hold = (x, y, z) => ['skirt', x > 0 ? 'skirtF' : 'skirtB', S.smooth(.73, .47, y) * S.smooth(0, .10, abs(x))];
  add({ name: 'skirt', s: S.minus(outer, lining, .006), mat: 'silk', amount: .42, color: (x, y) => S.mix(S.hex(pink), S.hex('#F9B9CC'), S.smooth(.62, .40, y)), h: .0118, err: .0008, open: .22, hold, under: ['tee'], deep: .03 });
  const edge2 = []; for (let i = 0; i < 70; i++) { const a = i / 70 * 2 * PI; edge2.push([cos(a) * .23, .404, sin(a) * .25]); }
  add({ name: 'ribbon', mesh: sweep(onto(outer, edge2, .0125, .0050, { lift: .0015 }), q => S.slope(outer.f, q[0], q[1], q[2], .01), { n: 70, around: 5, box: .5, closed: true, curve: false }), mat: 'silk', amount: .5, color: '#FFE3EB', open: .45, hold });
  for (const e of [-1, 1]) {
    const n = e < 0 ? 'L' : 'R', q = [[0, .60, e * .082, .066], [.002, .46, e * .084, .061], [.004, .36, e * .085, .056], [-.002, .26, e * .086, .055], [-.004, .17, e * .087, .046], [-.004, .10, e * .087, .040]];
    add({ name: 'leg' + n, s: S.tube(q, 10), mesh: sweep(q.map(v => [...v, v[3]]), () => [1, 0, 0], { n: 12, around: 12 }), mat: 'skin', color: SKIN_W, open: .3, hold: hang.leg(dim) });
    add({ name: 'sock' + n, s: S.common(S.tube([[-.004, .20, e * .087, .0520], [-.006, .06, e * .087, .0505]]), S.below(.142), .010), mat: 'cloth', color: '#FFFDFA', h: .010, hold: hang.foot, under: ['shoe' + n], deep: .01 });
    add({ name: 'frill' + n, mesh: sheet(2, 30, (t, a) => { const w = a * 2 * PI, r = .046 + .014 * t + .0035 * t * cos(w * 10); return [-.004 + cos(w) * r, .143 + .004 * (1 - t) - .010 * t * t + .003 * t * cos(w * 10), e * .087 + sin(w) * r]; }, true), mat: 'cloth', color: '#FFFDFA', open: .55, hold: hang.foot });
  }
  p.push(...sneakers(dim, [0.004, 0, .087], 0.222, 0.065, 0.092, '#FCF9F5', '#EAD9C0', ['sock*']));
  p.push(...arms(dim, SKIN_W, { r: [0.042, 0.040, 0.036], reach: 0.308, k: 0.95, from: .01, top: .030 }));
  const T = S.turn(-6, 8, 2), at = [-0.050, 0.630, 0.272];
  add({ name: 'tote', s: S.join(0.03, S.put(S.brick([0, 0, 0], [0.122, 0.140, 0.030], 0.028), at, T), S.put(S.egg([0, -0.045, 0.006], [0.095, 0.085, 0.046]), at, T)), mat: 'cloth', color: '#F4EAD6', h: 0.012, hold: hang.torso });
  add({ name: 'handle', mesh: together(...[-1, 1].map(k => sweep([[-0.050 + k * .066, .752, .268, .014, .005], [-0.026 + k * .046, .87, .258, .014, .005], [k * .024, 1.00, .226, .015, .005], [k * .016, 1.085, .170, .015, .005], [k * .010, 1.128, .110, .015, .005], [k * .008, 1.12, .07, .015, .005]], () => [0, 0.35, 1], { n: 12, around: 6, box: .5 }))), mat: 'cloth', color: '#E9DCC2', open: .3, hold: hang.torso });
  return { sk: skeleton(B.bones({ ...dim, tail: h.tail })), bind: BIND, rest: REST, face: 4, pieces: p };
}

// ------------------------------------------------------------------ the wedding: brown pinstripe with waistcoat; ivory lace
const cutaway = (low, mid, high, button) => S.table([[.55, low], [.66, low * .92], [button - .04, mid], [button, mid], [1.00, (mid + high) / 2], [1.10, high], [1.20, high * .92], [1.25, high * .8]]);
function hisFormal(kind) {
  const dim = HIS, sk = B.skull({ k: 1.0 }), p = [];
  p.push(head(dim, sk, SKIN_M, B.ear(sk)), hairOf(dim, H.his(sk, true), HAIR_M));
  if (kind === 'wedding') {
    const cloth = { mat: 'suit', color: '#6B574E', amount: .55 };
    const q = F.suit(dim, { cloth, open: cutaway(.105, .062, .070, .86), lapel: [1.205, 1.105, .80, .066], vest: { v: .985, foot: .728, stud: '#2B2226', tone: '#7D6659' }, bow: '#1E1B21', flower: { petal: '#FFFDF8', heart: '#F0D58A', leaf: '#5E8A4C', ribbon: '#FFFFFF' } });
    p.push(...q.p, F.trousers(dim, cloth, { under: ['coat', 'shirt'] }), ...F.shoes(dim, '#6E4630', '#2E211C'));
  } else {
    const cloth = { mat: 'suit', color: '#35343C', amount: 0 };
    const q = F.suit(dim, { cloth, open: cutaway(.030, .003, .058, .87), lapel: [1.205, 1.095, .885, .066], button: [[.865, '#17161B']], tie: '#7E1F35', chain: '#EBC263' });
    p.push(...q.p, F.trousers(dim, cloth, { under: ['coat', 'shirt'] }), ...F.shoes(dim, '#25232A', '#17161A', { shine: .8 }));
  }
  return { sk: skeleton(B.bones(dim)), bind: BIND, rest: REST, face: 0, pieces: p };
}

/** her long veil, from the bun down the back */
function veilOf(dim, knot) {
  const y0 = dim.head, top = [-.235, y0 + .400, 0];
  const m = sheet(12, 23, (t, a) => {
    const w = (a - .5) * 2, k = S.smooth(0, 1, t), wide = S.lerp(.085, .40, Math.pow(t, .8)), y = y0 + .415 - t * .98 - .03 * abs(w) * t, fold = .030 * k * cos(w * 17), back = -.255 - .150 * S.smooth(0, .35, t) - .10 * t * t;
    const c = w * (1.05 + .35 * t); return [back + (1 - cos(c)) * wide * .9 + fold, y, sin(c) * wide * .92 + fold * .4 * w];
  });
  return { name: 'veil', mesh: m, sheer: true, mat: 'tulle', color: (x, y, z, n, u, v) => [1, .985, .97, .20 + .22 * S.smooth(.86, 1, v) + .22 * S.smooth(.80, 1, abs(u - .5) * 2) + .25 * S.smooth(.06, 0, v)], hold: (x, y) => ['look', 'tail', S.smooth(y0 + .36, y0 + .02, y)] };
}
function drops(dim, h, tone, metal, long = .060) {
  const y = .150, z = S.leave(h.sk.s, [0, y + .03, 0], [0, 0, 1], .6) + .012, one = e => F.knob([0, 0, 0], .01, .01), p = [];
  p.push({ name: 'drops', s: S.join(.002, ...[1, -1].flatMap(e => [S.ball([.004, dim.head + y + .030, e * z], .0135), S.ball([.006, dim.head + y + .006, e * z], .0085), S.egg([.006, dim.head + y - .022, e * z], [.012, .022, .012])])), mat: metal, color: tone, h: .0062, open: .5, hold: hang.look });
  return p;
}
function herGown(kind) {
  const dim = HERS, red = kind === 'engaged', h = herHead(dim, { wisps: red ? 1 : 0, knot: red ? [150, -14] : [158, -16] }), p = [...h.p];
  const c = S.add(h.knot, [-.040, .006, -.012]), b = H.bun(c, red ? .092 : .086, [-.75, .05, -.66]);
  p.push(strands('bun', b, HAIR_W, b.flow, { hold: hang.look, h: .0105 }));
  p.push(F.bareTop(dim, SKIN_W));
  if (!red) {
    p.push(...F.gown(dim, { tone: '#FBF4E8', veil: '#FFFAF2', edge: '#FFFDF7', sash: '#F6E4D8' }).p, ...drops(dim, h, '#FFFFFF', 'pearl'), veilOf(dim, h.knot));
    // a comb of pearls and leaves above the bun, seen from the camera's side
    const pins = [], beads = []; for (let i = 0; i < 7; i++) { const t = i / 6, q = h.sk.on(92 + t * 50, 38 - 16 * t + 9 * sin(t * PI), .052 - .012 * t); beads.push(S.ball([q[0], q[1] + dim.head, q[2]], i % 2 ? .0125 : .0175)); }
    p.push({ name: 'comb', s: S.join(.003, ...beads), mat: 'pearl', color: '#FFFBF4', h: .0068, open: .5, hold: hang.look });
    p.push(...F.shins(dim, SKIN_W), ...F.shoes(dim, '#FBF3EA', '#E8D9C8', { len: .215, wide: .060, high: .080, shine: .6 }));
  } else {
    const silk = '#B3162E'; p.push(...F.gown(dim, { tone: '#D3162C', veil: '#E8283C', edge: '#E32A40' }).p);
    // red blossoms on both sides of the head
    const list = [[72, 36, .050], [90, 26, .056], [88, 46, .042], [-74, 32, .050], [-92, 24, .044]].map(([a, q, r]) => { const at = h.sk.on(a, q, .052), v = h.sk.dir(a, q); return B.blossom([at[0], at[1] + dim.head, at[2]], S.norm([v[0] + .25, v[1] * .6, v[2]]), r, { fat: .5, cup: .4, turn: a }); });
    p.push({ name: 'blooms', s: S.join(.002, ...list.map(q => q.petals)), mat: 'petal', color: '#E0203A', h: .0068, open: .35, hold: hang.look }, { name: 'bloomhearts', s: S.join(0, ...list.map(q => q.heart)), mat: 'gold', color: '#F3CE6E', h: .0065, open: .5, hold: hang.look });
    p.push(...drops(dim, h, '#D91E38', 'pearl'));
    // choker with two long ribbons, and a fine necklace
    const neck = S.tube([[0, 1.0, 0, .053], [0, 1.25, 0, .053]]), y = dim.shoulder + .070;
    p.push({ name: 'choker', mesh: hoop([0, y, 0], [.10, 1, 0], .0565, .016, 20, 6, .45), mat: 'silk', amount: .6, color: silk, open: .5, hold: hang.torso });
    const long = (e, l) => sweep([[-.056, y, e * .012, .016, .005], [-.120, y - .040, e * .030, .021, .005], [-.158, y - .16, e * .044, .024, .005], [-.150, y - .34, e * .052, .025, .005], [-.176, y - .50, e * .058, .026, .005], [-.215, y - .62 * l, e * .074, .027, .005], [-.245, y - .74 * l, e * .070, .026, .005]], () => [-1, .25, 0], { n: 16, around: 6, box: .5 });
    const bow = H.ribbon([-.066, y + .004, 0], [-1, .1, 0], .62);
    p.push({ name: 'tails', mesh: together(long(1, 1), long(-1, 1.08)), mat: 'silk', amount: .6, color: silk, open: .45, hold: (x, y1) => y1 > .80 ? ['torso'] : ['torso', 'skirtB', S.smooth(.80, .60, y1)] }, { name: 'knot', s: bow.bow, mat: 'silk', amount: .6, color: silk, h: .0078, open: .4, hold: hang.torso });
    const skin = p.find(o => o.name === 'skin').s; p.push({ name: 'necklace', mesh: F.draped(skin, { zw: .062, top: dim.shoulder + .044, low: dim.shoulder - .030, back: dim.shoulder + .080, lift: .004, n: 46, r: [.0042, .0074] }), mat: 'gold', color: '#F0C661', open: .6, hold: hang.torso });
    p.push(...F.shins(dim, SKIN_W), ...F.shoes(dim, '#C81A30', '#6E1420', { len: .215, wide: .060, high: .080, shine: .7 }));
  }
  return { sk: skeleton(B.bones({ ...dim, tail: h.tail })), bind: BIND, rest: REST, face: 4, pieces: p };
}

/** a cup of bubble tea, standing on the origin */
function cup() {
  const wall = S.loft([[0, .030, .030, 0, 0], [.10, .040, .040, 0, 0]], { round: .004 });
  const pearls = []; for (let i = 0; i < 11; i++) { const a = i * 2.4, r = .0275 - (i > 7 ? .004 : 0); pearls.push(S.ball([cos(a) * r, .012 + .0125 * Math.floor(i / 5) + .004 * (i % 2), sin(a) * r], .0088)); }
  return [{ name: 'tea', s: S.loft([[.002, .0295, .0295, 0, 0], [.088, .0385, .0385, 0, 0]], { round: .004 }), mat: 'plain', amount: .75, color: (x, y) => S.mix(S.hex('#B77B4C'), S.hex('#E9CBA2'), S.smooth(.02, .085, y)), h: .0082, open: .4 },
    { name: 'pearls', s: S.join(0, ...pearls), mat: 'plain', amount: .8, color: '#3A211A', h: .0060, open: .4 },
    { name: 'lid', s: S.join(.003, S.loft([[.088, .0425, .0425, 0, 0], [.099, .0425, .0425, 0, 0]], { round: .004 }), S.common(S.egg([0, .096, 0], [.038, .020, .038]), S.above(.092), .003)), mat: 'plain', amount: .8, color: '#FFF6F2', h: .0075, open: .5 },
    { name: 'straw', mesh: sweep([[0, .06, 0, .0072, .0072], [.012, .175, -.004, .0072, .0072]], () => [1, 0, 0], { n: 1, around: 7, curve: false }), mat: 'plain', amount: .5, color: '#F2748C', open: .5 }];
}
/** a round silk fan with the sign of double happiness on both sides; the hand holds the middle of its handle */
function fan() {
  const R = .128, y = .225, gold = '#EFC565', face = e => sheet(5, 28, (t, a) => { const r = R * t, w = a * 2 * PI; return [cos(w) * r * e, y + sin(w) * r, e * .004 * (1 - t * t) * 0 + e * .0035]; }, true);
  const sign = e => { // 囍: two times the same sign, strokes as [x0, y0, x1, y1] on a grid of 10 by 20
    const q = [[1, 18, 9, 18], [5, 20, 5, 15], [2, 15, 8, 15], [2, 13, 8, 13], [2, 13, 2, 10.4], [8, 13, 8, 10.4], [2, 10.4, 8, 10.4], [3.4, 9.4, 4, 7.4], [6.6, 9.4, 6, 7.4], [0, 7, 10, 7], [2, 5, 8, 5], [2, 5, 2, 1], [8, 5, 8, 1], [2, 1, 8, 1]], list = [];
    for (const o of [-10.4, .4]) for (const [a, b, c, d] of q) list.push(sweep([[(a + o) * .0078 * -e, y + (b - 10.4) * .0078, e * .0062, .0040, .0016], [(c + o) * .0078 * -e, y + (d - 10.4) * .0078, e * .0062, .0040, .0016]], () => [0, 0, e], { n: 1, around: 4, box: .8, curve: false, tip: .003, end: .003 }));
    return together(...list); };
  const rim = []; for (let i = 0; i < 26; i++) { const a = i / 26 * 2 * PI; rim.push([cos(a) * R, y + sin(a) * R, 0, .0085, .0085]); }
  return [{ name: 'silk', mesh: together(face(1), face(-1)), mat: 'silk', amount: .5, color: (x, v) => S.mix(S.hex('#E2263F'), S.hex('#B51229'), S.smooth(.05, .13, Math.hypot(x, v - y))), open: .6 },
    { name: 'rim', mesh: sweep(rim, () => [0, 0, 1], { n: 26, around: 6, closed: true, curve: false }), mat: 'gold', color: gold, open: .6 },
    { name: 'sign', mesh: together(sign(1), sign(-1)), mat: 'gold', color: '#FFDE8A', open: .8 },
    { name: 'handle', mesh: sweep([[0, -.075, 0, .0095, .0095], [0, .02, 0, .0085, .0085], [0, .10, 0, .0080, .0080]], () => [0, 0, 1], { n: 3, around: 7, tip: .006 }), mat: 'plain', amount: .5, color: '#6A3A22', open: .5 },
    { name: 'tassel', mesh: together(sweep([[0, -.075, 0, .003, .003], [.004, -.105, 0, .003, .003]], () => [0, 0, 1], { n: 1, around: 5, curve: false }), sweep([[.004, -.100, 0, .007, .007], [.004, -.115, 0, .011, .011], [.004, -.165, 0, .012, .012]], () => [0, 0, 1], { n: 3, around: 7 })), mat: 'silk', amount: .3, color: '#F0C25C', open: .5 }];
}
const alone = pieces => () => ({ sk: skeleton([['body', null, [0, 0, 0]]]), bind: {}, rest: {}, face: 0, pieces: pieces().map(p => ({ ...p, hold: () => ['body'] })) });

export const props = { cup: alone(cup), bouquet: alone(() => F.bouquet(['#FFF6EC', '#F7C9CF', '#FDE3DC'], '#6D9460', '#FFFDF9')), fan: alone(fan) };
export const cast = { ...people, ...props, ...goods1, ...goods2, ...goods3, ...goods4, ...goods5, him: hisCasual, her: herCasual, groom: () => hisFormal('wedding'), bride: () => herGown('wedding'), fiance: () => hisFormal('engaged'), fiancee: () => herGown('engaged') };
