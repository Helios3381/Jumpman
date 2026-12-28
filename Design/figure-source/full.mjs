// Chubby bodies: reshapes a finished figure bone by bone, so that every outfit gets the same build: a large head, a round body almost as wide as
// the head, short sturdy limbs. (The first version of the game had about these sizes.)
// chest, belly: [depth, width]; hem: the edge of a skirt; side: how far out the shoulders sit; gap: how far the legs move apart; head: size of the head;
// drop: how much deeper it sits; size: the whole figure; tall: how much of its height each part keeps, as [height, share] from the ground up
const { sin, cos, abs, min, max, hypot, PI } = Math, D = PI / 180;
const step = (a, b, v) => { const t = min(1, max(0, (v - a) / (b - a))); return t * t * (3 - 2 * t); }, mix = (a, b, t) => a + (b - a) * t;

const HIM = { size: 1.055, chest: [1.36, 1.27], belly: [1.42, 1.30], neck: 1.24, side: 1.38, leg: 1.40, gap: 1.34, shin: 1.44, foot: 1.24, arm: 1.50, fore: 1.48, hand: 1.34, drop: .016, head: 1.08, tall: h => [[.10, 1], [.18, .74], [h.hip - .10, .74], [h.hip + .04, 1.14]] };
const HER = { size: 1.07, chest: [1.42, 1.39], belly: [1.49, 1.43], neck: 1.18, side: 1.50, hem: 1.36, leg: 1.46, gap: 1.34, shin: 1.48, foot: 1.24, arm: 1.55, fore: 1.52, hand: 1.36, drop: .012, head: 1.09, tall: h => [[.09, 1], [.16, .70], [.34, .74], [.44, .98], [h.waist - .06, 1.0], [h.waist + .04, 1.14]] };
// the legs stay hidden in a mermaid gown: there it is the silk that gets wider
const GOWN = { ...HER, chest: [1.40, 1.33], side: 1.34, drop: .036, belly: [1.50, 1.42], hem: 1.40, leg: 1.12, shin: 1.12, gap: 1.10, tall: h => [[.10, 1], [.20, .82], [h.waist - .10, .88], [h.waist + .04, 1.14]] };
const less = (q, k) => Object.fromEntries(Object.entries(q).map(([n, v]) => [n, n === 'size' ? 1 : v === null ? null : n === 'drop' ? v * k : n === 'tall' ? h => v(h).map(([y, s]) => [y, 1 + (s - 1) * k]) : Array.isArray(v) ? v.map(u => 1 + (u - 1) * k) : 1 + (v - 1) * k]));
export const FULL = {
  him: HIM, groom: HIM, fiance: HIM, her: HER, bride: GOWN, fiancee: GOWN,
  lad: less(HIM, .9), mate: less(HIM, .9), gent: less(HIM, .9), uncle: less(HIM, .9), rider: { ...less(HIM, .9), tall: null }, grandpa: less(HIM, .85),
  miss: less(HER, .9), girl: less(HER, .9), lady: less(HER, .9), madam: less(HER, .9), grandma: less(HER, .85),
};

function measures(fig) {
  const b = fig.sk.bones, at = n => { let i = fig.sk.id[n], p = [0, 0, 0]; while (i >= 0) { p = p.map((v, k) => v + b[i].pos[k]); i = b[i].parent; } return p; };
  return { hip: at('hip')[1], leg: abs(at('legR')[2]), knee: at('kneeR')[1], waist: at('torso')[1], shoulder: at('sideR')[1], wide: abs(at('sideR')[2]), elbow: at('sideR')[1] - at('elbowR')[1], head: at('head')[1], away: (fig.bind.sideL?.[0] ?? 0) * D };
}
/** new height for an old one: the shares added up from the ground */
function tower(rows) {
  const N = 260, H = .01, t = new Float64Array(N + 1), share = y => { if (y <= rows[0][0]) return rows[0][1]; for (let i = 1; i < rows.length; i++) if (y <= rows[i][0]) { const a = rows[i - 1], b = rows[i]; return mix(a[1], b[1], step(a[0], b[0], y)); } return rows.at(-1)[1]; };
  for (let i = 0; i < N; i++) t[i + 1] = t[i] + share((i + .5) * H) * H;
  return y => { if (y <= 0) return y * rows[0][1]; const v = min(N - 1e-9, y / H), i = v | 0; return mix(t[i], t[i + 1], v - i); };
}

/** where each bone carries a point */
function movers(fig, q) {
  const m = measures(fig), c = cos(m.away), s = sin(m.away), Y = q.tall ? tower(q.tall(m)) : y => y, K = q.head ?? 1, R = q.reach ?? 1;
  const wide = y => { const up = step(m.waist + .06, m.shoulder - .02, y), top = step(m.shoulder + .015, m.shoulder + .10, y); return [0, 1].map(i => mix(mix(q.belly[i], q.chest[i], up), q.neck, top)); };
  const torso = (x, y, z) => { const k = wide(y); return [x * k[0], Y(y), z * k[1]]; };
  const skirt = (x, y, z) => { const k = wide(max(y, m.waist)), t = step(m.waist, m.waist - .42, y), h = q.hem ?? 1; return [x * mix(k[0], h, t), Y(y), z * mix(k[1], h, t)]; };
  const side = m.wide * (q.side ?? wide(m.shoulder)[1]), gap = m.leg * q.gap, top = Y(m.shoulder), neck = Y(m.head) - q.drop;
  const arm = e => (x, y, z) => {
    const dy = y - m.shoulder, dz = z - e * m.wide, a = -dy * c + dz * e * s, oy = dy + a * c, oz = dz - e * a * s, reach = m.elbow + .15;
    const k = mix(mix(q.arm, q.fore, step(m.elbow - .06, m.elbow + .06, a)), q.hand, step(reach - .045, reach + .02, a)), l = a > reach ? reach * R + (a - reach) * q.hand : a * R;
    return [x * k, top - l * c + oy * k, e * side + e * l * s + oz * k];
  };
  const leg = e => (x, y, z) => { const k = mix(q.leg, q.shin, step(m.knee + .06, m.knee - .06, y)); return [x * k, Y(y), (z - e * m.leg) * k + e * gap]; };
  // a shoe keeps its own shape, whatever trousers fall on it
  const shoe = e => (x, y, z) => [x * q.foot, y * mix(1, q.foot, .5), (z - e * m.leg) * q.foot + e * gap];
  const head = (x, y, z) => [x * K, neck + (y - m.head) * K, z * K], L = arm(-1), A = arm(1), l = leg(-1), r = leg(1);
  return { m, Y, K, R, side, gap, top, neck, shoes: { kneeL: shoe(-1), kneeR: shoe(1) }, of: { body: torso, hip: torso, torso, legL: l, kneeL: l, legR: r, kneeR: r, sideL: L, armL: L, elbowL: L, sideR: A, armR: A, elbowR: A, head, look: head, tail: head, skirt, skirtF: skirt, skirtB: skirt } };
}

export function widen(fig, q, piece, r) {
  const W = fig.fuller ??= movers(fig, q), of = /^(shoe|sole|heel)/.test(piece.name) ? W.shoes : W.of, n = r.pos.length / 3, E = .0015;
  const to = (x, y, z) => { const h = piece.hold(x, y, z), a = of[h[0]](x, y, z); if (!(h[2] > 0)) return a; const b = of[h[1]](x, y, z), t = h[2]; return [mix(a[0], b[0], t), mix(a[1], b[1], t), mix(a[2], b[2], t)]; }, Q = q.size ?? 1;
  for (let i = 0; i < n; i++) {
    const o = i * 3, x = r.pos[o], y = r.pos[o + 1], z = r.pos[o + 2], p = to(x, y, z);
    // how the surroundings of the point are stretched: columns of the derivative
    const d = [[E, 0, 0], [0, E, 0], [0, 0, E]].map(v => { const a = to(x + v[0], y + v[1], z + v[2]), b = to(x - v[0], y - v[1], z - v[2]); return [0, 1, 2].map(k => (a[k] - b[k]) / (2 * E)); });
    const X = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]], c0 = X(d[1], d[2]), c1 = X(d[2], d[0]), c2 = X(d[0], d[1]), N = r.nor, T = r.tan;
    const nn = [0, 1, 2].map(k => c0[k] * N[o] + c1[k] * N[o + 1] + c2[k] * N[o + 2]), ln = hypot(...nn) || 1, tt = [0, 1, 2].map(k => d[0][k] * T[o] + d[1][k] * T[o + 1] + d[2][k] * T[o + 2]);
    for (let k = 0; k < 3; k++) { nn[k] /= ln; r.pos[o + k] = p[k] * Q; N[o + k] = nn[k]; }
    const u = tt[0] * nn[0] + tt[1] * nn[1] + tt[2] * nn[2]; for (let k = 0; k < 3; k++) tt[k] -= nn[k] * u; const lt = hypot(...tt) || 1; for (let k = 0; k < 3; k++) T[o + k] = tt[k] / lt;
  }
  return r;
}

/** the joints that go with it */
export function joints(fig, q) {
  const { m, Y, K, R, side, gap, top, neck } = movers(fig, q), hip = Y(m.hip), knee = Y(m.knee) - hip, waist = Y(m.waist);
  const at = { hip: p => [0, hip, 0], legL: p => [p[0], p[1], -gap], legR: p => [p[0], p[1], gap], kneeL: p => [p[0], knee, p[2]], kneeR: p => [p[0], knee, p[2]], torso: p => [0, waist, 0], sideL: p => [p[0], top - waist, -side], sideR: p => [p[0], top - waist, side],
    elbowL: p => [p[0], -m.elbow * R, p[2]], elbowR: p => [p[0], -m.elbow * R, p[2]], head: p => [p[0], neck - waist, p[2]], tail: p => p.map(v => v * K), skirt: p => [p[0], waist, p[2]] };
  return { ...fig.sk, bones: fig.sk.bones.map(b => ({ ...b, pos: (at[b.name] ? at[b.name](b.pos) : b.pos).map(v => v * (q.size ?? 1)) })) };
}
