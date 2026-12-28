// What the couple collects and what they had better avoid. Everything looks towards -z (the camera) and is as large as the first version of it.
import * as S from './sdf.mjs';
import { skeleton } from './rig.mjs';
import { sweep, together, mirrored, sheet, flipped, patch } from './sweep.mjs';
import { hoop, cordOf } from './parts.mjs';
const { sin, cos, sqrt, min, max, abs, PI, atan2, pow, floor, hypot, sign } = Math, D = PI / 180, TAU = 2 * PI;
export const prop = (pieces, tints = {}) => () => ({ sk: skeleton([['body', null, [0, 0, 0]]]), bind: {}, rest: {}, face: 0, tints, pieces: pieces().filter(Boolean).map(p => ({ ...p, hold: () => ['body'] })) });

// ------------------------------------------------------------------ tools
export const FACE = S.turn(-90, 0, 0);             // what was turned on the y axis looks at the camera: (x, y, z) -> (x, z, -y)
const hash = (i, j, k) => { let h = Math.imul(i, 374761393) + Math.imul(j, 668265263) + Math.imul(k, 1274126177) | 0; h = Math.imul(h ^ (h >>> 13), 1274126177); return ((h ^ (h >>> 16)) >>> 0) / 4294967296; };
/** soft noise, 0 … 1 */
export function noise(x, y, z) {
  const i = floor(x), j = floor(y), k = floor(z), s = t => t * t * (3 - 2 * t), a = s(x - i), b = s(y - j), c = s(z - k), L = S.lerp, h = (p, q, r) => hash(i + p, j + q, k + r);
  return L(L(L(h(0, 0, 0), h(1, 0, 0), a), L(h(0, 1, 0), h(1, 1, 0), a), b), L(L(h(0, 0, 1), h(1, 0, 1), a), L(h(0, 1, 1), h(1, 1, 1), a), b), c);
}
export const mixHex = (a, b, t) => S.mix(S.hex(a), S.hex(b), S.clamp(t));
/** makes the outside of a sheet look away from c */
export function aim(m, c = [0, 0, 0]) {
  let s = 0; const P = m.pos, T = m.tri, v = i => [P[i * 3], P[i * 3 + 1], P[i * 3 + 2]];
  for (let i = 0; i < T.length; i += 3) { const a = v(T[i]), b = v(T[i + 1]), d = v(T[i + 2]), g = S.cross(S.sub(b, a), S.sub(d, a)); s += S.dot(g, S.sub(S.mul(S.add(S.add(a, b), d), 1 / 3), c)); }
  if (s < 0) flipped(m); m.volume = 1; return m;
}
/** turned on the y axis: rows [radius, height]; a row written twice makes a sharp edge */
export function lathe(rows, K, { at = [0, 0, 0], fold = null, c = null, R = null } = {}) {
  const n = rows.length, m = sheet(n, K, (t, a) => { const i = Math.round(t * (n - 1)), w = a * TAU, r = rows[i][0] * (1 + (fold ? fold(w, rows[i][1]) : 0)); return [cos(w) * r, rows[i][1], -sin(w) * r]; }, true);
  aim(m, c ?? [0, (rows[0][1] + rows[n - 1][1]) / 2, 0]);
  return moved(m, at, R);
}
export function moved(m, at, R = null, k = 1) { for (let i = 0; i < m.pos.length; i += 3) { let p = [m.pos[i] * k, m.pos[i + 1] * k, m.pos[i + 2] * k]; if (R) p = S.apply(R, p); for (let j = 0; j < 3; j++) m.pos[i + j] = p[j] + at[j]; } return m; }
/** flat faces with sharp edges: polygons, seen from outside c; u tells them apart */
export function facets(polys, c = [0, 0, 0]) {
  const pos = [], tri = [], uv = [];
  polys.forEach((q, i) => {
    const g = S.cross(S.sub(q[1], q[0]), S.sub(q[2], q[0])), mid = S.mul(q.reduce((a, b) => S.add(a, b)), 1 / q.length), p = S.dot(g, S.sub(mid, c)) < 0 ? q.slice().reverse() : q, o = pos.length / 3;
    for (const v of p) { pos.push(...v); uv.push((i + .5) / polys.length, 0); } for (let j = 1; j + 1 < p.length; j++) tri.push(o, o + j, o + j + 1);
  });
  return { pos: Float64Array.from(pos), tri: Uint32Array.from(tri), uv, volume: 1 };
}
/** a brilliant: girdle radius r, looking along +y */
export function brilliant(r, { at = [0, 0, 0], n = 8, R = null } = {}) {
  const P = (q, a, y) => [cos(a) * q * r, y * r, sin(a) * q * r], s = TAU / n, list = [], ring = (q, y, o = 0) => Array.from({ length: n }, (_, i) => P(q, (i + o) * s, y)), T = ring(.56, .40), C = ring(.86, .20, .5), G = ring(1, .03), g = ring(1, -.03), V = ring(.52, -.46, .5), tip = [0, -.98 * r, 0];
  list.push(T);
  for (let i = 0; i < n; i++) { const k = (i + 1) % n, h = (i + n - 1) % n; list.push([T[i], T[k], C[i]], [T[i], C[i], G[i], C[h]], [C[i], G[i], G[k]], [G[i], G[k], g[k], g[i]], [g[i], g[k], V[i]], [g[i], V[i], tip, V[h]]); }
  return moved(facets(list), at, R);
}
const gem = (r, at, R) => { const n = 6, P = (q, i, y) => [cos(i * TAU / n) * q * r, y * r, sin(i * TAU / n) * q * r], T = Array.from({ length: n }, (_, i) => P(.6, i, .5)), G = Array.from({ length: n }, (_, i) => P(1, i, 0)); return moved(facets([T, ...T.map((_, i) => [T[i], T[(i + 1) % n], G[(i + 1) % n], G[i]])], [0, -r, 0]), at, R); };
export const sparkle = (x, y, z, n, u) => { const h = hash(Math.round(u * 997), 7, 3); return h > .8 ? [1, 1, 1] : S.mix(S.hex('#9BD6F2'), S.hex('#F4FCFF'), h * 1.2); };
/** an outline in x and y (clockwise or not), as deep as wanted: distance in the plane */
export function plan(points, n = 0) { const o = S.outline(points, n); return (x, y) => o.f(0, y, x); }
/** a plate with soft edges cut along an outline; dome = how far its front swells */
export function plate(d2, half, r, box, { dome = 0, over = .2, z = 0 } = {}) {
  return S.shape((x, y, q) => {
    const e = d2(x, y), up = dome ? dome * sqrt(max(0, 1 - pow(1 - S.clamp(-e / over), 2))) : 0, w = q - z, k = w < 0 ? (-w - half - up) * (dome ? .8 : 1) : w - half, a = e + r, b = k + r;
    return min(max(a, b), 0) + hypot(max(a, 0), max(b, 0)) - r;
  }, [box[0], box[1], z - half - dome - .01, box[2], box[3], z + half + .01]);
}
export const disc = (r, h, round = .012) => S.loft([[0, r, r, 0, 0], [h, r, r, 0, 0]], { round });
export const heartLine = (n, k = 1) => Array.from({ length: n }, (_, i) => { const t = i / n * TAU; return [16 * pow(sin(t), 3) / 16 * .54 * k, (13 * cos(t) - 5 * cos(2 * t) - 2 * cos(3 * t) - cos(4 * t) + 2.4) / 14.5 * .50 * k]; });
const GOLD = '#EFC15C', SUN = '#FFDF90', RED = '#D42A3E';
/**
 * The heart of the first version of the game, point for point: a slab with flat faces, straight sides and a pointed tip, as the game has always shown it.
 * k = size (.94 wide at 1), half = half its depth, r = how far its edges are rounded off
 */
export function heart(k = 1, half = .16, r = .022, at = [0, 0, 0]) {
  const n = 25, ring = [], m = 2, rows = [];
  // right half and left half on their own: they meet in two sharp corners, the cleft and the tip
  for (const e of [0, 1]) for (let i = 0; i <= n; i++) {
    const s = i / n * PI, a = e * PI + s + .18 * sin(2 * s), q = min(max(a, e * PI + 1e-3), (e + 1) * PI - 1e-3), dx = 48 * sin(q) ** 2 * cos(q), dy = -13 * sin(q) + 10 * sin(2 * q) + 6 * sin(3 * q) + 4 * sin(4 * q), l = hypot(dx, dy);
    const x = 16 * sin(a) ** 3 / 34 * k, y = (13 * cos(a) - 5 * cos(2 * a) - 2 * cos(3 * a) - cos(4 * a) + 2.5) / 34 * k, w = y < 0 ? min(r, abs(x) * .7) : r;
    ring.push([x, y, dy / l * w, -dx / l * w]);
  }
  for (let j = 0; j <= m; j++) rows.push([1 - sin(j / m * PI / 2), -half + r * (1 - cos(j / m * PI / 2))]);
  for (let j = m; j >= 0; j--) rows.push([rows[j][0], -rows[j][1]]);
  const side = sheet(rows.length, ring.length, (u, v) => { const [q, z] = rows[Math.round(u * (rows.length - 1))], [x, y, ix, iy] = ring[Math.round(v * (ring.length - 1))]; return [x + ix * q, y + iy * q, z]; }), last = ring.length - 1, T = [...side.tri];
  for (let i = 0; i + 1 < rows.length; i++) { const a = i * ring.length; T.push(a + last, a, a + ring.length, a + last, a + ring.length, a + ring.length + last); }          // closes the ring in the cleft
  side.tri = Uint32Array.from(T);
  const plane = z => { const p = [[0, -.02 * k, z], ...ring.map(([x, y, ix, iy]) => [x + ix, y + iy, z])], c = p.length - 1; return { pos: Float64Array.from(p.flat()), tri: Uint32Array.from(Array.from({ length: c }, (_, i) => [0, i + 1, (i + 1) % c + 1]).flat()), uv: new Array(p.length * 2).fill(0), volume: 1 }; };
  const all = [side, plane(-half), plane(half)].map(q => {
    // no faces without an area: they have no direction
    const P = q.pos, v = i => [P[i * 3], P[i * 3 + 1], P[i * 3 + 2]], keep = []; for (let i = 0; i < q.tri.length; i += 3) { const [a, b, c] = [v(q.tri[i]), v(q.tri[i + 1]), v(q.tri[i + 2])], g = S.cross(S.sub(b, a), S.sub(c, a)); if (hypot(...g) > 1e-9) keep.push(q.tri[i], q.tri[i + 1], q.tri[i + 2]); }
    q.tri = Uint32Array.from(keep); return aim(q);
  });
  return moved(together(...all), at);
}
export function starShape(R, r, half, n = 5) { const p = []; for (let i = 0; i < n * 2; i++) { const a = PI / 2 + i * PI / n, q = i % 2 ? r : R; p.push([cos(a) * q, sin(a) * q]); } return plate(plan(p), half, .016, [-R, -R, R, R], { dome: half * 1.2, over: r * .8 }); }

// ------------------------------------------------------------------ sweet and precious things
const loveHeart = () => [
  { name: 'heart', mesh: heart(1.15, .184, .026), mat: 'plain', amount: .55, color: '#FF4F7B', tint: 1, open: .6 },
  { name: 'light', s: S.put(S.egg([0, 0, 0], [.070, .050, .025]), [-.2, .16, -.17], S.turn(0, 0, 30)), mat: 'plain', amount: .3, color: '#FFC2D3', h: .0115, open: 1 },
  ];

const ring = () => {
  const c = [0, -.13, 0], band = S.shape((x, y, z) => { const a = atan2(y - c[1], x), w = .050 + .020 * S.smooth(.2, -1, sin(a)), q = hypot(x, y - c[1]) - .335; return hypot(q, z * .82) - w; }, [-.42, -.56, -.10, .42, .30, .10]);
  const arm = e => S.tube([[e * .235, .115, 0, .040], [e * .150, .195, 0, .034], [e * .085, .245, 0, .028]], 6), Y = .375, prong = a => S.tube([[cos(a) * .050, .225, sin(a) * .050, .020], [cos(a) * .150, .330, sin(a) * .150, .018], [cos(a) * .188, .405, sin(a) * .188, .020]], 6);
  const small = []; for (const e of [-1, 1]) for (let i = 0; i < 4; i++) { const a = (90 - e * (26 + i * 12.5)) * D; small.push(gem(.038 - i * .003, [cos(a) * .345, c[1] + sin(a) * .345, -.049], FACE)); }
  return [{ name: 'band', s: S.join(.03, band, ...[-1, 1].map(arm), S.egg([0, .225, 0], [.070, .034, .070])), mat: 'gold', color: '#F0BE56', h: .0145, err: .0009, open: .45 },
    { name: 'prongs', s: S.join(.004, ...[45, 135, 225, 315].map(a => prong(a * D)), S.ring([0, .300, 0], [0, 1, 0], .118, .012)), mat: 'gold', color: '#F7D488', h: .0125, open: .5 },
    { name: 'stone', mesh: brilliant(.205, { at: [0, Y, 0] }), mat: 'plain', amount: 1, color: sparkle, open: .9 }, { name: 'small', mesh: together(...small), mat: 'plain', amount: 1, color: sparkle, open: .9 }];
};

const packet = () => {
  const puff = (x, y) => .014 * max(0, 1 - pow(x / .31, 2)) * max(0, 1 - pow(y / .425, 2)), body = S.bump(S.brick([0, 0, 0], [.31, .425, .034], .020), puff, .02), edge = x => .128 + .150 * pow(abs(x) / .31, 1.7);
  const flap = S.common(S.bump(S.brick([0, .200, -.012], [.313, .228, .034], .018), puff, .02), S.where((x, y) => edge(x) - y), .008), line = []; for (let i = 0; i <= 18; i++) { const x = -.300 + .600 * i / 18; line.push([x, edge(x) + .004, -S.leave(flap, [x, edge(x) + .02, 0], [0, 0, -1], .3) - .001, .0095, .0075]); }
  const U = [[-.262, .150], [-.262, -.340], [-.225, -.377], [.225, -.377], [.262, -.340], [.262, .150]].map(([x, y]) => [x, y, -S.leave(body, [x, y, 0], [0, 0, -1], .3) - .001, .0058, .0045]);
  const bloom = (x, y, r) => S.join(.003, ...[0, 1, 2, 3, 4].map(i => S.egg([x + cos(i * 72 * D + .3) * r * .62, y + sin(i * 72 * D + .3) * r * .62, -.049], [r * .46, r * .46, .009])));
  return [{ name: 'paper', s: body, mat: 'silk', amount: .45, color: (x, y) => mixHex('#C31A32', '#DE3046', (y + .42) / .7), h: .019, err: .0011, open: .5 },
    { name: 'flap', s: flap, mat: 'silk', amount: .5, color: (x, y) => mixHex('#AE142B', '#C8213A', (y - .1) / .3), h: .018, err: .0010, open: .5 },
    { name: 'trim', mesh: sweep(line, () => [0, 0, -1], { n: 22, around: 5, tip: .005, end: .005 }), mat: 'gold', color: SUN, open: .7 }, { name: 'frame', mesh: sweep(U, () => [0, 0, -1], { n: 26, around: 5, tip: .004, end: .004 }), mat: 'gold', color: GOLD, open: .7 },
    { name: 'seal', s: S.put(disc(.150, .026, .010), [0, .105, -.052], FACE), mat: 'gold', color: '#F6D07C', h: .0145, open: .7 }, { name: 'bead', mesh: hoop([0, .105, -.079], [0, 0, 1], .131, .0062, 26, 5), mat: 'gold', color: '#FFEDB8', open: .8 },
    { name: 'flowers', s: S.join(0, bloom(-.190, -.300, .040), bloom(.190, -.300, .040)), mat: 'gold', color: GOLD, h: .0105, open: .7 }];
};

// Hong Kong's pineapple bun: a soft bun under a crackled golden crust, tilted to show it
const bun = () => {
  const rx = .465, ry = .275, dome = S.join(.05, S.common(S.egg([0, -.035, 0], [rx, ry, rx]), S.above(-.205), .07), S.egg([0, -.130, 0], [.430, .105, .430]));
  const cell = (x, z) => { const u = (x + z) * .7071 / .148, v = (x - z) * .7071 / .148, a = abs(u - floor(u) - .5), b = abs(v - floor(v) - .5), e = .5 - max(a, b); return S.smooth(.015, .15, e); }, top = (x, y, z) => S.smooth(-.075, -.015, y + .020 * sin(atan2(z, x) * 7));
  const id = (x, z) => hash(floor((x + z) * .7071 / .148), floor((x - z) * .7071 / .148), 5);
  const s = S.bump(dome, (x, y, z) => { const k = top(x, y, z); return k * (.010 + .024 * cell(x, z)); }, .04);
  return [{ name: 'bun', s, mat: 'plain', amount: (x, y) => .30 + .28 * S.smooth(-.06, .02, y), h: .0205, err: .0026, open: .4, color: (x, y, z) => { const k = top(x, y, z), c = cell(x, z), bread = mixHex('#C67C31', '#EBB568', (y + .2) / .17), crust = S.mix(S.hex('#B5661C'), S.mix(S.hex('#F2B238'), S.hex('#FFD767'), id(x, z)), S.smooth(.05, .75, c)); return S.mix(bread, crust, k); } }];
};

const candy = () => {
  const X = S.turn(0, 0, -90), roll = S.loft([[-.275, .100, .100, 0, 0], [-.225, .180, .180, 0, 0], [-.12, .210, .210, 0, 0], [0, .216, .216, 0, 0], [.12, .210, .210, 0, 0], [.225, .180, .180, 0, 0], [.275, .100, .100, 0, 0]], { round: .02, pad: .02, fold: (a, y) => .010 * cos(a * 12) * S.smooth(.13, .24, abs(y)) });
  const frill = e => S.put(S.loft([[.262, .062, .062, 0, 0], [.300, .064, .064, 0, 0], [.360, .112, .112, 0, 0], [.430, .172, .172, 0, 0], [.490, .205, .205, 0, 0]], { round: .008, pad: .05, fold: (a, y) => .038 * S.smooth(.28, .48, y) * cos(a * 9 + e) }), [0, 0, 0], S.turn(0, 0, -90 * e));
  const cup = e => S.put(S.egg([0, .545, 0], [.180, .120, .180]), [0, 0, 0], S.turn(0, 0, -90 * e));
  return [{ name: 'roll', s: S.put(roll, [0, 0, 0], X), mat: 'silk', amount: .75, color: (x, y) => mixHex('#C3152D', '#E5354A', (y + .2) / .36), h: .0175, err: .0011, open: .45 },
    { name: 'frills', s: S.join(0, ...[-1, 1].map(e => S.minus(frill(e), cup(e), .012))), mat: 'silk', amount: .7, color: (x, y, z, n) => n[0] * sign(x) > .35 && abs(x) > .40 ? S.hex('#F3C766') : mixHex('#C3152D', '#EA3C50', (y + .2) / .4), h: .0185, err: .0024, open: .4 },
    { name: 'ties', mesh: together(...[-1, 1].map(e => hoop([e * .292, 0, 0], [1, 0, 0], .070, .018, 12, 5))), mat: 'gold', color: SUN, open: .6 },
    { name: 'band', s: S.put(S.loft([[-.098, .2175, .2175, 0, 0], [0, .2235, .2235, 0, 0], [.098, .2175, .2175, 0, 0]], { round: .006 }), [0, 0, 0], X), mat: 'gold', color: '#F5CF78', h: .0165, open: .55 }, { name: 'lines', mesh: together(...[-1, 1].map(e => hoop([e * .098, 0, 0], [1, 0, 0], .2185, .0085, 22, 4))), mat: 'gold', color: '#FFEBB0', open: .6 }];
};

const bubble = () => {
  const y0 = -.45, wall = y => .240 + (y - y0) / .78 * .070, cone = (k, a, b, o = {}) => S.loft([[a, wall(a) * k, wall(a) * k, 0, 0], [b, wall(b) * k, wall(b) * k, 0, 0]], { round: .016, ...o }), cup = cone(1, y0, .330), pearls = [];
  for (let i = 0; i < 26; i++) { const row = i < 11 ? 0 : i < 21 ? 1 : 2, n = [11, 10, 5][row], a = (i - [0, 11, 21][row]) * TAU / n + row * .32 + (row > 1 ? 2.6 : 0), y = -.378 + row * .088 + .018 * sin(i * 2.3), r = wall(y) * .905 - .041; if (-sin(a) * r < .10) pearls.push(moved(lathe([[.056, -.012], [.048, .024], [.028, .047], [0, .055]], 10, { c: [0, -.1, 0] }), [cos(a) * r, y, -sin(a) * r], S.turn(-90, 90 - a / D, 0))); }
  const tag = (w, h, r, lift) => { const rows = []; for (const [dy, k] of [[-1, 1], [-.72, .30], [-.42, .04], [0, 0], [.42, .04], [.72, .30], [1, 1]]) rows.push([...Array(9)].map((_, j) => [(j / 4 - 1) * (w - r * k), -.045 + dy * h])); return patch(cup, rows, ([x, y]) => { const a = x / .27; return [[0, y, 0], [sin(a), 0, -cos(a)]]; }, { lift, fat: .010 }); };
  return [{ name: 'tea', s: cone(.905, y0 + .014, .285), mat: 'plain', amount: .8, h: .024, err: .0010, open: .55, color: (x, y, z) => { const a = atan2(-z, x), t = (y + .45) / .74, st = S.smooth(.50, .80, noise(a * 2.4 + 9, y * 2.2, 3)) * S.smooth(.95, .30, t); return S.mix(mixHex('#B97745', '#F1D9B8', S.smooth(.0, .95, t)), S.hex('#7A3E20'), st * .75); } },
    { name: 'pearls', mesh: together(...pearls), mat: 'plain', amount: .55, color: '#24110C', open: .8 },
    { name: 'glass', mesh: together(lathe([[wall(-.44) * .96, -.446], [wall(-.42), -.42], [wall(-.05), -.05], [wall(.33), .33]], 22)), sheer: true, mat: 'glass', color: [.95, .97, 1, .15] },
    { name: 'paper', mesh: tag(.196, .128, .052, .004), mat: 'plain', amount: .3, color: '#F28BA6', open: .85 }, { name: 'label', mesh: tag(.178, .110, .040, .008), mat: 'plain', amount: .3, color: '#FFFAF2', open: .95 },
    { name: 'lid', mesh: lathe([[.300, .306], [.325, .306], [.337, .318], [.339, .338], [.328, .352], [.300, .356], [.290, .362], [.284, .384], [.268, .396], [.120, .408], [0, .410]], 26, { c: [0, .1, 0] }), mat: 'plain', amount: .85, color: (x, y) => mixHex('#EFE3E6', '#FFFFFF', (y - .31) / .05), open: .7 },
    { name: 'straw', mesh: sweep([[.035, .30, 0, .047, .047], [.145, .800, 0, .047, .047]], () => [0, 0, -1], { n: 1, around: 12, curve: false, tip: 0, end: -.02 }), mat: 'plain', amount: .7, color: '#FF7FA8', open: .6 }, { name: 'rings', mesh: together(...[.24, .42, .60, .78, .95].map(t => sweep([-.024, .024].map(o => { const q = t + o; return [.035 + .110 * q, .30 + .5 * q, 0, .0485, .0485]; }), () => [0, 0, -1], { n: 1, around: 12, curve: false, tip: 0, end: t > .9 ? -.02 : 0 }))), mat: 'plain', amount: .7, color: '#FFF3F6', open: .7 }];
};
export const goods1 = { heart: prop(loveHeart), ring: prop(ring), packet: prop(packet), bun: prop(bun), candy: prop(candy), bubble: prop(bubble) };

// ------------------------------------------------------------------ things to eat, flowers
const shrimp = () => {
  const path = [[-.415, .175, 0, .118], [-.31, .165, 0, .158], [-.12, .110, 0, .172], [.08, .030, 0, .150], [.22, -.040, 0, .112], [.315, -.090, 0, .070]], core = S.tube(path, 26), rough = (x, y, z) => .75 * noise(x * 21 + 9, y * 21, z * 21 + 4) + .45 * noise(x * 43, y * 43 + 7, z * 43);
  const crust = S.bump(core, (x, y, z) => .042 * (rough(x, y, z) - .55) * S.smooth(.34, .24, x), .02);
  const fin = (a, l, w) => sweep([[.300, -.080, 0, .034, .024], [.300 + cos(a) * l * .45, -.080 + sin(a) * l * .45, 0, w * .85, .020], [.300 + cos(a) * l * .82, -.080 + sin(a) * l * .82, 0, w, .013], [.300 + cos(a) * l, -.080 + sin(a) * l, 0, w * .45, .006]], () => [0, 0, -1], { n: 7, around: 8, tip: 0, end: .012 });
  const at = [-.250, -.265, -.150], tilt = S.mul([.12, .28, -1], 1), n = S.norm(tilt), u = S.norm(S.cross(n, [0, 1, 0])), v = S.cross(u, n), P = (a, r, o) => S.add(at, S.add(S.mul(n, o), S.add(S.mul(u, cos(a) * r), S.mul(v, sin(a) * r)))), seg = [];
  for (let i = 0; i < 9; i++) { const m = (i + .5) * TAU / 9, h = TAU / 18 - .055, q = [P(m, .026, .034)]; for (let j = 0; j <= 4; j++) { const a = m - h + 2 * h * j / 4; q.push(P(a, j === 0 || j === 4 ? .128 : .136, .031)); } seg.push(q); }
  const R = (() => { const y = n, x = u, z = S.cross(x, y); return [x[0], y[0], z[0], x[1], y[1], z[1], x[2], y[2], z[2]]; })();
  return [{ name: 'crust', s: crust, mat: 'plain', amount: .34, h: .0165, err: .0022, open: .35, color: (x, y, z) => { const r = rough(x, y, z); return S.mix(S.hex('#B9651A'), S.mix(S.hex('#EBA23C'), S.hex('#FFD078'), S.smooth(-.12, .16, y - (.03 - x * .3))), S.smooth(.30, .72, r)); } },
    { name: 'tail', mesh: together(fin(34 * D, .230, .050), fin(-14 * D, .255, .054), fin(-62 * D, .215, .050)), mat: 'plain', amount: .75, color: (x, y) => mixHex('#FF8A5C', '#D83A28', (hypot(x - .30, y + .08) - .04) / .17), open: .55 },
    { name: 'rind', mesh: lathe([[0, -.030], [.150, -.030], [.168, -.018], [.170, .014], [.158, .027], [.150, .0275], [.150, .0275], [0, .0275]], 26, { at, R }), mat: 'plain', amount: .5, color: (x, y, z) => { const q = S.sub([x, y, z], at), o = S.dot(q, n), r = sqrt(max(0, S.dot(q, q) - o * o)); return r < .1505 && o > .02 ? S.hex('#FFF7D6') : S.hex('#FFD02E'); }, open: .6 },
    { name: 'flesh', mesh: facets(seg, S.sub(at, n)), mat: 'plain', amount: .85, color: '#FFE25A', open: .8 }];
};

const SLICE = [0, 1, 2, 3].map(i => [-.205 + i * .152, .012, -.030]);
const katsu = () => {
  const one = ([x, y, z], g = 0) => S.put(S.brick([0, 0, 0], [.064 + g, .088 + g, .222 + g], .034), [x, y, z], S.turn(0, 0, -7)), rough = (x, y, z) => .7 * noise(x * 24, y * 24 + 5, z * 24) + .4 * noise(x * 50 + 3, y * 50, z * 50), all = S.join(.004, ...SLICE.map(q => one(q))), meat = S.bump(all, (x, y, z) => .030 * (rough(x, y, z) - .55), .02);
  const run = (x, z) => .036 - .058 * S.smooth(.45, .85, noise(x * 9 + 20, 3, z * 9)) - .020 * S.smooth(-.12, -.24, z), sauce = S.join(.030, ...SLICE.map(q => S.common(one(q, .015), S.where((x, y, z) => run(x, z) - y), .018)));
  const shreds = [], rnd = i => hash(i, 11, 5); for (let i = 0; i < 26; i++) { const a = rnd(i) * TAU, r = .15 * sqrt(rnd(i + 50)), x = -.300 + cos(a) * r * .85, z = .165 + sin(a) * r * .75, y = -.055 + .115 * (1 - r / .16) * rnd(i + 99), w = rnd(i + 7) * TAU, l = .055 + .05 * rnd(i + 23), up = .03 + .04 * rnd(i + 31); shreds.push(sweep([[x - cos(w) * l, y - .02, z - sin(w) * l, .0085, .0055], [x, y + up, z, .0095, .0055], [x + cos(w) * l, y - .01, z + sin(w) * l, .0075, .005]], () => [0, 1, .2], { n: 3, around: 4, tip: .004, end: .004 })); }
  const seeds = []; for (let i = 0; i < 18; i++) { const q = SLICE[i % 4], x = q[0] + (rnd(i + 3) - .5) * .085, z = q[2] + (rnd(i + 71) - .5) * .34, y = S.leave(sauce, [x, 0, z], [0, 1, 0], .3), w = rnd(i + 13) * 180; seeds.push(S.put(S.egg([0, 0, 0], [.0165, .0065, .0095]), [x, y + .001, z], S.turn(0, w, 0))); }
  return [{ name: 'plate', mesh: lathe([[0, -.168], [.300, -.168], [.312, -.156], [.420, -.128], [.466, -.109], [.466, -.109], [.480, -.102], [.485, -.095], [.478, -.089], [.464, -.0925], [.464, -.0925], [.415, -.106], [.330, -.120], [0, -.124]], 34), mat: 'plain', amount: .92, color: (x, y, z) => { const r = hypot(x, z); return S.hex(r > .4655 || (r > .4635 && y > -.0930 && y < -.0920) ? '#D9A94E' : '#FFFFFF'); }, open: .5 },
    { name: 'line', mesh: hoop([0, -.1055, 0], [0, 1, 0], .432, .006, 34, 4), mat: 'plain', amount: .7, color: '#3E5C97', open: .6 },
    { name: 'mound', s: S.egg([-.300, -.085, .165], [.150, .075, .125]), mat: 'plain', amount: .2, color: '#86B95C', h: .024, err: .003, open: .5 }, { name: 'cabbage', mesh: together(...shreds), mat: 'plain', amount: .3, color: (x, y, z, n, u, v) => mixHex('#A9D77F', '#F1F8D8', noise(x * 30, y * 9, z * 30) * 1.3 - .1), open: .55 },
    { name: 'katsu', s: meat, mat: 'plain', amount: .22, h: .0205, err: .0036, open: .35, color: (x, y, z, n) => { const r = rough(x, y, z), crumb = S.mix(S.hex('#B8691F'), S.hex('#F0B04C'), S.smooth(.30, .75, r)); let k = 1; for (const q of SLICE) k = min(k, hypot(max(0, abs(x - q[0]) - .045), 0) * 40 + (abs(n[0]) > .8 ? 0 : 1)); return abs(n[0]) > .8 && abs(z + .03) < .185 && y < .07 && y > -.045 ? S.hex('#F6DCC0') : crumb; } },
    { name: 'sauce', s: sauce, mat: 'plain', amount: .97, color: (x, y) => mixHex('#34150A', '#64301A', (y - .02) / .1), h: .0165, err: .0013, open: .6 }, { name: 'sesame', s: S.join(0, ...seeds), mat: 'plain', amount: .4, color: '#FFF0CC', h: .0085, err: .002, open: .9 }];
};

const cookie = () => {
  const wave = (a, y) => .020 * cos(a * 20), s = S.loft([[-.105, .375, .375, 0, 0], [-.085, .398, .398, 0, 0], [0, .410, .410, 0, 0], [.075, .404, .404, 0, 0], [.105, .380, .380, 0, 0]], { round: .028, fold: (a, y) => .013 * cos(a * 20), pad: .02 });
  const beads = []; for (let i = 0; i < 20; i++) { const a = (i + .5) * TAU / 20; beads.push(moved(lathe([[.0195, -.004], [.016, .010], [0, .017]], 7, { c: [0, -.1, 0] }), [cos(a) * .336, sin(a) * .336, -.106], FACE)); }
  return [{ name: 'cake', s: S.put(s, [0, 0, 0], FACE), mat: 'silk', amount: .62, color: (x, y, z) => mixHex('#B81329', '#E23A4C', (y + .4) / .8), h: .0205, err: .0013, open: .5 },
    { name: 'plate', mesh: lathe([[.292, .100], [.290, .118], [.280, .123], [.272, .117], [.272, .117], [0, .117]], 40, { R: FACE, c: [0, -.1, 0] }), mat: 'silk', amount: .5, color: (x, y) => mixHex('#C41C33', '#DC3249', (y + .3) / .6), open: .75 },
    { name: 'ring', mesh: hoop([0, 0, -.120], [0, 0, 1], .283, .0125, 40, 6), mat: 'gold', color: SUN, open: .7 }, { name: 'rim', mesh: hoop([0, 0, -.098], [0, 0, 1], .378, .0095, 40, 5), mat: 'gold', color: GOLD, open: .6 }, { name: 'beads', mesh: together(...beads), mat: 'gold', color: '#FFE9A8', open: .7 }];
};

/** a petal: broad and round at the top, with two sides; a = where it stands, r0 = distance from the axis, lean = how far it opens, h = length, w = half width */
function petal(a, { r0, lean, h, w, curl = .3, y = 0, cup = .5, fat = .009, cols = 7, rows = 7 }) {
  const f = off => (u, s) => {
    const t = 1 - pow(1 - u, 1.3), q = 2 * s - 1, d = q * w * (.36 + .64 * S.smooth(0, .60, t)) * (1 - .16 * S.smooth(.70, 1, t)), up = h * t * (1 - (.30 * pow(abs(q), 2.6) - .05 * (1 - abs(q))) * S.smooth(.25, 1, t));
    const roll = pow(max(0, t - .45) / .55, 2.2) * curl * h, x = r0 + lean * up + roll * .62 - cup * d * d / w + off + .012 * sin(q * 7 + a * 5) * t; return [cos(a) * x - sin(a) * d, y + up - roll * .34, sin(a) * x + cos(a) * d]; };
  return together(aim(sheet(rows, cols, f(0)), [-cos(a) * 3, h * .5, -sin(a) * 3]), aim(sheet(rows, cols, f(-fat)), [cos(a) * 3, h * .5, sin(a) * 3]));
}
export function roseHead(at, n, k, tones) {
  // rotation that takes +y to n
  n = S.norm(n); const x = S.norm(S.cross(n, [0, 0, 1])), z = S.cross(x, n), R = [x[0], n[0], z[0], x[1], n[1], z[1], x[2], n[2], z[2]], list = [];
  const rings = [[3, { r0: .034, lean: .06, h: .300, w: .100, curl: .06, cup: 1.5, y: .020, rows: 5 }], [3, { r0: .070, lean: .14, h: .300, w: .150, curl: .16, cup: .95, y: 0, rows: 5 }], [4, { r0: .100, lean: .30, h: .295, w: .165, curl: .30, cup: .62, y: -.02 }], [5, { r0: .115, lean: .58, h: .275, w: .172, curl: .48, cup: .42, y: -.040 }], [7, { r0: .108, lean: 1.0, h: .235, w: .162, curl: .50, cup: .30, y: -.062 }]];
  rings.forEach(([m, o], i) => { list[i] = []; for (let j = 0; j < m; j++) list[i].push(petal((j + i * .37) * TAU / m + i * .5, o)); });
  const local = p => S.unapply(R, S.sub(p, at)), bud = S.loft([[0, .055, .055, 0, 0], [.14, .072, .072, 0, 0], [.27, .040, .040, 0, 0], [.305, .018, .018, 0, 0]], { round: .012, fold: (a, y) => .010 * sin(a * 2 + y * 26) });
  return [...list.map((q, i) => ({ name: 'petals' + i, mesh: moved(together(...q), at, R, k), mat: 'petal', color: (X, Y, Z) => { const p = local([X, Y, Z]), r = hypot(p[0], p[2]) / k, h = p[1] / k, t = i / 4; return S.mix(mixHex(tones[0], tones[1], t * .55), mixHex(tones[1], tones[2], t * .9), S.smooth(.05 + t * .10, .26 + t * .14, h * .55 + r * .75)); }, open: .30 })),
    { name: 'bud', s: S.put(S.join(.02, bud, S.egg([0, .015, 0], [.150, .085, .150])), at, R, k), mat: 'petal', color: tones[0], h: .0175, err: .0015, open: .3 }];
}
const rose = () => {
  const leaf = (p, q, w, up) => { const d = S.sub(q, p), m = S.add(p, S.mul(d, .5)); return sweep([[...p, .010, .006], [...S.add(p, S.mul(d, .30)), w * .86, .010], [...S.add(m, [0, .012, -.012]), w, .010], [...S.add(p, S.mul(d, .80)), w * .55, .008], [...q, .004, .004]], () => up, { n: 9, around: 6, end: .010 }); }, n = [-.10, .60, -.80], at = [0, .165, -.005];
  return [...roseHead(at, n, .92, ['#7E0A22', '#DB1E43', '#F4506F']),
    { name: 'stem', mesh: sweep([[.012, .20, .02, .022, .022], [.012, .04, .035, .021, .021], [-.012, -.25, .012, .021, .021], [.006, -.50, 0, .020, .020], [.010, -.65, 0, .021, .021]], () => [0, 0, -1], { n: 12, around: 7, end: .012 }), mat: 'plain', amount: .35, color: (x, y) => mixHex('#3E7E46', '#5DA55A', (y + .6) / .8), open: .45 },
    { name: 'leaves', mesh: together(leaf([-.004, -.30, 0], [.275, -.175, -.045], .068, [.25, .55, -.8]), leaf([.002, -.43, 0], [-.285, -.325, -.040], .070, [-.25, .55, -.8]), leaf([.0, -.17, 0], [-.155, -.075, -.03], .038, [-.25, .55, -.8])), mat: 'petal', color: (x, y) => mixHex('#3B8A4E', '#79C273', abs(x) / .27), open: .5 },
    { name: 'sepals', mesh: together(...[0, 1, 2, 3, 4].map(i => { const a = i * TAU / 5, b = S.norm(n), u = S.norm(S.cross(b, [0, 0, 1])), v = S.cross(u, b), d = S.add(S.mul(u, cos(a)), S.mul(v, sin(a))), P = (r, h) => S.add(at, S.add(S.mul(d, r), S.mul(b, h))); return sweep([[...P(.02, -.085), .020, .008], [...P(.10, -.070), .030, .007], [...P(.185, -.085), .004, .004]], () => b, { n: 5, around: 5 }); })), mat: 'petal', color: '#5AA35C', open: .4 }];
};

/** a little cup for tea: foot on the origin, as wide as 2 r at the brim */
export function teacup(at = [0, 0, 0], k = 1) {
  const m = rows => lathe(rows.map(([r, y]) => [r * k, y * k]), 20, { at, c: [0, .03 * k, 0] });
  return [{ name: 'china' + at[0], mesh: m([[0, 0], [.026, 0], [.027, .006], [.030, .009], [.044, .024], [.053, .046], [.0575, .066], [.056, .068], [.0535, .066], [.049, .050]]), mat: 'plain', amount: .92, color: (x, y) => S.hex((y - at[1]) / k > .0655 ? '#E9C063' : '#FFFFFF'), open: .5 },
    { name: 'band' + at[0], mesh: m([[.0445, .024], [.0455, .0245], [.0525, .0395], [.0520, .0405]]), mat: 'plain', amount: .8, color: '#D32B3E', open: .7 },
    { name: 'tea' + at[0], mesh: lathe([[.0515 * k, .058 * k], [.030 * k, .0585 * k], [0, .0585 * k]], 18, { at, c: [0, -1, 0] }), mat: 'plain', amount: .95, color: (x, y, z) => mixHex('#D99A44', '#A8641F', hypot(x - at[0], z - at[2]) / (.052 * k)), open: .8 }];
}
export function lacquer(r, k = 1) {
  return [{ name: 'tray', mesh: lathe([[0, -.030], [.80, -.030], [.84, -.010], [.97, .020], [1.0, .055], [.985, .062], [.955, .052], [.90, .022], [.88, .018], [0, .018]].map(([a, b]) => [a * r, b * k]), 34), mat: 'plain', amount: .88, color: (x, y, z) => mixHex('#D62A3B', '#A80F22', hypot(x, z) / r - .15), open: .5 },
    { name: 'rim', mesh: hoop([0, .058 * k, 0], [0, 1, 0], r * .992, .020 * k, 34, 6), mat: 'gold', color: GOLD, open: .6 }, { name: 'inlay', mesh: hoop([0, .0185 * k, 0], [0, 1, 0], r * .80, .0065 * k, 34, 4), mat: 'gold', color: SUN, open: .7 }];
}
const sweet = () => {
  const date = (x, z, a) => S.bump(S.put(S.egg([0, 0, 0], [.058, .036, .038]), [x, .052, z], S.turn(0, a, 0)), (X, Y, Z) => .006 * sin(X * 150 + 40 * noise(X * 20, Y * 20, Z * 20)), .01), wisp = (x, z, s) => { const p = []; for (let i = 0; i <= 8; i++) { const t = i / 8, h = .20 + .30 * t; p.push([x + s * .030 * sin(t * 6), h * .866, z + h * .5, .016 * sin(PI * min(1, .12 + t)) + .003, .010]); } return sweep(p, () => [0, .5, -.866], { n: 12, around: 5 }); };
  return [...lacquer(.42, 1), ...teacup([-.175, .018, .030], 2.45), ...teacup([.175, .018, .030], 2.45), { name: 'dates', s: S.join(0, date(-.078, -.235, 24), date(.052, -.255, -18), date(-.010, -.175, 70)), mat: 'plain', amount: .6, color: (x, y) => mixHex('#6E1216', '#A8262A', (y - .02) / .06), h: .0135, err: .0014, open: .5 },
    { name: 'steam', mesh: together(wisp(-.175, .03, 1), wisp(.175, .03, -1)), sheer: true, mat: 'tulle', color: [1, 1, 1, .34] }];
};
export const goods2 = { shrimp: prop(shrimp), katsu: prop(katsu), cookie: prop(cookie), rose: prop(rose), sweet: prop(sweet) };

// ------------------------------------------------------------------ a shield for luck, and three things nobody wants to meet
const shieldLine = (k = 1, x0 = 0) => {
  const p = [], side = e => Array.from({ length: 11 }, (_, i) => { const t = i / 10, q = 1 - t; return [e * (q * q * .5 + 2 * q * t * .48), q * q * .1 + 2 * q * t * -.4 + t * t * -.68]; });
  for (let i = 0; i <= 8; i++) { const x = -.5 + i / 8; p.push([x, .5 + .05 * (1 - 4 * x * x)]); } p.push(...side(1), ...side(-1).reverse().slice(1)); return p.map(([x, y]) => [x * k + x0, (y + .06) * k - .06]);
};
/** a cord along an outline in the plane of the picture, corners kept */
export const cordRound = (line, z, r, flat = 1, n = 64) => { const L = [0]; line.forEach((p, i) => { const q = line[(i + 1) % line.length]; L.push(L[i] + hypot(q[0] - p[0], q[1] - p[1])); }); const all = L[line.length], out = []; for (let i = 0, k = 0; i < n; i++) { const s = i / n * all; while (L[k + 1] < s) k++; const f = (s - L[k]) / (L[k + 1] - L[k]), a = line[k], b = line[(k + 1) % line.length]; out.push([a[0] + (b[0] - a[0]) * f, a[1] + (b[1] - a[1]) * f, typeof z === 'function' ? z(a[0] + (b[0] - a[0]) * f, a[1] + (b[1] - a[1]) * f) : z, r, r * flat]); } return sweep(out, () => [0, 0, -1], { n, around: 6, closed: true, curve: false }); };
export function shieldPieces(k = .95, y0 = .03, fine = 1) {
  const line = shieldLine(k), face = shieldLine(k * .86), box = [-.5 * k, -.72 * k, .5 * k, .56 * k], up = p => p.map(([x, y]) => [x, y + y0]), d = plan(up(line)), e = plan(up(face)), at = [box[0] - .02, box[1] - .02 + y0, box[2] + .02, box[3] + .02 + y0];
  const dome = plate(e, .02, .015, at, { dome: .060, over: .30, z: -.045 }), front = (x, y) => -S.leave(dome, [x, y, 0], [0, 0, -1], .4), studs = [[-.425, .425], [.425, .425], [-.445, .02], [.445, .02], [-.27, -.44], [.27, -.44], [0, -.655]];
  return [{ name: 'back', s: plate(d, .045, .022, at), mat: 'gold', color: '#D9A744', h: .021 / fine, open: .5 },
    { name: 'rim', mesh: cordRound(up(shieldLine(k * .945)), -.050, .040, .9, fine < 1 ? 40 : 66), mat: 'gold', color: '#F2C765', open: .6 },
    { name: 'face', s: dome, mat: 'silk', amount: .72, color: (x, y) => mixHex('#B3122B', '#EE3E50', (y - y0 + .55) / 1.0 - x * .25), h: .0215 / fine, err: .0012, open: .65 },
    fine < 1 ? null : { name: 'inner', mesh: cordRound(up(shieldLine(k * .745)), (x, y) => front(x, y) - .002, .0085, .7, 60), mat: 'gold', color: SUN, open: .8 },
    fine < 1 ? null : { name: 'studs', mesh: together(...studs.map(([x, y]) => moved(lathe([[.026, -.004], [.022, .012], [.012, .022], [0, .025]], 8, { c: [0, -.1, 0] }), [x * k, y * k + y0, -.083], FACE))), mat: 'gold', color: '#FFF0BE', open: .7 },
    { name: 'crest', mesh: heart(.285, .046, .010, [0, .50 * k + y0, -.085]), mat: 'plain', amount: .6, color: '#FF5C86', open: .8 }].filter(Boolean);
}
const shield = () => shieldPieces();

const clock = () => {
  const tick = (a, r0, r1, w, z) => { const c = cos(a), s = sin(a), P = (r, q) => [c * r - s * q, s * r + c * q, z]; return [P(r0, -w), P(r1, -w), P(r1, w), P(r0, w)]; }, hand = (a, back, l, w, z) => sweep([[-cos(a) * back, -sin(a) * back, z, w * .8, .007], [cos(a) * l * .62, sin(a) * l * .62, z, w, .007], [cos(a) * l, sin(a) * l, z, w * .35, .006]], () => [0, 0, -1], { n: 5, around: 6, box: .6, tip: .006, end: .008, curve: false });
  const bell = e => { const R = S.turn(0, 0, -e * 33), at = [e * .205, .315, 0]; return { dome: lathe([[.030, .010], [.110, .012], [.122, .018], [.122, .030], [.112, .066], [.082, .100], [.040, .118], [0, .122]], 20, { at, R, c: [0, .03, 0] }), knob: S.put(S.join(.006, S.tube([[0, -.03, 0, .022], [0, .03, 0, .018]]), S.ball([0, .132, 0], .021)), at, R) }; }, B = [-1, 1].map(bell);
  const foot = e => S.join(.012, S.tube([[e * .175, -.28, .02, .038], [e * .245, -.415, .02, .028]]), S.ball([e * .25, -.425, .02], .043));
  return [{ name: 'body', mesh: lathe([[0, -.130], [.270, -.130], [.330, -.108], [.362, -.060], [.370, 0], [.366, .055], [.350, .098], [.338, .110]], 36, { R: FACE, c: [0, 0, 0] }), mat: 'plain', amount: .92, color: (x, y) => mixHex('#C92B34', '#F25A5C', (y + .35) / .7), open: .5 },
    { name: 'rim', mesh: hoop([0, 0, -.108], [0, 0, 1], .322, .026, 40, 7), mat: 'gold', color: '#F4CE74', open: .6 },
    { name: 'dial', mesh: lathe([[.312, .104], [0, .104]], 36, { R: FACE, c: [0, -1, 0] }), mat: 'plain', amount: .5, color: '#FFFBF0', open: .9 },
    { name: 'ticks', mesh: facets(Array.from({ length: 12 }, (_, i) => tick(i * 30 * D, i % 3 ? .250 : .225, .280, i % 3 ? .007 : .012, -.107)), [0, 0, 1]), mat: 'plain', amount: .2, color: (x, y, z, n, u) => S.hex(floor(u * 12) % 3 ? '#8E8494' : '#E5484D'), open: 1 },
    { name: 'hands', mesh: together(hand(90 * D, .035, .205, .019, -.120), hand(-20 * D, .035, .150, .023, -.114)), mat: 'plain', amount: .5, color: '#2F2636', open: .9 }, { name: 'pin', mesh: moved(lathe([[.026, -.01], [.026, .012], [.016, .022], [0, .024]], 12, { c: [0, -.1, 0] }), [0, 0, -.115], FACE), mat: 'gold', color: '#F4CE74', open: .9 },
    { name: 'bells', mesh: together(...B.map(b => b.dome)), mat: 'gold', color: '#F4C95C', open: .6 }, { name: 'knobs', s: S.join(0, ...B.map(b => b.knob)), mat: 'gold', color: '#D9A744', h: .0125, open: .6 },
    { name: 'hammer', s: S.join(.008, S.tube([[0, .33, 0, .014], [0, .43, 0, .013]]), S.put(S.loft([[-.042, .026, .026, 0, 0], [.042, .026, .026, 0, 0]], { round: .012 }), [0, .435, 0], S.turn(0, 0, 90))), mat: 'plain', amount: .8, color: '#6A6072', h: .0125, open: .6 },
    { name: 'feet', s: S.join(0, foot(-1), foot(1)), mat: 'gold', color: '#D9A744', h: .0145, open: .5 }];
};

const briefcase = () => {
  const box = S.brick([0, 0, 0], [.425, .290, .130], .050), front = z => -.1305 - z, seam = [[-.375, -.240], [-.375, .130], [.375, .130], [.375, -.240]], dash = [];
  const go = (a, b) => { const l = hypot(b[0] - a[0], b[1] - a[1]), n = Math.round(l / .040), u = [(b[0] - a[0]) / l, (b[1] - a[1]) / l]; for (let i = 0; i < n; i++) { const m = (i + .5) * l / n, P = (s, q) => [a[0] + u[0] * (m + s) - u[1] * q, a[1] + u[1] * (m + s) + u[0] * q, front(.0012)]; dash.push([P(-.013, -.0035), P(.013, -.0035), P(.013, .0035), P(-.013, .0035)]); } }; for (let i = 0; i < 4; i++) go(seam[i], seam[(i + 1) % 4]);
  const cap = [-1, 1].flatMap(a => [-1, 1].map(b => S.ball([a * .425, b * .290, -.10], .125))), clasp = x => [S.brick([x, .165, -.138], [.042, .052, .014], .010), S.brick([x, .132, -.152], [.024, .022, .008], .006)];
  const sheet1 = (x, y, a, w, h, z) => { const c = cos(a * D), s = sin(a * D), P = (u, v, q = 0) => [x + c * u - s * v, y + s * u + c * v, z + q]; return { page: facets([[P(-w, -h), P(w, -h), P(w, h), P(-w, h)], [P(-w, -h, .008), P(-w, h, .008), P(w, h, .008), P(w, -h, .008)]], [x, y, z + .004]), lines: [0, 1, 2].map(i => [P(-w * .7, h * (.72 - i * .22), -.0015), P(w * (i === 2 ? .1 : .7), h * (.72 - i * .22), -.0015), P(w * (i === 2 ? .1 : .7), h * (.66 - i * .22), -.0015), P(-w * .7, h * (.66 - i * .22), -.0015)]) }; }, pages = [sheet1(-.235, .255, 9, .105, .150, .02), sheet1(.255, .240, -13, .100, .150, .03)];
  return [{ name: 'leather', s: box, mat: 'leather', amount: .5, color: (x, y) => mixHex('#4A2C21', '#7A4F3C', (y + .3) / .62), h: .0215, err: .0010, open: .45 },
    { name: 'lid', s: S.common(S.swell(box, .008), S.where((x, y) => .176 - y), .006), mat: 'leather', amount: .55, color: (x, y) => mixHex('#5A3727', '#82543F', (y - .16) / .14), h: .0215, err: .0010, open: .5 }, { name: 'corners', s: S.common(S.swell(box, .011), S.join(0, ...cap), .006), mat: 'gold', color: GOLD, h: .0165, open: .6 },
    { name: 'stitches', mesh: facets(dash, [0, 0, 1]), mat: 'cloth', amount: 0, color: '#C99B76', open: .9 }, { name: 'clasps', s: S.join(.003, ...clasp(-.22), ...clasp(.22)), mat: 'gold', color: '#F2CC74', h: .0125, open: .8 },
    { name: 'handle', mesh: sweep([[-.130, .285, 0, .022, .022], [-.128, .355, 0, .024, .024], [-.085, .410, 0, .031, .028], [0, .425, 0, .034, .030], [.085, .410, 0, .031, .028], [.128, .355, 0, .024, .024], [.130, .285, 0, .022, .022]], () => [0, 0, -1], { n: 18, around: 8 }), mat: 'leather', amount: .6, color: '#3A2620', open: .6 }, { name: 'mounts', mesh: together(...[-1, 1].map(e => hoop([e * .130, .305, 0], [0, 1, 0], .026, .010, 12, 5))), mat: 'gold', color: '#F2CC74', open: .6 },
    { name: 'pages', mesh: together(...pages.map(p => p.page)), mat: 'cloth', amount: 0, color: '#FFFDF6', open: .8 }, { name: 'lines', mesh: facets(pages.flatMap(p => p.lines), [0, 0, 1]), mat: 'cloth', amount: 0, color: '#A9B2C8', open: .8 }];
};

const cloud = () => {
  const puff = S.join(.055, S.egg([0, .09, 0], [.330, .270, .270]), S.egg([-.375, -.015, 0], [.255, .200, .225]), S.egg([.395, -.010, 0], [.280, .220, .235]), S.egg([.165, .270, .010], [.230, .195, .205]), S.egg([-.175, .235, .015], [.195, .165, .180])), s = S.common(puff, S.above(-.195), .09);
  const on = (x, y, o = 0) => [x, y, -S.leave(s, [x, y, 0], [0, 0, -1], .6) - o], stroke = (pts, w, o = .004) => sweep(pts.map(([x, y, k = 1]) => [...on(x, y, o), w * k, .010]), () => [0, 0, -1], { n: 9, around: 6, tip: .006, end: .006 });
  const drop = (x, y, k) => lathe([[0, -.062], [.020, -.058], [.036, -.042], [.042, -.020], [.036, .006], [.020, .038], [.007, .066], [0, .076]].map(([a, b]) => [a * k, b * k]), 10, { at: [x, y, 0] }), B = [[.050, .185], [-.095, -.030], [-.012, -.026], [-.060, -.205], [.105, .040], [.020, .040], [.070, .185]].map(([x, y]) => [x + .185, y - .375]);
  return [{ name: 'cloud', s, mat: 'cloth', amount: .1, color: (x, y) => mixHex('#666B84', '#B3B8CA', (y + .20) / .62), h: .0265, err: .0020, open: .5 },
    { name: 'eyes', s: S.join(0, ...[-1, 1].map(e => S.egg(on(e * .130, .060, -.006), [.036, .050, .020]))), mat: 'plain', amount: .9, color: '#2A2230', h: .0115, open: .9 }, { name: 'glints', s: S.join(0, ...[-1, 1].map(e => S.ball(S.add(on(e * .130 - .010, .080, .010), [0, 0, 0]), .0125))), mat: 'plain', amount: 0, color: '#FFFFFF', h: .0065, open: 1 },
    { name: 'mouth', mesh: stroke([[-.062, -.070], [-.034, -.042], [0, -.033], [.034, -.042], [.062, -.070]], .0125), mat: 'plain', amount: .3, color: '#2A2230', open: .9 }, { name: 'brows', mesh: together(...[-1, 1].map(e => stroke([[e * .195, .128, .7], [e * .150, .150], [e * .095, .168, .8]], .0125))), mat: 'plain', amount: .3, color: '#4A4960', open: .9 },
    { name: 'cheeks', s: S.join(0, ...[-1, 1].map(e => S.egg(on(e * .235, -.020, -.010), [.044, .026, .016]))), mat: 'cloth', amount: 0, color: '#C58CA0', h: .0125, open: .8 },
    { name: 'rain', mesh: together(drop(-.385, -.405, 1), drop(-.185, -.500, 1.1), drop(.015, -.390, .9), drop(.405, -.470, 1.05)), mat: 'plain', amount: .95, color: (x, y) => mixHex('#4B93F2', '#A5D2FF', (y + .56) / .2), open: .7 },
    { name: 'bolt', s: plate(plan(B), .022, .012, [.05, -.60, .32, -.17], { z: -.06 }), mat: 'plain', amount: .5, color: (x, y) => mixHex('#FFB526', '#FFE45A', (y + .58) / .38), h: .0125, open: .9 }];
};
export const goods3 = { shield: prop(shield), clock: prop(clock), briefcase: prop(briefcase), cloud: prop(cloud) };

// ------------------------------------------------------------------ things in the way; they stand on the ground
/** a block with bevelled edges, 24 vertices */
export function crate(c, h, b = .014, R = null) {
  const pos = [], tri = [], id = {}; for (let a = 0; a < 3; a++) for (const s of [-1, 1]) for (const p of [-1, 1]) for (const q of [-1, 1]) { const v = [0, 0, 0], u = (a + 1) % 3, w = (a + 2) % 3; v[a] = s * h[a]; v[u] = p * (h[u] - b); v[w] = q * (h[w] - b); id[[a, s, u, p, q]] = pos.length / 3; const o = R ? S.apply(R, v) : v; pos.push(o[0] + c[0], o[1] + c[1], o[2] + c[2]); }
  const V = (a, s, p, q) => id[[a, s, (a + 1) % 3, p, q]], P = i => [pos[i * 3], pos[i * 3 + 1], pos[i * 3 + 2]], face = l => { const g = S.cross(S.sub(P(l[1]), P(l[0])), S.sub(P(l[2]), P(l[0]))), m = S.mul(l.reduce((a, i) => S.add(a, P(i)), [0, 0, 0]), 1 / l.length), k = S.dot(g, S.sub(m, c)) < 0 ? l.slice().reverse() : l; for (let j = 1; j + 1 < k.length; j++) tri.push(k[0], k[j], k[j + 1]); };
  for (let a = 0; a < 3; a++) for (const s of [-1, 1]) face([V(a, s, -1, -1), V(a, s, 1, -1), V(a, s, 1, 1), V(a, s, -1, 1)]);
  for (let a = 0; a < 3; a++) { const u = (a + 1) % 3; for (const s of [-1, 1]) for (const p of [-1, 1]) face([V(a, s, p, -1), V(a, s, p, 1), V(u, p, 1, s), V(u, p, -1, s)]); }
  for (const x of [-1, 1]) for (const y of [-1, 1]) for (const z of [-1, 1]) face([V(0, x, y, z), V(1, y, z, x), V(2, z, x, y)]);
  return { pos: Float64Array.from(pos), tri: Uint32Array.from(tri), uv: Array(pos.length / 3 * 2).fill(0), volume: 1 };
}
const cone = () => {
  const r = y => .345 - .295 * (y - .08) / 1.02, o = .006, K = 28, P = (y, d = 0) => [r(y) + d, y], twice = q => [q, q];
  return [{ name: 'foot', s: S.join(.02, S.loft([[0, .425, .425, 0, .82], [.045, .425, .425, 0, .82], [.080, .395, .395, 0, .80]], { round: .018 }), S.loft([[.05, .37, .37, 0, 0], [.110, .345, .345, 0, 0]], { round: .015 })), mat: 'plain', amount: .5, color: (x, y) => mixHex('#D9500C', '#FF7D22', y / .09), h: .026, err: .0014, open: .5 },
    { name: 'cone', mesh: lathe([P(.09), P(.418), P(.418), ...twice(P(.424, o)), ...[.60, .60].map(y => P(y, o)), P(.606), P(.606), P(.718), P(.718), ...twice(P(.724, o)), P(.84, o), P(.84, o), P(.846), P(.846), P(1.02), [r(1.06) + .004, 1.06], [r(1.08), 1.092], [r(1.09) - .018, 1.100], [r(1.09) - .026, 1.094], [.012, 1.03]], K, { c: [0, .3, 0] }), mat: 'plain', amount: .55, color: (x, y, z) => (y > .4235 && y < .6005) || (y > .7235 && y < .8405) ? S.hex('#FFFFFF') : mixHex('#F2590F', '#FF9035', y / 1.0), open: .5 }];
};

const barrier = () => {
  // boards with slanted stripes all the way round
  const loop = [[-.104, -.022], [-.090, -.036], [.090, -.036], [.104, -.022], [.104, .022], [.090, .036], [-.090, .036], [-.104, .022]], board = (y, shift) => { const cuts = [-.78]; for (let i = 0; i <= 6; i++) cuts.push(-.72 + shift + i * .24); cuts.push(.78); const X = [...new Set(cuts.filter(x => x >= -.78 && x <= .78))], parts = [[], []];
    for (let i = 0; i + 1 < X.length; i++) { const at = (x, dy) => x <= -.779 || x >= .779 ? x : S.clamp(x + dy * .75, -.78, .78), pos = [], tri = [], n = loop.length; for (const x of [X[i], X[i + 1]]) for (const [dy, z] of loop) pos.push(at(x, dy), y + dy, z); for (let j = 0; j < n; j++) { const a = j, b = (j + 1) % n; tri.push(a, b, n + b, a, n + b, n + a); }
      if (i === 0) for (let j = 1; j + 1 < n; j++) tri.push(0, j + 1, j); if (i + 2 === X.length) for (let j = 1; j + 1 < n; j++) tri.push(n, n + j, n + j + 1);
      parts[i % 2].push(aim({ pos: Float64Array.from(pos), tri: Uint32Array.from(tri), uv: Array(pos.length / 3 * 2).fill(0), volume: 1 }, [(X[i] + X[i + 1]) / 2, y, 0])); } return parts; }, A = board(.55, 0), B = board(1.0, .12);
  const post = e => lathe([[.050, .04], [.050, 1.105], [.054, 1.110], [.054, 1.135], [.040, 1.145]], 14, { at: [e * .665, 0, .052], c: [0, .6, 0] }), foot = e => S.join(.02, S.brick([e * .665, .030, .02], [.175, .030, .27], .026), S.loft([[.04, .090, .090, 0, 0], [.105, .064, .064, 0, 0]], { round: .012 }) && S.put(S.loft([[.04, .090, .090, 0, 0], [.105, .064, .064, 0, 0]], { round: .012 }), [e * .665, 0, .052]));
  const lamp = e => lathe([[.050, 1.140], [.066, 1.150], [.069, 1.180], [.058, 1.222], [.032, 1.246], [0, 1.252]], 14, { at: [e * .665, 0, .052], c: [0, 1.1, 0] }), bolts = []; for (const e of [-1, 1]) for (const y of [.55, 1.0]) bolts.push(moved(lathe([[.026, -.004], [.024, .010], [.014, .016], [0, .017]], 8, { c: [0, -.1, 0] }), [e * .665, y, -.036], FACE));
  return [{ name: 'red', mesh: together(...A[0], ...B[1]), mat: 'plain', amount: .65, color: (x, y) => mixHex('#D9272F', '#F2504E', (((y + .45) % .45) - .0) / .3), open: .55 }, { name: 'white', mesh: together(...A[1], ...B[0]), mat: 'plain', amount: .65, color: '#FFFFFF', open: .55 },
    { name: 'posts', mesh: together(post(-1), post(1)), mat: 'plain', amount: .85, color: (x, y) => mixHex('#A7ABB8', '#DDE1EA', y), open: .5 }, { name: 'feet', s: S.join(0, foot(-1), foot(1)), mat: 'plain', amount: .5, color: '#5C6070', h: .024, err: .0014, open: .45 },
    { name: 'lamps', mesh: together(lamp(-1), lamp(1)), mat: 'plain', amount: 1, color: (x, y) => mixHex('#F58A0C', '#FFD257', (y - 1.14) / .1), open: .9 }, { name: 'bolts', mesh: together(...bolts), mat: 'plain', amount: .9, color: '#C3C7D2', open: .8 }];
};

const BOXES = ['#F7A8C4', '#9ED9C3', '#C3B1E1', '#FFE3A3'], BANDS = ['#E4577E', '#EDBB55', '#7E5BC2', '#E4577E'];
const gifts = count => () => {
  const w = [1.0, .86, .72], h = [.82, .78, .74], out = []; let y = 0;
  for (let i = 0; i < count; i++) {
    const W = w[i] / 2, H = h[i], Z = w[i] * .35, k = (i + count) % 4, yaw = i === 1 ? -8 : i === 2 ? 10 : 0, x = i === 1 ? .04 : 0, R = yaw ? S.turn(0, yaw, 0) : null, y0 = y, lid = .17, top = H - .004, P = (s, m) => S.put(s, [x, y0, 0], R), shade = (hexa, t) => S.mix(S.mul(S.hex(hexa), .86), S.hex(hexa), S.clamp(t));
    const gold = BANDS[k] === '#EDBB55', satin = c => ({ mat: gold ? 'gold' : 'silk', amount: gold ? 1 : .75, color: c });
    out.push({ name: 'box' + i, mesh: moved(crate([0, (H - lid) / 2 + .01, 0], [W - .022, (H - lid) / 2 + .01, Z - .022], .016), [x, y0, 0], R), mat: 'silk', amount: .25, color: (X, Y) => shade(BOXES[k], (Y - y0) / H * 1.1), open: .55 },
      { name: 'lid' + i, mesh: moved(crate([0, H - lid / 2, 0], [W, lid / 2, Z], .020), [x, y0, 0], R), mat: 'silk', amount: .35, color: S.mix(S.hex(BOXES[k]), [1, 1, 1], .16), open: .6 },
      { name: 'band' + i, mesh: moved(together(crate([0, (H - lid) / 2, 0], [.070, (H - lid) / 2, Z - .022 + .007], .006), crate([0, (H - lid) / 2, 0], [W - .022 + .007, (H - lid) / 2, .070], .006), crate([0, H - lid / 2, 0], [.070, lid / 2 + .007, Z + .007], .007), crate([0, H - lid / 2, 0], [W + .007, lid / 2 + .007, .070], .007)), [x, y0, 0], R), ...satin(BANDS[k]), open: .6 });
    { const dots = [], hx = W - .022, hz = Z - .022, hy = H - lid, dot = (f, u, v) => dots.push([0, 1, 2, 3, 4, 5].map(j => f(u + cos(j * PI / 3) * .0165, v + sin(j * PI / 3) * .0165))); for (let r = 0; r < 4; r++) for (let q = -4; q <= 4; q++) { const u = (q + (r % 2) / 2) * .150, v = (r + .55) * hy / 4; if (abs(u) > .105 && abs(u) < hx - .04) dot((a, b) => [a, b, -hz - .0016], u, v); if (abs(u) > .105 && abs(u) < hz - .04) for (const e of [-1, 1]) dot((a, b) => [e * (hx + .0016), b, a], u, v); }
      out.push({ name: 'dots' + i, mesh: moved(facets(dots, [0, hy / 2, 0]), [x, y0, 0], R), mat: 'silk', amount: .3, color: S.mix(S.hex(BOXES[k]), [1, 1, 1], .62), open: .8 }); }
    if (i === count - 1) {
      const n = S.norm([0, .32, -1]), c = [0, H + .085, -.02], a = [1, 0, 0], b = S.cross(n, a), at = (u, v, t = 0) => [0, 1, 2].map(j => c[j] + (a[j] * u - b[j] * v * -1 + n[j] * t) * 1), up = S.cross(n, S.norm(S.cross([0, 1, 0], n)));
      const Q = (u, v, t = 0) => [0, 1, 2].map(j => c[j] + a[j] * u + up[j] * v + n[j] * t);
      const loop = (e, tilt, s) => { const g = (r, o, t = 0) => Q(e * (cos(tilt) * r - sin(tilt) * o), sin(tilt) * r + cos(tilt) * o, t); return S.strand([[...g(.012, 0, .012), .034 * s, .026 * s], [...g(.080, .012, .026), .070 * s, .040 * s], [...g(.180, .022, .022), .100 * s, .046 * s], [...g(.262, .018, .004), .086 * s, .036 * s], [...g(.300, .006, -.012), .044 * s, .022 * s]], n, { n: 14, grooves: 1, deep: .22 }); };
      const tail = (e, l) => sweep([[...Q(e * .02, -.01, .02), .040, .010], [...Q(e * .085, -.070, .060), .056, .010], [e * .115, H + .013, -Z * .62, .062, .008], [e * .135, H - .030, -Z - .022, .062, .008], [e * .150, H - .19 * l, -Z - .022, .062, .008], [e * .152, H - .30 * l, -Z - .012, .058, .007]], (p, j) => S.norm([0, S.smooth(-Z * .85, -Z * .4, p[2]), -1]), { n: 18, around: 6, box: .5 });
      out.push({ name: 'bow', s: S.put(S.join(.008, loop(1, .20, 1.08), loop(-1, .20, 1.08), loop(1, .92, .74), loop(-1, .92, .74), S.egg(Q(0, .006, .044), [.056, .060, .046])), [x, y0, 0], R), ...satin(BANDS[k]), h: .0215, err: .0016, open: .5 }, { name: 'tails', mesh: moved(together(tail(1, 1), tail(-1, 1.18)), [x, y0, 0], R), ...satin(BANDS[k]), open: .55 });
    }
    y += H;
  }
  return out;
};

const jar = () => {
  const prof = [[0, .300], [.030, .325], [.140, .395], [.300, .470], [.460, .515], [.600, .5250], [.760, .505], [.900, .435], [1.010, .335], [1.070, .270], [1.120, .240], [1.170, .245]], body = S.loft(prof.map(([y, r]) => [y, r, r, 0, 0]), { round: .012 }), wall = S.curve(prof.map(([y, r]) => [r, y]), 26), rings = wall.map(([r, y]) => [r, y]);
  const cloth = S.loft([[1.035, .318, .318, 0, 0], [1.075, .285, .285, 0, 0], [1.130, .252, .252, 0, 0], [1.170, .262, .262, 0, 0], [1.235, .262, .262, 0, 0], [1.300, .220, .220, 0, 0], [1.345, .130, .130, 0, 0], [1.362, .060, .060, 0, 0]], { round: .016, pad: .05, fold: (a, y) => .030 * S.smooth(1.15, 1.05, y) * cos(a * 14 + .6 * sin(a * 3)) + .012 * S.smooth(1.16, 1.22, y) * S.smooth(1.33, 1.24, y) * cos(a * 9 + sin(a * 2)) });
  const dia = (s, lift, n = 7) => patch(body, Array.from({ length: n }, (_, i) => Array.from({ length: n }, (_, j) => { const u = (j / (n - 1) * 2 - 1) * s, v = (i / (n - 1) * 2 - 1) * s; return [(u - v) * .7071, .60 + (u + v) * .7071]; })), ([x, y]) => { const a = x / .53; return [[0, y, 0], [sin(a), 0, -cos(a)]]; }, { lift, fat: .012 });
  const knot = [0, 1.135, -.268];
  return [{ name: 'jar', mesh: lathe([[0, 0], ...rings], 32, { c: [0, .55, 0] }), mat: 'plain', amount: (x, y) => S.lerp(.12, .95, S.smooth(.16, .27, y + .03 * sin(atan2(z0(x), 1) * 3))), color: (x, y, z) => { const a = atan2(z, x), e = .20 + .030 * sin(a * 3 + 1) + .018 * sin(a * 7); return S.mix(S.hex('#8A5F42'), mixHex('#5E3319', '#A66C3A', (y - .2) / .75), S.smooth(e - .015, e + .02, y)); }, open: .5 },
    { name: 'cloth', s: cloth, mat: 'silk', amount: .45, color: (x, y) => mixHex('#B3152B', '#E83B4B', (y - 1.05) / .28), h: .0225, err: .0018, open: .45 }, { name: 'cord', mesh: together(hoop([0, 1.128, 0], [0, 1, 0], .262, .020, 30, 6), hoop([0, 1.158, 0], [0, 1, 0], .260, .016, 30, 6)), mat: 'gold', color: '#F0C565', open: .6 },
    { name: 'knot', s: S.join(.004, S.ball(knot, .034), ...[-1, 1].map(e => S.strand([[knot[0] + e * .01, knot[1], knot[2] - .010, .012, .010], [knot[0] + e * .06, knot[1] + .030, knot[2] - .012, .026, .014], [knot[0] + e * .10, knot[1] + .012, knot[2] + .002, .022, .012], [knot[0] + e * .06, knot[1] - .012, knot[2] - .004, .012, .010]], [0, 0, -1], { n: 12, grooves: 0, deep: 0 }))), mat: 'gold', color: '#F7D27C', h: .0125, open: .6 },
    { name: 'tassels', mesh: together(...[-1, 1].map(e => together(sweep([[e * .008, 1.12, -.285, .008, .008], [e * .035, 1.05, -.345, .008, .008], [e * .050, .975, -.420, .008, .008]], () => [0, 0, -1], { n: 5, around: 5 }), sweep([[e * .050, .985, -.415, .014, .014], [e * .052, .955, -.440, .024, .020], [e * .056, .860, -.485, .030, .020]], () => [0, .3, -1], { n: 5, around: 7, tip: .008, end: .004 })))), mat: 'silk', amount: .5, color: '#F0C565', open: .6 },
    { name: 'labelRim', mesh: dia(.232, .006), mat: 'gold', color: '#F2C765', open: .8 }, { name: 'label', mesh: dia(.208, .011), mat: 'silk', amount: .3, color: (x, y) => mixHex('#C01A30', '#E23548', (y - .35) / .5), open: .9 }];
  function z0(x) { return x * 3; }
};

const wall = () => {
  const list = [], X0 = -1.1, H = .21, L = .44, G = .010; for (let row = 0; row < 4; row++) { const off = row % 2 ? -L / 2 : 0; for (let i = 0; i < 6; i++) { const a = max(X0, X0 + off + i * L), b = min(-X0, X0 + off + (i + 1) * L); if (b - a < .05) continue; const h = hash(i, row, 3), g = hash(i, row, 9); list.push(crate([(a + b) / 2, row * H + H / 2, 0], [(b - a) / 2 - G, H / 2 - G, .300 + (g - .5) * .012], .018, S.turn((g - .5) * .8, (h - .5) * .7, (h - .5) * .8))); } }
  const tone = (x, y) => { const row = floor(y / H), i = floor((x - X0 + (row % 2 ? L / 2 : 0)) / L), h = hash(i, row, 21); return h < .34 ? '#B5523B' : h < .67 ? '#C4634A' : h < .88 ? '#A3452F' : '#CC7256'; }, stones = [-.765, 0, .765].map((x, i) => crate([x, .900, 0], [.383 - .006, .060, .350], .020, S.turn(0, (i - 1) * .4, 0)));
  const blade = (x, z, a, l, w) => sweep([[x, 0, z, w, .006], [x + sin(a) * l * .35, l * .55, z - .02, w * .9, .006], [x + sin(a) * l * .95, l, z - .05, .003, .003]], () => [0, .2, -1], { n: 4, around: 4, end: .008 }), tuft = (x, z, k, s) => [...Array(7)].map((_, i) => blade(x + (i - 3) * .022 * k, z + .012 * (i % 3), (i - 3) * .30 + .1 * s, (.15 + .07 * hash(i, 5, s)) * k, .013 * k)), flower = (x, y, z, r) => together(...[0, 1, 2, 3, 4].map(i => { const a = i * TAU / 5 + .3; return sweep([[x + cos(a) * r * .2, y + sin(a) * r * .2, z, r * .22, .005], [x + cos(a) * r * .75, y + sin(a) * r * .75, z - .012, r * .42, .006], [x + cos(a) * r * 1.1, y + sin(a) * r * 1.1, z - .006, r * .20, .004]], () => [0, .3, -1], { n: 3, around: 5 }); }));
  return [{ name: 'joints', mesh: crate([0, .42, 0], [1.085, .420, .288], .01), mat: 'cloth', amount: 0, color: (x, y) => mixHex('#C2A08C', '#E8C9B5', y / .5), open: .4 }, { name: 'bricks', mesh: together(...list), mat: 'cloth', amount: .1, color: (x, y, z) => S.mul(S.hex(tone(x, y)), .90 + .14 * S.clamp(y / .8)), open: .5 },
    { name: 'cap', mesh: together(...stones), mat: 'cloth', amount: .1, color: (x, y) => mixHex('#8D847E', '#BDB3AB', (y - .84) / .12), open: .6 }, { name: 'grass', mesh: together(...tuft(-.86, -.325, 1.15, 1), ...tuft(.62, -.325, .9, 2), ...tuft(1.02, -.310, 1.2, 3)), mat: 'petal', color: (x, y) => mixHex('#4F8F45', '#9CCB62', y / .2), open: .6 },
    { name: 'flowers', mesh: together(flower(-.800, .165, -.350, .038), flower(-.905, .215, -.350, .034), flower(1.050, .200, -.345, .036)), mat: 'petal', color: '#FFE9F0', open: .8 }, { name: 'hearts', s: S.join(0, S.ball([-.800, .165, -.366], .012), S.ball([-.905, .215, -.366], .011), S.ball([1.050, .200, -.361], .012)), mat: 'plain', amount: .3, color: '#FFC83D', h: .008, open: .9 }];
};
export const goods4 = { cone: prop(cone), barrier: prop(barrier), gift1: prop(gifts(1)), gift2: prop(gifts(2)), gift3: prop(gifts(3)), jar: prop(jar), wall: prop(wall) };

const suitcase = () => {
  const c = [0, .62, 0], H = [.375, .5, .21], rib = u => { const q = abs(u / .125 - Math.round(u / .125)); return S.smooth(.50, .30, q); }, shell = S.bump(S.brick(c, H, .075), (x, y, z) => { const front = S.smooth(.150, .195, abs(z)), side = S.smooth(.320, .360, abs(x)), in1 = S.smooth(.44, .40, abs(y - .62)); return .021 * in1 * (front * rib(x) * S.smooth(.335, .31, abs(x)) + side * (1 - front) * rib(z * 1.0)); }, .02);
  const rails = S.minus(S.brick(c, [H[0] + .008, H[1] + .008, .017], .017), S.brick(c, [H[0] - .02, H[1] - .02, .05], .05), 0), guard = [-1, 1].flatMap(a => [-1, 1].map(b => S.ball([a * H[0], .62 + b * H[1], -.12], .118))), corners = S.common(S.swell(S.brick(c, H, .075), .012), S.join(0, ...guard), .008);
  const wheel = (x, z) => { const hub = lathe([[0, -.030], [.050, -.030], [.066, -.022], [.070, -.010], [.070, .010], [.066, .022], [.050, .030], [0, .030]], 16, { R: S.turn(0, 0, 90), c: [0, 0, 0] }); return moved(hub, [x, .070, z]); }, W = [[-.27, -.12], [.27, -.12], [-.27, .12], [.27, .12]], fork = ([x, z]) => S.join(.008, S.brick([x, .115, z], [.046, .030, .040], .014), S.brick([x - .042, .085, z], [.008, .035, .024], .007), S.brick([x + .042, .085, z], [.008, .035, .024], .007));
  const bar = e => sweep([[e * .185, 1.08, .06, .017, .013], [e * .185, 1.40, .06, .017, .013]], () => [0, 0, -1], { n: 1, around: 8, box: .4, curve: false }), face = -.2330;
  const sticker = (d2, h, z, box) => S.shape((x, y, q) => max(d2(x, y), abs(q - z) - h), [box[0], box[1], z - h - .004, box[2], box[3], z + h + .004]), hl = heartLine(36, .285).map(([x, y]) => [x + .125, y + .850]), big = heartLine(36, .345).map(([x, y]) => [x + .125, y + .850]), prism = (line, z0, z1) => { const n = line.length, m = facets([line.map(([x, y]) => [x, y, z0]), ...line.map((p, i) => { const q = line[(i + 1) % n]; return [[...p, z0], [...q, z0], [...q, z1], [...p, z1]]; })], [line.reduce((a, p) => a + p[0], 0) / n, line.reduce((a, p) => a + p[1], 0) / n, z1]); return m; };
  const card = (w, h, r) => { const p = [], R = S.turn(0, 0, 8); for (const [a, b, o] of [[1, 1, 0], [-1, 1, 90], [-1, -1, 180], [1, -1, 270]]) for (let i = 0; i <= 3; i++) { const g = (o + i * 30) * D, q = S.apply(R, [a * (w - r) + cos(g) * r, b * (h - r) + sin(g) * r, 0]); p.push([q[0] - .125, q[1] + .450]); } return p; }, tag = [[.165, 1.03], [.245, 1.03], [.250, .985], [.250, .860], [.160, .860], [.160, .985]];
  return [{ name: 'shell', s: shell, mat: 'plain', amount: .72, color: (x, y, z) => S.mul(mixHex('#1B8FA3', '#38CBD9', (y - .1) / 1.0), abs(z) > .17 && abs(x) < .33 && abs(y - .62) < .42 ? .72 + .28 * rib(x) : 1), h: .0205, err: .0007, open: .45 }, { name: 'corners', s: corners, mat: 'plain', amount: .7, color: '#17788A', h: .0205, open: .6 }, { name: 'rails', s: rails, mat: 'plain', amount: .95, color: '#E4E8EF', h: .0185, err: .0012, open: .6 },
    { name: 'bars', mesh: together(bar(-1), bar(1)), mat: 'plain', amount: .95, color: '#C5CAD5', open: .5 }, { name: 'grip', s: S.join(.012, S.brick([0, 1.410, .06], [.225, .030, .034], .026), ...[-1, 1].map(e => S.brick([e * .185, 1.395, .06], [.034, .034, .030], .020))), mat: 'plain', amount: .4, color: '#34303C', h: .0195, open: .6 },
    { name: 'carry', mesh: sweep([[-.105, 1.112, 0, .026, .013], [-.095, 1.160, 0, .026, .015], [0, 1.172, 0, .028, .017], [.095, 1.160, 0, .026, .015], [.105, 1.112, 0, .026, .013]], (p, i) => S.norm([p[0] * 5, 1, 0]), { n: 12, around: 8, box: .3 }), mat: 'plain', amount: .4, color: '#34303C', open: .6 },
    { name: 'wheels', mesh: together(...W.map(([x, z]) => wheel(x, z))), mat: 'plain', amount: .35, color: '#38343F', open: .5 }, { name: 'forks', s: S.join(0, ...W.map(fork)), mat: 'plain', amount: .7, color: '#6B7080', h: .0145, open: .5 },
    { name: 'heartRim', mesh: prism(big, face - .003, face + .03), mat: 'plain', amount: .4, color: '#FFFFFF', open: .8 }, { name: 'heart', mesh: prism(hl, face - .006, face + .01), mat: 'plain', amount: .5, color: (x, y) => mixHex('#F2527B', '#FF8AA6', (y - .75) / .2), open: .9 },
    { name: 'cardRim', mesh: prism(card(.172, .098, .030), face - .003, face + .03), mat: 'plain', amount: .4, color: '#FF9FB6', open: .8 }, { name: 'card', mesh: prism(card(.156, .082, .020), face - .006, face + .01), mat: 'plain', amount: .4, color: '#FFFFFF', open: .9 }];
};

const tower = () => {
  const G = .44, bowl = [[.014, .152], [.066, .192], [.104, .255], [.122, .330], [.130, .420]], K = 11, glass = [], wine = [], stem = [], foam = [];
  const place = []; for (let row = 0; row < 5; row++) for (let i = 0; i < 5 - row; i++) place.push([(i - (4 - row) / 2) * .26, .24 + row * G, row < 4 ? -.045 : 0, row]);
  for (const [x, y, z, row] of place) { const at = [x, y, z], c = [0, .3, 0];
    wine.push(lathe([[.012, .165], [.056, .195], [.090, .255], [.107, .345], [.107, .345], [0, .345]], 10, { at, c })); glass.push(lathe(bowl, K, { at, c })); stem.push(lathe([[.082, 0], [.078, .009], [.020, .022], [.011, .150]], 8, { at, c: [0, .02, 0] })); if (row > 2) foam.push(at); }
  const bead = (x, y, z, r) => S.ball([x, y, z], r), ty = .24 + 4 * G + .345, cloth = S.loft([[0, .645, .300, 0, .9], [.12, .636, .291, 0, .9], [.215, .630, .285, 0, .9]], { round: .014, pad: .03, fold: (a, y) => .013 * cos(a * 24) * S.smooth(.17, 0, y) }), swag = [];
  for (let i = 0; i < 4; i++) { const a = -.60 + i * .30, b = a + .30, p = []; for (let j = 0; j <= 8; j++) { const t = j / 8; p.push([a + (b - a) * t, .190 - .075 * sin(PI * t), -.318 - .006 * sin(PI * t), .012 + .008 * sin(PI * t), .010]); } swag.push(sweep(p, () => [0, 0, -1], { n: 10, around: 6, tip: .006, end: .006 })); }
  const knots = [-.60, -.30, 0, .30, .60].map(x => S.ball([x, .192, -.322], .026));
  return [{ name: 'cloth', s: cloth, mat: 'cloth', amount: .2, color: (x, y) => mixHex('#E3D5D3', '#FFFFFF', y / .16), h: .024, err: .0018, open: .45 }, { name: 'top', mesh: crate([0, .228, 0], [.650, .014, .300], .008), mat: 'plain', amount: .8, color: '#FFFDFB', open: .6 }, { name: 'trim', mesh: crate([0, .208, 0], [.656, .009, .306], .006), mat: 'gold', color: '#F0C765', open: .6 },
    { name: 'swags', mesh: together(...swag), mat: 'silk', amount: .6, color: '#F2C765', open: .6 }, { name: 'knots', s: S.join(0, ...knots), mat: 'silk', amount: .5, color: '#F6A6BD', h: .0145, open: .7 },
    { name: 'wine', mesh: together(...wine), mat: 'plain', amount: .85, color: (x, y, z) => { const row = floor((y - .24) / G), t = (y - .24 - row * G - .165) / .18; return mixHex('#EDB64A', '#FFEFB4', t); }, open: .8 }, { name: 'stems', mesh: together(...stem), mat: 'plain', amount: .95, color: '#EEF2F8', open: .6 },
    { name: 'foam', s: S.join(.008, S.egg([0, ty + .012, 0], [.088, .028, .088]), bead(-.05, ty + .042, -.03, .020), bead(.03, ty + .048, -.045, .016), bead(.055, ty + .040, .01, .019), bead(-.005, ty + .055, .01, .022)), mat: 'plain', amount: .5, color: '#FFFBEA', h: .0145, open: .9 },
    { name: 'glass', mesh: together(...glass), sheer: true, mat: 'glass', color: [.97, .98, 1, .20] }];
};

// ------------------------------------------------------------------ what the couple holds in the little scenes
const ringbox = () => {
  const half = (h, up) => S.minus(S.brick([0, h / 2, 0], [.122, h / 2, .112], .022), S.brick([0, up ? h : 0, 0], [.102, h * .62, .092], .012), .003), base = S.put(half(.095, true), [0, -.080, 0]), hinge = [0, .018, .112], lid = S.put(S.put(half(.085, false), [0, 0, -.112]), hinge, S.turn(68, 0, 0)), trim = (y, w, d) => { const p = []; for (const [a, b] of [[-1, -1], [1, -1], [1, 1], [-1, 1]]) p.push([a * w, y, b * d]); return p; };
  const loop = (pts, r) => { const line = []; const n = pts.length; for (let i = 0; i < n; i++) { const a = pts[i], b = pts[(i + 1) % n]; for (let j = 0; j < 6; j++) { const t = (j + .5) / 6; line.push([...[0, 1, 2].map(k => a[k] + (b[k] - a[k]) * t), r, r]); } } return sweep(line, () => [0, 1, 0], { n: line.length, around: 5, closed: true, curve: false }); };
  const c = [0, .115, .005];
  return [{ name: 'velvet', s: S.join(0, base, lid), mat: 'cloth', amount: .3, color: (x, y) => mixHex('#7E0F2A', '#B01E3E', (y + .08) / .3), h: .0112, err: .0008, open: .45 }, { name: 'trim', mesh: loop(trim(.014, .112, .102), .0055), mat: 'gold', color: '#F2CC74', open: .7 },
    { name: 'cushion', s: S.join(.012, S.brick([-.052, .012, .005], [.050, .030, .092], .022), S.brick([.052, .012, .005], [.050, .030, .092], .022)), mat: 'silk', amount: .4, color: '#FFF8F1', h: .0125, open: .6 }, { name: 'lining', s: S.put(S.brick([0, .040, -.112], [.099, .028, .089], .020), hinge, S.turn(68, 0, 0)), mat: 'silk', amount: .5, color: '#FFF1EA', h: .0135, open: .6 },
    { name: 'ring', mesh: hoop(c, [0, 0, 1], .076, .0145, 28, 8), mat: 'gold', color: '#F4C968', open: .6 }, { name: 'seat', s: S.egg([0, .198, .005], [.028, .015, .024]), mat: 'gold', color: '#F4C968', h: .0075, open: .6 }, { name: 'prongs', s: S.join(.002, ...[45, 135, 225, 315].map(a => S.tube([[cos(a * D) * .014, .198, .005 + sin(a * D) * .014, .007], [cos(a * D) * .046, .240, .005 + sin(a * D) * .046, .0062]]))), mat: 'gold', color: '#F7D98F', h: .0065, open: .8 }];
};
const jewel = () => [{ name: 'gem', mesh: brilliant(.132, { at: [0, -.030, 0] }), mat: 'plain', amount: 1, color: (x, y, z, n, u) => S.mix(sparkle(x, y, z, n, u), S.hex('#BDF3FF'), .62), open: 1 }];
const cup = () => teacup();
const teatray = () => lacquer(.205, .75);
const star = () => [{ name: 'star', s: starShape(.115, .055, .022), mat: 'plain', amount: .8, color: (x, y) => mixHex('#F5AE1E', '#FFE46B', (y + .1) / .2), h: .0105, open: 1 }];
const smaller = (list, k) => list.map(p => ({ ...p, ...(p.s ? { s: S.put(p.s, [0, 0, 0], null, k), h: p.h * k, err: (p.err ?? .001) * 1.2 } : { mesh: moved(p.mesh, [0, 0, 0], null, k) }), color: typeof p.color === 'function' ? (x, y, z, ...a) => p.color(x / k, y / k, z / k, ...a) : p.color }));
const spark = () => [{ name: 'spark', mesh: facets(Array.from({ length: 8 }, (_, i) => { const P = j => { const a = j * PI / 4, r = j % 2 ? .020 : .100; return [cos(a) * r, sin(a) * r, 0]; }; return [P(i), P(i + 1), [0, 0, -.022]]; }), [0, 0, .1]), mat: 'plain', amount: .3, color: (x, y) => mixHex('#FFFFFF', '#FFEFA8', hypot(x, y) / .09), open: 1 }];
const charm = () => smaller(shieldPieces(.95, 0, .55), .337);
export const goods5 = { suitcase: prop(suitcase), tower: prop(tower), ringbox: prop(ringbox), gem: prop(jewel), teacup: prop(cup), teatray: prop(teatray), star: prop(star), spark: prop(spark), charm: prop(charm) };
