// Shapes described by their distance: every shape is { f(x, y, z) -> distance (negative inside), b: [x0,y0,z0,x1,y1,z1] }.
// They melt into each other like clay, can be cut, hollowed out and dressed with other shapes.
const { sqrt, min, max, abs, sin, cos, atan2, PI, sign, pow } = Math;
const INF = 1e9;

// ------------------------------------------------------------------ vectors
export const add = (a, b) => [a[0] + b[0], a[1] + b[1], a[2] + b[2]];
export const sub = (a, b) => [a[0] - b[0], a[1] - b[1], a[2] - b[2]];
export const mul = (a, k) => [a[0] * k, a[1] * k, a[2] * k];
export const dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
export const cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
export const len = a => sqrt(dot(a, a));
export const norm = a => { const l = len(a) || 1; return [a[0] / l, a[1] / l, a[2] / l]; };
export const mix = (a, b, t) => a.map((v, i) => v + (b[i] - v) * t);
export const lerp = (a, b, t) => a + (b - a) * t;
export const clamp = (x, a = 0, b = 1) => x < a ? a : x > b ? b : x;
export const smooth = (a, b, x) => { const t = clamp((x - a) / (b - a)); return t * t * (3 - 2 * t); };
export const deg = PI / 180;

export const spline1 = (a, b, c, d, t) => b + 0.5 * t * (c - a + t * (2 * a - 5 * b + 4 * c - d + t * (3 * (b - c) + d - a)));
/** a smooth curve through all points, sampled n+1 times (points may have any number of coordinates) */
export function curve(p, n) {
  const out = [], m = p.length - 1;
  for (let i = 0; i <= n; i++) {
    const x = i / n * m, k = min(m - 1, Math.floor(x)), t = x - k;
    const a = p[max(0, k - 1)], b = p[k], c = p[k + 1], d = p[min(m, k + 2)];
    out.push(b.map((_, j) => spline1(a[j], b[j], c[j], d[j], t)));
  }
  return out;
}
/** value of a list of [x, y] pairs at x, smooth between them */
export function table(rows) {
  const xs = rows.map(r => r[0]), n = rows.length;
  return x => {
    if (x <= xs[0]) return rows[0][1];
    if (x >= xs[n - 1]) return rows[n - 1][1];
    let i = 0; while (x > xs[i + 1]) i++;
    const t = (x - xs[i]) / (xs[i + 1] - xs[i]);
    const y0 = rows[max(0, i - 1)][1], y1 = rows[i][1], y2 = rows[i + 1][1], y3 = rows[min(n - 1, i + 2)][1];
    // monotone enough: limit the tangents
    const h = xs[i + 1] - xs[i], s = (y2 - y1) / h;
    const s0 = i > 0 ? (y1 - y0) / (xs[i] - xs[i - 1]) : s, s2 = i + 2 < n ? (y3 - y2) / (xs[i + 2] - xs[i + 1]) : s;
    let m1 = s0 * s <= 0 ? 0 : (s0 + s) / 2, m2 = s * s2 <= 0 ? 0 : (s + s2) / 2;
    if (i === 0) m1 = s; if (i + 2 >= n) m2 = s;
    const lim = 3 * abs(s); m1 = clamp(m1, -lim, lim); m2 = clamp(m2, -lim, lim);
    const t2 = t * t, t3 = t2 * t;
    return (2 * t3 - 3 * t2 + 1) * y1 + (t3 - 2 * t2 + t) * h * m1 + (-2 * t3 + 3 * t2) * y2 + (t3 - t2) * h * m2;
  };
}

// ------------------------------------------------------------------ boxes
const grow = (b, r) => [b[0] - r, b[1] - r, b[2] - r, b[3] + r, b[4] + r, b[5] + r];
const unite = bs => { const o = [INF, INF, INF, -INF, -INF, -INF]; for (const b of bs) for (let i = 0; i < 3; i++) { o[i] = min(o[i], b[i]); o[i + 3] = max(o[i + 3], b[i + 3]); } return o; };
export const away = (b, x, y, z) => {
  const dx = x < b[0] ? b[0] - x : x > b[3] ? x - b[3] : 0, dy = y < b[1] ? b[1] - y : y > b[4] ? y - b[4] : 0, dz = z < b[2] ? b[2] - z : z > b[5] ? z - b[5] : 0;
  return dx === 0 && dy === 0 ? dz : dx === 0 && dz === 0 ? dy : dy === 0 && dz === 0 ? dx : sqrt(dx * dx + dy * dy + dz * dz);
};
export const shape = (f, b) => ({ f, b });
export { grow, unite };

// ------------------------------------------------------------------ simple bodies
export const ball = (c, r) => shape((x, y, z) => { x -= c[0]; y -= c[1]; z -= c[2]; return sqrt(x * x + y * y + z * z) - r; }, [c[0] - r, c[1] - r, c[2] - r, c[0] + r, c[1] + r, c[2] + r]);

export function egg(c, r) {
  const [cx, cy, cz] = c, ix = 1 / r[0], iy = 1 / r[1], iz = 1 / r[2], least = min(r[0], r[1], r[2]);
  return shape((x, y, z) => {
    x = (x - cx) * ix; y = (y - cy) * iy; z = (z - cz) * iz;
    const k0 = sqrt(x * x + y * y + z * z);
    if (k0 < 1e-4) return -least;
    const a = x * ix, b = y * iy, d = z * iz;
    return k0 * (k0 - 1) / sqrt(a * a + b * b + d * d);
  }, [cx - r[0], cy - r[1], cz - r[2], cx + r[0], cy + r[1], cz + r[2]]);
}

/** a box with rounded edges; half = half sizes */
export function brick(c, half, r) {
  const hx = half[0] - r, hy = half[1] - r, hz = half[2] - r;
  return shape((x, y, z) => {
    const qx = abs(x - c[0]) - hx, qy = abs(y - c[1]) - hy, qz = abs(z - c[2]) - hz;
    const ax = max(qx, 0), ay = max(qy, 0), az = max(qz, 0);
    return sqrt(ax * ax + ay * ay + az * az) + min(max(qx, qy, qz), 0) - r;
  }, [c[0] - half[0], c[1] - half[1], c[2] - half[2], c[0] + half[0], c[1] + half[1], c[2] + half[2]]);
}

/** a ring lying in the plane with the given axis */
export function ring(c, axis, R, r) {
  const n = norm(axis), e = R + r;
  return shape((x, y, z) => {
    x -= c[0]; y -= c[1]; z -= c[2];
    const h = x * n[0] + y * n[1] + z * n[2], q = sqrt(max(0, x * x + y * y + z * z - h * h)) - R;
    return sqrt(q * q + h * h) - r;
  }, [c[0] - e, c[1] - e, c[2] - e, c[0] + e, c[1] + e, c[2] + e]);
}

/** a round tube along a smooth curve; points are [x, y, z, radius] */
export function tube(pts, n = 0) {
  const p = n ? curve(pts, n) : pts, m = p.length - 1;
  const A = new Float64Array(m * 9);
  let b = [INF, INF, INF, -INF, -INF, -INF];
  for (const q of p) for (let i = 0; i < 3; i++) { b[i] = min(b[i], q[i] - q[3]); b[i + 3] = max(b[i + 3], q[i] + q[3]); }
  for (let i = 0; i < m; i++) {
    const a = p[i], c = p[i + 1], d = [c[0] - a[0], c[1] - a[1], c[2] - a[2]], l = d[0] * d[0] + d[1] * d[1] + d[2] * d[2] || 1e-12;
    A.set([a[0], a[1], a[2], d[0], d[1], d[2], 1 / l, a[3], c[3] - a[3]], i * 9);
  }
  return shape((x, y, z) => {
    let best = INF;
    for (let i = 0, o = 0; i < m; i++, o += 9) {
      const px = x - A[o], py = y - A[o + 1], pz = z - A[o + 2];
      let t = (px * A[o + 3] + py * A[o + 4] + pz * A[o + 5]) * A[o + 6];
      t = t < 0 ? 0 : t > 1 ? 1 : t;
      const qx = px - A[o + 3] * t, qy = py - A[o + 4] * t, qz = pz - A[o + 5] * t;
      const d = sqrt(qx * qx + qy * qy + qz * qz) - A[o + 7] - A[o + 8] * t;
      if (d < best) best = d;
    }
    return best;
  }, b);
}

/**
 * A flat strand (hair, ribbon, strap) along a smooth curve. Points: [x, y, z, half width, half thickness].
 * out(p) = the direction its broad side faces. grooves: fine lines along it. Remembers where on the strand the nearest point lies (at()).
 */
export function strand(pts, out, { n = 14, grooves = 0, deep = 0.08, sharp = 2, tangentAt = null } = {}) {
  const p = curve(pts, n), m = p.length - 1;
  const T = p.map((_, i) => norm(sub(p[min(m, i + 1)], p[max(0, i - 1)])));
  const N = p.map((q, i) => { const o = typeof out === 'function' ? out(q, i / m) : out; return norm(sub(o, mul(T[i], dot(o, T[i])))); });
  const B = p.map((_, i) => cross(T[i], N[i]));
  const S = 24, A = new Float64Array(m * S);
  let b = [INF, INF, INF, -INF, -INF, -INF];
  for (const q of p) for (let i = 0; i < 3; i++) { const r = max(q[3], q[4]); b[i] = min(b[i], q[i] - r); b[i + 3] = max(b[i + 3], q[i] + r); }
  for (let i = 0; i < m; i++) {
    const a = p[i], c = p[i + 1], d = sub(c, a), l = dot(d, d) || 1e-12;
    A.set([a[0], a[1], a[2], d[0], d[1], d[2], 1 / l, a[3], c[3] - a[3], a[4], c[4] - a[4],
      ...N[i], ...sub(N[i + 1], N[i]), ...B[i], ...sub(B[i + 1], B[i])], i * S);
  }
  function near(x, y, z, res) {
    let best = INF;
    for (let i = 0, o = 0; i < m; i++, o += S) {
      const px = x - A[o], py = y - A[o + 1], pz = z - A[o + 2];
      let t = (px * A[o + 3] + py * A[o + 4] + pz * A[o + 5]) * A[o + 6];
      t = t < 0 ? 0 : t > 1 ? 1 : t;
      const qx = px - A[o + 3] * t, qy = py - A[o + 4] * t, qz = pz - A[o + 5] * t;
      const w = max(1e-4, A[o + 7] + A[o + 8] * t); let h = max(1e-4, A[o + 9] + A[o + 10] * t);
      const r2 = qx * qx + qy * qy + qz * qz, bound = sqrt(r2) - max(w, h);
      if (bound > best) continue;
      const nx = A[o + 11] + A[o + 14] * t, ny = A[o + 12] + A[o + 15] * t, nz = A[o + 13] + A[o + 16] * t;
      const bx = A[o + 17] + A[o + 20] * t, by = A[o + 18] + A[o + 21] * t, bz = A[o + 19] + A[o + 22] * t;
      const qn = qx * nx + qy * ny + qz * nz, qb = qx * bx + qy * by + qz * bz, along2 = max(0, r2 - qn * qn - qb * qb);
      if (grooves) h *= 1 - deep * (0.5 + 0.5 * cos(qb / w * PI * grooves)) * (qn > 0 ? 1 : 0);
      const e = min(w, h), u = qb / w, v = qn / h, s2 = along2 / (e * e);
      let d;
      if (sharp === 2) {
        const k0 = sqrt(u * u + v * v + s2);
        d = k0 < 1e-4 ? -e : k0 * (k0 - 1) / sqrt(u * u / (w * w) + v * v / (h * h) + s2 / (e * e));
      } else {
        const k = pow(pow(abs(u), sharp) + pow(abs(v), sharp), 1 / sharp), k0 = sqrt(k * k + s2);
        const kk = sqrt(u * u + v * v + s2) || 1e-4;
        d = k0 < 1e-4 ? -e : kk * (k0 - 1) / max(1e-6, sqrt(u * u / (w * w) + v * v / (h * h) + s2 / (e * e)));
      }
      if (d < best) { best = d; if (res) { res.t = (i + t) / m; res.u = u; res.i = i; res.dir = [A[o + 3], A[o + 4], A[o + 5]]; } }
    }
    return best;
  }
  const s = shape((x, y, z) => near(x, y, z, null), b);
  s.at = (x, y, z) => { const r = {}; r.d = near(x, y, z, r); return r; };
  s.flow = (x, y, z) => { const r = {}; near(x, y, z, r); return r.dir; };
  return s;
}

/**
 * A soft upright body through oval cross-sections: rows of [y, half depth (x), half width (z), centre x, squareness 0…1].
 * fold(angle, y) adds to the radius (pleats, creases); angle 0 = front (+x), 90° = camera side (-z).
 */
export function loft(rows, { fold = null, pad = 0, round = 0.012, cz = 0 } = {}) {
  const N = 96, y0 = rows[0][0], y1 = rows[rows.length - 1][0], span = y1 - y0;
  const cols = [1, 2, 3, 4].map(c => table(rows.map(r => [r[0], r[c] ?? 0])));
  const T = new Float64Array((N + 2) * 5);
  let bx = 0, bz = 0, c0 = INF, c1 = -INF;
  for (let i = 0; i <= N; i++) {
    const y = y0 + span * i / N, v = cols.map(c => c(y));
    T.set([max(1e-4, v[0]), max(1e-4, v[1]), v[2], 2 + v[3] * 3.5, 0], i * 5);
    bx = max(bx, v[0]); bz = max(bz, v[1]); c0 = min(c0, v[2] - v[0]); c1 = max(c1, v[2] + v[0]);
  }
  for (let i = 0; i <= N; i++) {
    const a = max(0, i - 1) * 5, c = min(N, i + 1) * 5, h = span * (c - a) / 5 / N;
    const s = max(abs(T[c] - T[a]), abs(T[c + 1] - T[a + 1]), abs(T[c + 2] - T[a + 2])) / h;
    T[i * 5 + 4] = 1 / sqrt(1 + min(9, s * s));
  }
  T.copyWithin((N + 1) * 5, N * 5, (N + 1) * 5);
  const f = (x, y, z) => {
    const yc = y < y0 ? y0 : y > y1 ? y1 : y, k = (yc - y0) / span * N, i = min(N - 1, k | 0), t = k - i, o = i * 5;
    const rx = T[o] + (T[o + 5] - T[o]) * t, rz = T[o + 1] + (T[o + 6] - T[o + 1]) * t, cx = T[o + 2] + (T[o + 7] - T[o + 2]) * t, e = T[o + 3] + (T[o + 8] - T[o + 3]) * t, slope = T[o + 4] + (T[o + 9] - T[o + 4]) * t;
    const px = x - cx, pz = z - cz, l = sqrt(px * px + pz * pz);
    let d;
    if (l < 1e-5) d = -min(rx, rz);
    else {
      const a = abs(px) / rx, b = abs(pz) / rz;
      const q = e < 2.02 ? sqrt(a * a + b * b) : pow(pow(a, e) + pow(b, e), 1 / e);
      d = (l - l / q);
      if (d < 0) d = max(d, -min(rx, rz));
      // an oval is nearer than the way straight out from its centre
      if (e < 2.02 && rx !== rz) { const g = sqrt(px * px / (rx * rx * rx * rx) + pz * pz / (rz * rz * rz * rz)); d = q * (q - 1) / g; }
      if (fold) d -= fold(atan2(-pz, px), yc);
      d *= slope;
    }
    const v = max(y0 - y, y - y1);
    return v < -round * 2 && d < v ? max(d, v) : smax(d, v, round);
  };
  return shape(f, [c0 - pad, y0, cz - bz - pad, c1 + pad, y1, cz + bz + pad]);
}

// ------------------------------------------------------------------ joining and cutting
export const smin = (a, b, k) => { if (k <= 0) return a < b ? a : b; const h = max(k - abs(a - b), 0) / k; return min(a, b) - h * h * k * 0.25; };
export const smax = (a, b, k) => { if (k <= 0) return a > b ? a : b; const h = max(k - abs(a - b), 0) / k; return max(a, b) + h * h * k * 0.25; };

/** melts shapes together; k = how softly */
export function join(k, ...list) {
  const s = list.flat().filter(Boolean), n = s.length;
  if (n === 1) return s[0];
  const F = s.map(q => q.f), B = s.map(q => q.b), all = grow(unite(B), k * 0.3);
  const f = (x, y, z) => {
    const far = away(all, x, y, z);
    if (far > 0.25) return far;
    let d = INF;
    for (let i = 0; i < n; i++) {
      if (d < INF && away(B[i], x, y, z) >= d + k) continue;
      const e = F[i](x, y, z);
      d = d === INF ? e : smin(d, e, k);
    }
    return d;
  };
  const r = shape(f, all);
  r.parts = s;
  /** the part nearest to a point */
  r.which = (x, y, z) => { let best = INF, at = 0; for (let i = 0; i < n; i++) { if (away(B[i], x, y, z) > best) continue; const e = F[i](x, y, z); if (e < best) { best = e; at = i; } } return at; };
  return r;
}
/** joins b to a with its own softness */
export const plus = (a, k, ...more) => more.flat().filter(Boolean).reduce((x, y) => join(k, x, y), a);
/** cuts b out of a */
export const minus = (a, b, k = 0.01) => shape((x, y, z) => { const d = a.f(x, y, z); return away(b.b, x, y, z) > k - min(d, 0) + k ? d : smax(d, -b.f(x, y, z), k); }, a.b);
/** only what lies in both */
export const common = (a, b, k = 0.01) => shape((x, y, z) => smax(a.f(x, y, z), b.f(x, y, z), k), [max(a.b[0], b.b[0]), max(a.b[1], b.b[1]), max(a.b[2], b.b[2]), min(a.b[3], b.b[3]), min(a.b[4], b.b[4]), min(a.b[5], b.b[5])]);
export const swell = (a, r) => shape((x, y, z) => a.f(x, y, z) - r, grow(a.b, r));
export const bump = (a, g, pad = 0.01) => shape((x, y, z) => { const d = a.f(x, y, z); return abs(d) > 0.12 ? d : d - g(x, y, z, d); }, grow(a.b, pad));

const everywhere = [-9, -9, -9, 9, 9, 9];
/** a region: everything with g(x, y, z) < 0 */
export const where = (g, b = everywhere) => shape(g, b);
export const both = (...r) => where((x, y, z) => { let d = -INF; for (const q of r) d = max(d, q.f(x, y, z)); return d; });
export const either = (...r) => where((x, y, z) => { let d = INF; for (const q of r) d = min(d, q.f(x, y, z)); return d; });
export const not = r => where((x, y, z) => -r.f(x, y, z));
/** a slab: |distance from the plane through c with normal n| < half */
export const slab = (c, n, half) => { n = norm(n); const o = dot(c, n); return where((x, y, z) => abs(x * n[0] + y * n[1] + z * n[2] - o) - half); };
export const below = (y0, tilt = 0, side = 0) => where((x, y, z) => y - y0 - x * tilt - z * side);
export const above = (y0, tilt = 0, side = 0) => where((x, y, z) => y0 + x * tilt + z * side - y);
export const front = (x0 = 0) => where((x) => x0 - x);
export const back = (x0 = 0) => where((x) => x - x0);

/** an outline seen from the front (points [z, y], z positive = far side), as deep as you like */
export function outline(points, n = 0, closed = true) {
  let p = points;
  if (n) { const q = closed ? [points[points.length - 1], ...points, points[0], points[1]] : points; const c = curve(q, n * (q.length - 1)); p = closed ? c.slice(n, n * (points.length + 1)) : c; }
  const m = p.length;
  return where((x, y, z) => {
    let d = INF, s = 1;
    for (let i = 0, j = m - 1; i < m; j = i, i++) {
      const ex = p[j][0] - p[i][0], ey = p[j][1] - p[i][1], wx = z - p[i][0], wy = y - p[i][1];
      const t = clamp((wx * ex + wy * ey) / (ex * ex + ey * ey || 1e-12)), bx = wx - ex * t, by = wy - ey * t;
      d = min(d, bx * bx + by * by);
      const c1 = y >= p[i][1], c2 = y < p[j][1], c3 = ex * wy > ey * wx;
      if ((c1 && c2 && c3) || (!c1 && !c2 && !c3)) s = -s;
    }
    return s * sqrt(d);
  });
}

/** a layer of cloth lying on a shape: from `lift` above its surface, `thick` thick, only inside the region */
export function wear(base, lift, thick, region, round = 0.006, b = null) {
  const mid = lift + thick / 2, half = thick / 2;
  return shape((x, y, z) => {
    const d = abs(base.f(x, y, z) - mid) - half;
    if (d > 0.1) return d;
    return smax(d, region.f(x, y, z), round);
  }, b ?? grow(base.b, lift + thick));
}

// ------------------------------------------------------------------ placing
/** rotation by Unity-style angles (degrees): first about z, then x, then y */
export function turn(rx, ry, rz) {
  const a = rx * deg, b = ry * deg, c = rz * deg, ca = cos(a), sa = sin(a), cb = cos(b), sb = sin(b), cc = cos(c), sc = sin(c);
  // R = Ry * Rx * Rz (left-handed, as Unity does it)
  return [
    cb * cc + sb * sa * sc, -cb * sc + sb * sa * cc, sb * ca,
    ca * sc, ca * cc, -sa,
    -sb * cc + cb * sa * sc, sb * sc + cb * sa * cc, cb * ca];
}
export const apply = (R, p) => [R[0] * p[0] + R[1] * p[1] + R[2] * p[2], R[3] * p[0] + R[4] * p[1] + R[5] * p[2], R[6] * p[0] + R[7] * p[1] + R[8] * p[2]];
export const unapply = (R, p) => [R[0] * p[0] + R[3] * p[1] + R[6] * p[2], R[1] * p[0] + R[4] * p[1] + R[7] * p[2], R[2] * p[0] + R[5] * p[1] + R[8] * p[2]];

/** a shape built round the origin, put somewhere else */
export function put(a, at, R = null, k = 1) {
  const [ox, oy, oz] = at, i = 1 / k;
  const c = [];
  for (let j = 0; j < 8; j++) { let p = [a.b[j & 1 ? 3 : 0] * k, a.b[j & 2 ? 4 : 1] * k, a.b[j & 4 ? 5 : 2] * k]; if (R) p = apply(R, p); c.push([p[0] + ox, p[1] + oy, p[2] + oz, p[0] + ox, p[1] + oy, p[2] + oz]); }
  const f = a.f;
  const s = shape(R ? (x, y, z) => { x -= ox; y -= oy; z -= oz; return k * f((R[0] * x + R[3] * y + R[6] * z) * i, (R[1] * x + R[4] * y + R[7] * z) * i, (R[2] * x + R[5] * y + R[8] * z) * i); }
    : (x, y, z) => k * f((x - ox) * i, (y - oy) * i, (z - oz) * i), unite(c));
  if (a.flow) s.flow = (x, y, z) => { let p = [x - ox, y - oy, z - oz]; if (R) p = unapply(R, p); const d = a.flow(p[0] * i, p[1] * i, p[2] * i); return R ? apply(R, d) : d; };
  return s;
}
/** the same on the other side of the body */
export const mirror = a => {
  const s = shape((x, y, z) => a.f(x, y, -z), [a.b[0], a.b[1], -a.b[5], a.b[3], a.b[4], -a.b[2]]);
  if (a.flow) s.flow = (x, y, z) => { const d = a.flow(x, y, -z); return [d[0], d[1], -d[2]]; };
  return s;
};
export const pair = a => [a, mirror(a)];

/** where a ray from c in direction d leaves the shape */
export function leave(a, c, d, far = 1.2) {
  let t = far;
  for (let i = 0; i < 90; i++) { const e = a.f(c[0] + d[0] * t, c[1] + d[1] * t, c[2] + d[2] * t); if (e < 5e-4) break; t -= max(e * 0.9, 4e-4); if (t < 0) return 0; }
  return t;
}
export function slope(f, x, y, z, e = 0.002) {
  return norm([f(x + e, y, z) - f(x - e, y, z), f(x, y + e, z) - f(x, y - e, z), f(x, y, z + e) - f(x, y, z - e)]);
}

// ------------------------------------------------------------------ colours
export const hex = h => { h = h.replace('#', ''); return [0, 2, 4].map(i => parseInt(h.substr(i, 2), 16) / 255); };
export const linear = c => c.map(v => v <= 0.04045 ? v / 12.92 : pow((v + 0.055) / 1.055, 2.4));
