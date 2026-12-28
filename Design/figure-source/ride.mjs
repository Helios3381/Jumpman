// What charges at the couple: a round little scooter and the miso pig. Both look towards +x and stand on the ground.
import * as S from './sdf.mjs';
import * as B from './body.mjs';
import { skeleton } from './rig.mjs';
import { sweep, together, mirrored, onto, patch, ahead, sheet } from './sweep.mjs';
import { BIND, REST, D, hang, armPoint, armTurn, hoop, cordOf } from './parts.mjs';
const { sin, cos, sqrt, min, max, abs, PI, atan2, pow } = Math;
const both = m => together(m, mirrored(m));

// ------------------------------------------------------------------ the scooter
export const SCOOTER = { wheel: .245, front: [.615, .245], rear: [-.585, .245], seat: [-.24, .745], floor: .452, grip: [.165, 1.095] };
export function scooter() {
  const R = SCOOTER.wheel, F = SCOOTER.front, Q = SCOOTER.rear, red = '#D9343F', cream = '#FFF4E2', chrome = '#D5D8E0', dark = '#2A272E', p = [], add = q => (p.push(q), q);
  // painted body: a full tail, a floor, a shield that leans back
  const tail = S.join(.10, S.put(S.egg([0, 0, 0], [.40, .215, .205]), [-.49, .505, 0], S.turn(0, 0, -5)), S.brick([-.33, .56, 0], [.24, .135, .135], .08));
  const shield = S.strand([[.475, .395, 0, .13, .05], [.470, .52, 0, .200, .040], [.430, .70, 0, .225, .036], [.375, .88, 0, .215, .036], [.325, 1.02, 0, .150, .038]], () => [1, .32, 0], { n: 14 });
  const floor = S.brick([.12, .395, 0], [.36, .055, .175], .045), column = S.tube([[.40, .80, 0, .085], [.30, 1.02, 0, .075], [.268, 1.105, 0, .070]]);
  const arch = S.put(S.egg([0, 0, 0], [.285, .285, .5]), [Q[0], Q[1] - .02, 0]);
  const paint = S.minus(S.join(.07, S.join(.10, tail, floor), S.join(.05, shield, column)), arch, .02);
  add({ name: 'paint', s: paint, mat: 'plain', amount: .86, color: '#FFFFFF', tint: 1, h: .0165, err: .0011 });
  const guard = S.minus(S.common(S.egg([F[0] - .008, F[1] + .020, 0], [.322, .310, .122]), S.above(F[1] + .085 + .30 * F[0], -.30), .02), S.egg([F[0], F[1], 0], [.272, .272, .5]), .012);
  add({ name: 'guard', s: guard, mat: 'plain', amount: .86, color: '#FFFFFF', tint: 1, h: .0150, err: .0011 });
  // cream lines
  const edge = []; for (const [x, y, w] of [[.488, .46, .172], [.482, .56, .212], [.452, .70, .226], [.400, .88, .212], [.362, .98, .172]]) edge.push([x, y, -w]); const rim = [...edge, [.342, 1.040, -.085], [.336, 1.052, 0], [.342, 1.040, .085], ...edge.slice().reverse().map(q => [q[0], q[1], -q[2]])];
  add({ name: 'rim', mesh: sweep(rim.map(q => [...q, .0125, .0125]), () => [1, 0, 0], { n: 34, around: 6, tip: .01, end: .01 }), mat: 'plain', amount: .7, color: cream, open: .4 });
  const line = []; for (let i = 0; i <= 12; i++) { const x = -.83 + .62 * i / 12, y = .575 + .035 * sin(i / 12 * PI), c = [x, y, 0], r = S.leave(paint, c, [0, 0, -1], .5); line.push([x, y, -r - .002, .0135, .0085]); }
  add({ name: 'line', mesh: both(sweep(line, () => [0, 0, -1], { n: 14, around: 5, tip: .006, end: .006 })), mat: 'plain', amount: .7, color: cream, open: .4 });
  // wheels
  for (const [n, c] of [['F', F], ['R', Q]]) {
    add({ name: 'tyre' + n, mesh: hoop([c[0], c[1], 0], [.001, 0, 1], R - .062, .062, 26, 10, 1), mat: 'plain', amount: .12, color: dark, open: .2 });
    add({ name: 'wheel' + n, s: S.join(.01, S.common(S.egg([c[0], c[1], 0], [.145, .145, .062]), S.where((x, y, z) => abs(z) - .046), .01), S.egg([c[0], c[1], 0], [.050, .050, .070])), mat: 'plain', amount: .8, color: (x, y) => Math.hypot(x - c[0], y - c[1]) < .062 ? S.hex(chrome) : S.hex(cream), h: .0150, err: .0009, open: .25 });
  }
  add({ name: 'fork', mesh: both(cordOf([[F[0], F[1], -.085], [.560, .40, -.088], [.500, .56, -.060]], .021, 6, 7)), mat: 'plain', amount: .85, color: chrome, open: .3 });
  add({ name: 'engine', s: S.join(.03, S.brick([-.26, .33, 0], [.24, .060, .10], .04), S.tube([[-.30, .275, .115, .034], [-.58, .245, .135, .036], [-.84, .285, .140, .048]]), S.tube([[-.58, .245, -.13, .05], [-.40, .29, -.11, .055]])), mat: 'plain', amount: .6, color: '#55525C', h: .0165, err: .0014 });
  // seat, rack and case
  add({ name: 'seat', s: S.join(.05, S.egg([-.175, .700, 0], [.135, .062, .125]), S.brick([-.36, .698, 0], [.19, .040, .125], .038), S.egg([-.50, .715, 0], [.125, .060, .130])), mat: 'leather', amount: .45, color: '#7B4A34', h: .0150, err: .0011 });
  const cx = -.755, cy = .925; add({ name: 'case', s: S.brick([cx, cy, 0], [.150, .130, .165], .045), mat: 'leather', amount: .5, color: '#9A6A45', h: .0170, err: .0012 });
  add({ name: 'lid', s: S.common(S.brick([cx, cy + .004, 0], [.158, .136, .173], .048), S.above(cy + .060), .012), mat: 'plain', amount: .7, color: cream, h: .0165, err: .0012, under: ['case'], deep: .02 });
  add({ name: 'belts', mesh: both(sweep([[cx + .162, cy + .10, .085], [cx + .163, cy, .085], [cx + .160, cy - .10, .085]].map(q => [...q, .017, .006]), () => [1, 0, 0], { n: 4, around: 5, box: .5 })), mat: 'leather', amount: .4, color: '#5E3B28', open: .4 });
  add({ name: 'catch', mesh: together(...[-1, 1].map(e => { const z = e * .178; return sweep([[cx - .05, cy + .055, z, .020, .007], [cx + .05, cy + .055, z, .020, .007]], () => [0, 0, e], { n: 1, around: 6, curve: false, tip: .005, end: .005 }); })), mat: 'gold', color: '#E3C27A', open: .5 });
  add({ name: 'rack', mesh: both(cordOf([[-.50, .74, .105], [-.62, .780, .110], [-.90, .785, .105], [-.925, .770, .06]], .0125, 8, 6)), mat: 'plain', amount: .9, color: chrome, open: .3 });
  // handlebar, lamp, mirrors
  const G = SCOOTER.grip; add({ name: 'bar', mesh: both(cordOf([[.268, 1.115, 0], [.250, 1.135, .10], [.205, 1.120, .19], [G[0], G[1], .345]], .0150, 8, 7)), mat: 'plain', amount: .9, color: chrome, open: .35 });
  add({ name: 'grips', mesh: both(sweep([[.190, 1.112, .215, .026, .026], [G[0] + .008, G[1] + .003, .300, .025, .025], [G[0], G[1], .360, .026, .026]], () => [1, 0, 0], { n: 3, around: 8, tip: .012, end: .012 })), mat: 'plain', amount: .15, color: dark, open: .3 });
  add({ name: 'lamp', s: S.join(.02, S.egg([.300, 1.130, 0], [.092, .080, .092]), S.tube([[.30, 1.13, 0, .066], [.352, 1.134, 0, .068]])), mat: 'plain', amount: .86, color: '#FFFFFF', tint: 1, h: .0145, err: .0009, under: ['paint'] });
  add({ name: 'ring', mesh: hoop([.408, 1.138, 0], [1, .05, 0], .064, .0105, 20, 6), mat: 'plain', amount: .9, color: chrome, open: .5 });
  add({ name: 'glow', s: S.egg([.402, 1.138, 0], [.030, .060, .060]), mat: 'plain', amount: .9, color: '#FFF3BE', h: .0120, open: 1 });
  add({ name: 'stalks', mesh: both(cordOf([[.235, 1.13, .135], [.262, 1.235, .200], [.270, 1.300, .225]], .0085, 5, 5)), mat: 'plain', amount: .9, color: chrome, open: .5 });
  add({ name: 'mirrors', s: S.join(0, ...S.pair(S.put(S.egg([0, 0, 0], [.018, .046, .052]), [.270, 1.335, .232], S.turn(0, -14, 0)))), mat: 'plain', amount: .95, color: (x, y, z, n) => n[0] < -.6 ? S.hex('#EAF2F8') : S.hex(chrome), h: .0110, open: .5 });
  // rear light and plate
  add({ name: 'light', s: S.egg([S.leave(paint, [-.5, .60, 0], [-1, 0, 0], .6) * -1 - .5 + .006, .600, 0], [.030, .036, .070]), mat: 'plain', amount: .9, color: '#FF5A4A', h: .0115, open: .9 });
  add({ name: 'plate', s: S.put(S.brick([0, 0, 0], [.007, .045, .082], .006), [-.895, .440, 0], S.turn(0, 0, 12)), mat: 'plain', amount: .4, color: '#F8F8F4', h: .0125, open: .5 });
  return { sk: skeleton([['body', null, [0, 0, 0]]]), bind: {}, rest: {}, face: 0, tints: { 1: red }, pieces: p.map(q => ({ ...q, hold: () => ['body'] })) };
}

// ------------------------------------------------------------------ the miso pig
export function pig() {
  const dim = { hip: .42, leg: .185, knee: .20, waist: .46, shoulder: 1.02, wide: .375, elbow: .19, head: 1.10 }, p = [], add = q => (p.push(q), q), Y = dim.head;
  const rose = S.hex('#F8B3C1'), deep = S.hex('#EC8BA2'), blush = S.hex('#F47C95'), hoof = '#A9566C', ink = '#2A1C24';
  const body = S.join(.12, S.egg([-.01, .80, 0], [.470, .46, .445]), S.egg([.035, .60, 0], [.475, .335, .445]));
  add({ name: 'body', s: body, mat: 'skin', color: '#F8B3C1', h: .0200, err: .0016, hold: hang.torso });
  // head: cheeks, snout, ears that fold forward
  const bare = S.join(.14, S.egg([0, .335, 0], [.375, .335, .375]), S.egg([.045, .205, 0], [.350, .235, .372])), C = [0, .30, 0], dir = (yaw, q) => [cos(q * D) * cos(yaw * D), sin(q * D), -cos(q * D) * sin(yaw * D)];
  const on = (yaw, q, lift = 0) => { const v = dir(yaw, q), r = S.leave(bare, C, v, .7) + lift; return [C[0] + v[0] * r, C[1] + v[1] * r + Y, C[2] + v[2] * r]; };
  const snout = S.common(S.egg([.36, .225 + Y, 0], [.190, .118, .150]), S.where(x => x - .485), .045);
  const ear = e => { const a = S.sub(on(e * 54, 46, -.045), [0, Y, 0]), q = (x, y, z) => S.add(a, [x, y, -e * z]); return S.put(S.strand([[...q(-.005, 0, 0), .118, .044], [...q(0, .075, .028), .100, .036], [...q(.030, .135, .050), .062, .030], [...q(.075, .165, .062), .022, .020]], () => S.norm([1, -.15, -e * .35]), { n: 10 }), [0, Y, 0]); };
  add({ name: 'head', s: S.join(.035, S.put(bare, [0, Y, 0]), snout, ear(1), ear(-1)), mat: 'skin', h: .0165, err: .0011, hold: hang.look, under: ['body'], color: (x, y, z, n) => {
    const h = y - Y, yaw = abs(atan2(-z, x)) / D, cheek = S.smooth(.12, .04, Math.hypot((yaw - 50) * D * .37, h - .185)), nose = S.smooth(.335, .425, x) * S.smooth(.17, .12, Math.hypot(h - .225, z)), inner = h > .635 && n[0] > .45 ? .8 : 0;
    return S.mix(S.mix(rose, blush, cheek * .75), deep, max(nose * .85, inner)); } });
  add({ name: 'nostrils', s: S.join(0, ...S.pair(S.egg([.483, .235 + Y, .047], [.011, .031, .020]))), mat: 'plain', amount: .2, color: '#A84A66', h: .0080, open: .7, hold: hang.look });
  const eye = e => { const a = on(e * 27, 13, -.004), n = dir(e * 27, 13); return S.put(S.egg([0, 0, 0], [.020, .055, .041]), a, S.turn(0, e * 27, 0)); };
  add({ name: 'eyes', s: S.join(0, eye(1), eye(-1)), mat: 'plain', amount: .85, color: ink, h: .0095, open: .8, hold: hang.look });
  add({ name: 'sparks', s: S.join(0, ...[1, -1].flatMap(e => [S.ball(on(e * 27 - 3, 17, .013), .0135), S.ball(on(e * 27 + 3, 10, .014), .0075)])), mat: 'plain', amount: .3, color: '#FFFFFF', h: .0062, open: 1, hold: hang.look });
  add({ name: 'brows', mesh: together(...[1, -1].map(e => sweep([[...on(e * 39, 31, .004), .015, .011], [...on(e * 28, 28, .008), .018, .012], [...on(e * 15, 22, .006), .014, .011]], q => S.sub(q, [0, C[1] + Y, 0]), { n: 6, around: 6, tip: .008, end: .008 }))), mat: 'plain', amount: .2, color: ink, open: .7, hold: hang.look });
  add({ name: 'mouth', mesh: sweep([-24, -14, 0, 14, 24].map(a => [...on(a, -14 - 8 * cos(a * 3.2 * D), .001), .0085, .006]), q => S.sub(q, [0, C[1] + Y, 0]), { n: 10, around: 5, tip: .006, end: .006 }), mat: 'plain', amount: .2, color: '#A23C56', open: .8, hold: hang.look });
  // a twisted headband, white and red, with a knot on the side of the camera
  const twist = s => { const q = []; for (let i = 0; i < 72; i++) { const a = i / 72 * 360, w = a * D * 9 + s * PI, c = on(a, 40 - 5 * cos(a * D), .014 + .016 * sin(w)); q.push([c[0], c[1] + .019 * cos(w), c[2], .0245, .0245]); } return sweep(q, r => S.sub(r, [0, C[1] + Y, 0]), { n: 72, around: 6, closed: true, curve: false }); };
  add({ name: 'white', mesh: twist(0), mat: 'cloth', color: '#FFFDF8', open: .35, hold: hang.look }); add({ name: 'redone', mesh: twist(1), mat: 'cloth', color: '#D9303E', open: .35, hold: hang.look });
  const k = on(-34, 37, .045), end = (dx, dy, dz) => sweep([[...k, .016, .012], [...S.add(k, [dx * .5, dy * .55, dz * .5]), .034, .011], [...S.add(k, [dx, dy, dz]), .030, .009]], () => S.norm([.8, .1, .6]), { n: 5, around: 6, end: .006 });
  add({ name: 'ends', mesh: together(end(.02, .125, .055), end(.075, .095, -.035)), mat: 'cloth', color: '#FFFDF8', open: .4, hold: hang.look }); add({ name: 'knot', s: S.egg(k, [.036, .036, .036]), mat: 'cloth', color: '#D9303E', h: .012, open: .4, hold: hang.look });
  // red apron with white strings
  const wide = S.table([[.36, .235], [.46, .285], [.70, .285], [.90, .225], [1.04, .185]]), region = S.where((x, y, z) => S.smax(S.smax((abs(z) - wide(y)) * .95, max(y - 1.03, .385 - y), .05), -x, .01));
  add({ name: 'apron', s: S.wear(body, -.010, .030, region, .008), mat: 'cloth', color: (x, y, z) => S.mix(S.hex('#CF2436'), S.hex('#E2394A'), S.smooth(.4, 1, y)), h: .0170, err: .0012, open: .15, hold: hang.torso, under: ['body'], deep: .004 });
  const hem = []; for (const [y, z] of [[1.02, -.10], [1.00, -.178], [.90, -.222], [.70, -.282], [.50, -.284], [.42, -.245], [.395, -.15], [.390, 0]]) hem.push([y, z]);
  const lace = [...hem, ...hem.slice(0, -1).reverse().map(([y, z]) => [y, -z])].map(([y, z]) => { const c = [0, y, z]; return [S.leave(body, c, [1, 0, 0], .8) + .019, y, z, .0135, .009]; });
  add({ name: 'lace', mesh: sweep(lace, q => S.slope(body.f, q[0], q[1], q[2], .01), { n: 44, around: 5, tip: .008, end: .008 }), mat: 'cloth', color: '#FFF8EE', open: .35, hold: hang.torso });
  const cord = (y, from, to, n) => { const q = []; for (let i = 0; i <= n; i++) { const a = (from + (to - from) * i / n) * D; q.push([cos(a) * .3, y(i / n), sin(a) * .3]); } return sweep(onto(body, q, .020, .011, { lift: .003 }), c => S.slope(body.f, c[0], c[1], c[2], .01), { n, around: 5, curve: false }); };
  add({ name: 'strings', mesh: together(cord(() => .735, 36, 324, 30)), mat: 'cloth', color: '#FFF8EE', open: .35, hold: hang.torso });
  add({ name: 'neckloop', mesh: together(...[-1, 1].map(e => sweep(onto(body, [0, 1, 2, 3].map(i => [.24 - .10 * i, 1.015 + .045 * i, e * (.165 + .015 * i)]), .017, .010, { lift: .004 }), c => S.slope(body.f, c[0], c[1], c[2], .01), { n: 6, around: 5 }))), mat: 'cloth', color: '#FFF8EE', open: .35, hold: hang.torso });
  const bx = S.leave(body, [0, .735, 0], [-1, 0, 0], .8) + .018, wing = e => S.strand([[-bx, .735, e * .01, .016, .014], [-bx - .012, .748, e * .075, .042, .016], [-bx + .010, .742, e * .135, .036, .010]], [-1, 0, 0], { n: 7 });
  add({ name: 'bow', s: S.join(.006, wing(1), wing(-1), S.ball([-bx - .004, .735, 0], .026)), mat: 'cloth', color: '#FFF8EE', h: .0125, open: .3, hold: hang.torso });
  // arms with hooves, short legs
  for (const e of [-1, 1]) { const n = e < 0 ? 'L' : 'R', a = s => armPoint(dim, e, s, .11), tone = (x, y, z) => { const q = (y - dim.shoulder) * -cos(26 * D) + (z - e * dim.wide) * e * sin(26 * D); return q > .385 ? S.hex(hoof) : rose; };
    add({ name: 'arm' + n, s: S.join(.02, S.tube([[...a(-.05), .100], [...a(.12), .094], [...a(.34), .082]], 6), S.egg(a(.400), [.096, .074, .092])), mat: 'skin', color: tone, h: .0165, err: .0013, hold: hang.arm(dim, e), under: ['body'] });
    add({ name: 'leg' + n, s: S.join(.02, S.tube([[0, .42, e * .185, .150], [.005, .20, e * .190, .128], [.010, .09, e * .192, .122]], 6), S.common(S.egg([.018, .045, e * .192], [.150, .085, .132]), S.above(0), .012)), mat: 'skin', color: (x, y) => y < .085 ? S.hex(hoof) : rose, h: .0175, err: .0014, hold: hang.leg(dim), under: ['body'] }); }
  const curl = []; for (let i = 0; i <= 26; i++) { const t = i / 26, w = t * 2.6 * PI, r = .058 * (1 - .25 * t) * S.smooth(0, .16, t); curl.push([-.470 - .115 * t, .86 + r * sin(w), r * cos(w), .0215 - .009 * t, .0215 - .009 * t]); }
  add({ name: 'curl', mesh: sweep(curl, () => [-1, 0, 0], { n: 34, around: 6, end: .010 }), mat: 'skin', color: '#F2A0B2', open: .4, hold: hang.torso });
  return { sk: skeleton(B.bones(dim).filter(b => !/^skirt|tail/.test(b[0])).map(b => /^side/.test(b[0]) ? [b[0], b[1], [.11, b[2][1], b[2][2]]] : b)), bind: BIND, rest: REST, face: 0, tints: {}, pieces: p };
}
