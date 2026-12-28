// A small renderer to look at figures without starting Unity. The light is that of the game (sun from the front right, sky, ground);
// the materials are written like the ones in Figure.shader, so what looks good here looks the same there.
import { spawnSync } from 'node:child_process';
import { MATS } from './work.mjs';
import { linear, hex, norm } from './sdf.mjs';
const { sqrt, min, max, abs, floor, ceil, pow, exp, sin, cos, PI } = Math;
const sat = x => x < 0 ? 0 : x > 1 ? 1 : x;

export const LIGHTS = {
  day: { sun: linear(hex('#FFF1E2')), sky: linear(hex('#A9A6C8')), side: linear(hex('#B3A7B8')), low: linear(hex('#A58E92')), rim: linear(hex('#FFE9DC')), top: '#EADFD8', bottom: '#C9B7B4', ground: '#C9B2AC' },
  night: { sun: linear(hex('#FFDAB4')), sky: linear(hex('#8174AC')), side: linear(hex('#7D6E9C')), low: linear(hex('#6B5B7C')), rim: linear(hex('#C9A9D8')), top: '#4B3D63', bottom: '#6E5470', ground: '#5A4660' },
};
const SUN = norm([0.384, 0.743, -0.548]);
const S2L = new Float32Array(256).map((_, i) => linear([i / 255])[0]);

let face = null, weave = null;
export function loadImage(path, w, h) {
  const r = spawnSync('ffmpeg', ['-v', 'error', '-i', path, '-vf', `scale=${w}:${h}`, '-f', 'rawvideo', '-pix_fmt', 'rgba', '-'], { maxBuffer: 1 << 28 });
  if (r.status) throw new Error(String(r.stderr));
  return { w, h, d: r.stdout };
}
export function useFaces(img) { face = img; }
export function useWeave(img) { weave = img; }

function tap(img, u, v, out, x0 = 0, x1 = img.w, y0 = 0, y1 = img.h) {
  u = min(max(u * img.w - 0.5, x0), x1 - 1.001); v = min(max(v * img.h - 0.5, y0), y1 - 1.001);
  const i = floor(u), j = floor(v), a = u - i, b = v - j, o = (j * img.w + i) * 4, d = img.d;
  const w00 = (1 - a) * (1 - b), w10 = a * (1 - b), w01 = (1 - a) * b, w11 = a * b, r = img.w * 4;
  const a00 = d[o + 3] * w00, a10 = d[o + 7] * w10, a01 = d[o + r + 3] * w01, a11 = d[o + r + 7] * w11, s = a00 + a10 + a01 + a11;
  out[3] = s / 255;
  for (let k = 0; k < 3; k++) out[k] = s < 0.5 ? 0 : (S2L[d[o + k]] * a00 + S2L[d[o + 4 + k]] * a10 + S2L[d[o + r + k]] * a01 + S2L[d[o + r + 4 + k]] * a11) / s;
}
function tile(img, cx, cy, u, v, out) {     // one of 4 x 2 repeating patterns, raw values
  const w = img.w / 4, h = img.h / 2; u = (u - floor(u)) * w; v = (v - floor(v)) * h;
  const i = floor(u) % w, j = floor(v) % h, a = u - floor(u), b = v - floor(v), i1 = (i + 1) % w, j1 = (j + 1) % h;
  const at = (x, y) => ((cy * h + y) * img.w + cx * w + x) * 4, d = img.d, A = at(i, j), B = at(i1, j), C = at(i, j1), D = at(i1, j1);
  for (let k = 0; k < 4; k++) out[k] = (d[A + k] * (1 - a) * (1 - b) + d[B + k] * a * (1 - b) + d[C + k] * (1 - a) * b + d[D + k] * a * b) / 255;
}

/**
 * shots: [{ meshes, yaw, pitch, focus, scale (pixels per metre), x, y (where the focus lies), cell: which face }]
 */
export function picture(shots, W, H, { ss = 2, light = 'day', ground = true, out } = {}) {
  const Lt = LIGHTS[light], w = W * ss, h = H * ss, col = new Float32Array(w * h * 3), Z = new Float32Array(w * h).fill(1e9);
  const top = linear(hex(Lt.top)), bot = linear(hex(Lt.bottom));
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) for (let k = 0; k < 3; k++) col[(y * w + x) * 3 + k] = top[k] + (bot[k] - top[k]) * (y / h);

  for (const s of shots) {
    const yaw = (s.yaw ?? 0) * PI / 180, pitch = (s.pitch ?? 6) * PI / 180, cy = cos(yaw), sy = sin(yaw), cp = cos(pitch), sp = sin(pitch), F = s.focus ?? [0, 1, 0], D = s.far ?? 14, sc = s.scale * ss, X0 = s.x * ss, Y0 = s.y * ss;
    const spin = (x, y, z) => [x * cy + z * sy, y, -x * sy + z * cy], fo = spin(...F);
    const eye = [fo[0], fo[1] + sp * D, fo[2] - cp * D];
    const list = s.meshes.map(m => {
      const n = m.pos.length / 3, w3 = new Float32Array(n * 3), wn = new Float32Array(n * 3), wt = new Float32Array(n * 3), sx = new Float32Array(n), syy = new Float32Array(n), iz = new Float32Array(n);
      for (let i = 0; i < n; i++) {
        const o = i * 3;
        w3[o] = m.pos[o] * cy + m.pos[o + 2] * sy; w3[o + 1] = m.pos[o + 1]; w3[o + 2] = -m.pos[o] * sy + m.pos[o + 2] * cy;
        wn[o] = m.nor[o] * cy + m.nor[o + 2] * sy; wn[o + 1] = m.nor[o + 1]; wn[o + 2] = -m.nor[o] * sy + m.nor[o + 2] * cy;
        wt[o] = m.tan[o] * cy + m.tan[o + 2] * sy; wt[o + 1] = m.tan[o + 1]; wt[o + 2] = -m.tan[o] * sy + m.tan[o + 2] * cy;
        const px = w3[o] - fo[0], py = w3[o + 1] - fo[1], pz = w3[o + 2] - fo[2], up = py * cp + pz * sp, dep = D - py * sp + pz * cp;
        sx[i] = X0 + px * D / dep * sc; syy[i] = Y0 - up * D / dep * sc; iz[i] = 1 / dep;
      }
      return { m, w3, wn, wt, sx, sy: syy, iz };
    });

    // ------------------------------------------------ shadows
    const SM = 1024, sm = new Float32Array(SM * SM).fill(1e9), ux = norm([SUN[2], 0, -SUN[0]]), vx = [SUN[1] * ux[2] - SUN[2] * ux[1], SUN[2] * ux[0] - SUN[0] * ux[2], SUN[0] * ux[1] - SUN[1] * ux[0]];
    const span = s.reach ?? 1.5, mid = spin(0, 1, 0), toS = (x, y, z) => { x -= mid[0]; y -= mid[1]; z -= mid[2]; return [(x * ux[0] + y * ux[1] + z * ux[2]) / span * SM / 2 + SM / 2, (x * vx[0] + y * vx[1] + z * vx[2]) / span * SM / 2 + SM / 2, -(x * SUN[0] + y * SUN[1] + z * SUN[2])]; };
    for (const { m, w3 } of list) {
      if (m.sheer) continue;
      const q = new Float32Array(w3.length); for (let i = 0; i < q.length; i += 3) q.set(toS(w3[i], w3[i + 1], w3[i + 2]), i);
      for (let i = 0; i < m.tri.length; i += 3) fill(q, m.tri[i] * 3, m.tri[i + 1] * 3, m.tri[i + 2] * 3, SM, sm);
    }
    const shadowAt = (x, y, z, nx, ny, nz) => {
      const [u, v, d] = toS(x + nx * 0.012, y + ny * 0.012, z + nz * 0.012); let q = 0;
      for (let j = -1; j <= 1; j++) for (let i = -1; i <= 1; i++) { const a = floor(u + i * 1.6), b = floor(v + j * 1.6); if (a < 0 || b < 0 || a >= SM || b >= SM || sm[b * SM + a] > d - 0.006) q++; }
      return 1 - 0.55 * (1 - q / 9);
    };

    const px = new Float64Array(24), rgb = [0, 0, 0, 0];
    const paint = (o, m, a, b, c, l0, l1, l2, back) => {
      const mat = m.m.mat[a], M = m.m;
      const I = (A, k, n) => A[a * n + k] * l0 + A[b * n + k] * l1 + A[c * n + k] * l2;
      let nx = I(m.wn, 0, 3), ny = I(m.wn, 1, 3), nz = I(m.wn, 2, 3); let l = sqrt(nx * nx + ny * ny + nz * nz) || 1; if (back) l = -l; nx /= l; ny /= l; nz /= l;
      const x = I(m.w3, 0, 3), y = I(m.w3, 1, 3), z = I(m.w3, 2, 3);
      let r = I(M.col, 0, 3), g = I(M.col, 1, 3), bl = I(M.col, 2, 3), ao = I(M.ao, 0, 1), al = I(M.alpha, 0, 1);
      const u = I(M.uv, 0, 2), v = I(M.uv, 1, 2), am = I(M.amount, 0, 1);
      surfaceColor(Lt, mat, x, y, z, nx, ny, nz, I(m.wt, 0, 3), I(m.wt, 1, 3), I(m.wt, 2, 3), r, g, bl, ao, al, u, v, am, eye, M.sheer ? 1 : shadowAt(x, y, z, nx, ny, nz), s.cell ?? 0, rgb);
      const q = rgb[3]; for (let k = 0; k < 3; k++) col[o * 3 + k] = col[o * 3 + k] * (1 - q) + rgb[k] * q;
    };
    // ------------------------------------------------ the floor with its shadow
    if (ground && s.floor !== false) {
      const gc = linear(hex(Lt.ground)), hw = (s.width ?? 2.4) * sc / 2;
      for (let yy = max(0, floor(Y0 - 0.5 * h)); yy < h; yy++) for (let xx = max(0, floor(X0 - hw)); xx < min(w, X0 + hw); xx++) {
        // the point of the floor behind this pixel
        const a = (xx + 0.5 - X0) / sc / D, b = -(yy + 0.5 - Y0) / sc / D, dx = a, dy = b * cp - sp, dz = b * sp + cp;
        if (dy >= -1e-4) continue;
        const t = -eye[1] / dy, X = eye[0] + dx * t, zz = eye[2] + dz * t, dep = t;
        const o = yy * w + xx; if (Z[o] < dep) continue;
        const e = max(abs(X - fo[0]) / ((s.width ?? 2.4) / 2), abs(zz - fo[2]) / 1.4), fade = sat((1 - e) * 3);
        if (fade <= 0) continue;
        const k = shadowAt(X, 0.001, zz, 0, 1, 0), kk = 0.62 + 0.38 * k;
        for (let c = 0; c < 3; c++) col[o * 3 + c] += (gc[c] * kk * 1.02 - col[o * 3 + c]) * fade;
        Z[o] = dep;
      }
    }
    for (const pass of [false, true]) for (const m of list) {
      if (!!m.m.sheer !== pass) continue;
      const T = m.m.tri, order = pass ? sorted(m) : null;
      for (let q = 0; q < T.length; q += 3) {
        const i = order ? order[q / 3] * 3 : q, a = T[i], b = T[i + 1], c = T[i + 2];
        const ax = m.sx[a], ay = m.sy[a], bx = m.sx[b], by = m.sy[b], cx = m.sx[c], cyy = m.sy[c], area = (bx - ax) * (cyy - ay) - (by - ay) * (cx - ax);
        if (abs(area) < 1e-9) continue;
        const back = area < 0;      // seen from inside
        if (back && !pass && !m.m.lining) continue;
        const x0 = max(0, ceil(min(ax, bx, cx) - 0.5)), x1 = min(w - 1, floor(max(ax, bx, cx) - 0.5)), y0 = max(0, ceil(min(ay, by, cyy) - 0.5)), y1 = min(h - 1, floor(max(ay, by, cyy) - 0.5));
        for (let yy = y0; yy <= y1; yy++) for (let xx = x0; xx <= x1; xx++) {
          const qx = xx + 0.5, qy = yy + 0.5;
          let l1 = ((qx - ax) * (cyy - ay) - (qy - ay) * (cx - ax)) / area, l2 = ((bx - ax) * (qy - ay) - (by - ay) * (qx - ax)) / area, l0 = 1 - l1 - l2;
          if (l0 < -1e-6 || l1 < -1e-6 || l2 < -1e-6) continue;
          const dep = 1 / (l0 * m.iz[a] + l1 * m.iz[b] + l2 * m.iz[c]), o = yy * w + xx;
          if (dep >= Z[o]) continue;
          if (!pass) Z[o] = dep;
          paint(o, m, a, b, c, l0, l1, l2, back);
        }
      }
    }
  }
  // ------------------------------------------------ to a file
  const buf = Buffer.alloc(W * H * 3);
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) for (let k = 0; k < 3; k++) {
    let s = 0; for (let j = 0; j < ss; j++) for (let i = 0; i < ss; i++) { const c = max(0, col[((y * ss + j) * w + x * ss + i) * 3 + k]); s += c <= 0.0031308 ? c * 12.92 : 1.055 * pow(min(c, 1), 1 / 2.4) - 0.055; }
    buf[(y * W + x) * 3 + k] = min(255, s / ss / ss * 255 + 0.5);
  }
  const r = spawnSync('ffmpeg', ['-v', 'error', '-y', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', `${W}x${H}`, '-i', '-', '-q:v', '2', out], { input: buf, maxBuffer: 1 << 28 });
  if (r.status) throw new Error(String(r.stderr));
}

function sorted(m) {
  const T = m.m.tri, n = T.length / 3, d = new Float32Array(n), o = Array.from({ length: n }, (_, i) => i);
  for (let i = 0; i < n; i++) d[i] = m.iz[T[i * 3]] + m.iz[T[i * 3 + 1]] + m.iz[T[i * 3 + 2]];
  return o.sort((a, b) => d[a] - d[b]);
}
function fill(q, a, b, c, S, Z) {
  const ax = q[a], ay = q[a + 1], bx = q[b], by = q[b + 1], cx = q[c], cy = q[c + 1], area = (bx - ax) * (cy - ay) - (by - ay) * (cx - ax);
  if (abs(area) < 1e-9) return;
  const x0 = max(0, ceil(min(ax, bx, cx) - 0.5)), x1 = min(S - 1, floor(max(ax, bx, cx) - 0.5)), y0 = max(0, ceil(min(ay, by, cy) - 0.5)), y1 = min(S - 1, floor(max(ay, by, cy) - 0.5));
  for (let y = y0; y <= y1; y++) for (let x = x0; x <= x1; x++) {
    const l1 = ((x + 0.5 - ax) * (cy - ay) - (y + 0.5 - ay) * (cx - ax)) / area, l2 = ((bx - ax) * (y + 0.5 - ay) - (by - ay) * (x + 0.5 - ax)) / area, l0 = 1 - l1 - l2;
    if (l0 < 0 || l1 < 0 || l2 < 0) continue;
    const d = q[a + 2] * l0 + q[b + 2] * l1 + q[c + 2] * l2; if (d < Z[y * S + x]) Z[y * S + x] = d;
  }
}

// ------------------------------------------------------------------ materials (the same as in Figure.shader)
const tx = [0, 0, 0, 0];
const lin = v => v <= 0.04045 ? v / 12.92 : pow((v + 0.055) / 1.055, 2.4);
function surfaceColor(Lt, mat, x, y, z, nx, ny, nz, tX, tY, tZ, r, g, b, ao, al, u, v, am, eye, sh, cell, out) {
  let R = lin(r), G = lin(g), B = lin(b);
  let vx = eye[0] - x, vy = eye[1] - y, vz = eye[2] - z; const vl = sqrt(vx * vx + vy * vy + vz * vz); vx /= vl; vy /= vl; vz /= vl;

  // woven patterns lift and shade the surface a little
  let carve = 1, shine = 0;
  if (weave && (mat === MATS.knit || mat === MATS.lace || mat === MATS.denim || mat === MATS.suit)) {
    const c = mat === MATS.knit ? 0 : mat === MATS.lace ? 1 : mat === MATS.denim ? 2 : 3;
    tile(weave, c, 0, u, v, tx);
    // red = height, green = colour of the thread, blue/alpha = slope
    const hgt = tx[0], ink = tx[1], du = (tx[2] - 0.5) * 2, dv = (0.5 - tx[3]) * 2;
    // the pattern lies along the tangent (v) and across it (u)
    const bx = ny * tZ - nz * tY, by = nz * tX - nx * tZ, bz = nx * tY - ny * tX, k = (mat === MATS.knit ? 0.9 : mat === MATS.lace ? 0.55 * (0.4 + 0.6 * am) : 0.25);
    nx -= (bx * du + tX * dv) * k; ny -= (by * du + tY * dv) * k; nz -= (bz * du + tZ * dv) * k;
    const l = sqrt(nx * nx + ny * ny + nz * nz); nx /= l; ny /= l; nz /= l;
    if (mat === MATS.knit) carve = 0.55 + 0.52 * hgt;
    else if (mat === MATS.lace) { carve = 0.90 + 0.13 * hgt; shine = hgt * am; const w = ink * 0.16; R += (1 - R) * w; G += (1 - G) * w * (0.35 + 0.65 * G); B += (1 - B) * w * (0.35 + 0.65 * B); }
    else if (mat === MATS.denim) { const w = 0.8 + 0.42 * ink; R *= w; G *= w; B *= w; }
    else { const w = ink * 0.55 * am; R += (0.36 - R) * w; G += (0.30 - G) * w; B += (0.26 - B) * w; }
  }
  const ndl = nx * SUN[0] + ny * SUN[1] + nz * SUN[2], ndv = max(0, nx * vx + ny * vy + nz * vz);
  let hx = SUN[0] + vx, hy = SUN[1] + vy, hz = SUN[2] + vz; const hl = sqrt(hx * hx + hy * hy + hz * hz); hx /= hl; hy /= hl; hz /= hl;
  const ndh = max(0, nx * hx + ny * hy + nz * hz), e = 1 - ndv;
  const up = ny > 0 ? ny : 0, dn = ny < 0 ? -ny : 0;
  const amb = k => Lt.side[k] + (Lt.sky[k] - Lt.side[k]) * up + (Lt.low[k] - Lt.side[k]) * dn;
  const S = Lt.sun; let r0, g0, b0; out[3] = 1;
  ao = pow(ao, 1.15);
  const rim = pow(e, 4) * (0.35 + 0.65 * sat(ny * 0.6 + 0.5)) * (0.4 + 0.6 * ao);

  if (mat === MATS.skin || mat === MATS.face) {
    let ink = 0;
    if (mat === MATS.face && face && u > 0 && u < 1 && v > 0 && v < 1) {
      const cw = face.w / 4, ch = face.h / 4, ci = cell % 4, cj = floor(cell / 4);
      tap(face, (ci + u) / 4, (cj + 1 - v) / 4, tx, ci * cw, (ci + 1) * cw, cj * ch, (cj + 1) * ch);
      ink = tx[3] * am; R += (tx[0] - R) * ink; G += (tx[1] - G) * ink; B += (tx[2] - B) * ink;
    }
    const t = sat(ndl * 0.6 + 0.4), s = sh, k = pow(t, 1.15) * s;
    const kr = pow(k, 0.82), kg = pow(k, 1.06), kb = pow(k, 1.14), a = ao, ar = pow(a, 0.62), ag = pow(a, 0.95), ab = a;
    r0 = R * (amb(0) * ar * 1.08 + S[0] * kr * (0.55 + 0.45 * ar)); g0 = G * (amb(1) * ag * 1.04 + S[1] * kg * (0.5 + 0.5 * ag)); b0 = B * (amb(2) * ab + S[2] * kb * (0.5 + 0.5 * ab));
    const sp = (pow(ndh, 26) * 0.07 * sh + pow(e, 4) * 0.05) * (1 - ink);
    r0 += sp * S[0]; g0 += sp * S[1]; b0 += sp * S[2];
    r0 += R * rim * 0.4 * Lt.rim[0]; g0 += G * rim * 0.3 * Lt.rim[1]; b0 += B * rim * 0.3 * Lt.rim[2];
  } else if (mat === MATS.hair) {
    const s1 = (q, p) => { let ax = tX + nx * q, ay = tY + ny * q, az = tZ + nz * q; const l = sqrt(ax * ax + ay * ay + az * az) || 1; const th = (ax * hx + ay * hy + az * hz) / l; return pow(max(0, 1 - th * th), p); };
    const d = sat(ndl * 0.66 + 0.34), s = sh, vis = sat(ndl * 1.3 + 0.35) * s * (0.25 + 0.75 * ao);
    const a = s1(0.06, 34), c = s1(-0.10, 9);
    r0 = R * (amb(0) * ao * 1.15 + S[0] * d * s * ao); g0 = G * (amb(1) * ao * 1.15 + S[1] * d * s * ao); b0 = B * (amb(2) * ao * 1.15 + S[2] * d * s * ao);
    r0 += S[0] * vis * (a * am * 0.20 + c * (R * 1.7 + 0.010)); g0 += S[1] * vis * (a * am * 0.175 + c * (G * 1.7 + 0.008)); b0 += S[2] * vis * (a * am * 0.18 + c * (B * 1.7 + 0.009));
    const q = rim * 0.30; r0 += q * Lt.rim[0] * (R + 0.16); g0 += q * Lt.rim[1] * (G + 0.14); b0 += q * Lt.rim[2] * (B + 0.17);
  } else if (mat === MATS.gold) {
    const ry = 2 * (nx * vx + ny * vy + nz * vz) * ny - vy, sky = 0.35 + 0.9 * sat(ry * 0.9 + 0.35), sp = pow(ndh, 40) * 1.6 * sh + pow(ndh, 8) * 0.35 * sh;
    r0 = R * (sky * 0.75 * ao + sp + 0.3 * sat(ndl) * sh); g0 = G * (sky * 0.72 * ao + sp + 0.3 * sat(ndl) * sh); b0 = B * (sky * 0.7 * ao + sp + 0.3 * sat(ndl) * sh);
  } else if (mat === MATS.tulle || mat === MATS.glass) {
    const soft = 1 - ndv; out[3] = mat === MATS.tulle ? sat(al * (0.5 + 1.5 * soft * soft)) : sat(al * (0.35 + 1.6 * soft * soft) + pow(ndh, 60) * 0.8);
    const k = 0.62 + 0.36 * abs(ndl); r0 = R * (amb(0) * 1.05 + S[0] * k); g0 = G * (amb(1) * 1.05 + S[1] * k); b0 = B * (amb(2) * 1.05 + S[2] * k);
  } else {
    const soft = mat === MATS.cloth || mat === MATS.knit || mat === MATS.suit || mat === MATS.denim || mat === MATS.petal, w = soft ? 0.24 : 0.12;
    const d = sat(ndl * (1 - w) + w) * sh;
    R *= carve; G *= carve; B *= carve;
    r0 = R * (amb(0) * ao + S[0] * d * (0.45 + 0.55 * ao)); g0 = G * (amb(1) * ao + S[1] * d * (0.45 + 0.55 * ao)); b0 = B * (amb(2) * ao + S[2] * d * (0.45 + 0.55 * ao));
    if (soft) { const f = pow(e, 2.6) * 0.55; r0 += (R * 0.8 + 0.015) * f * (amb(0) + 0.5 * S[0] * d); g0 += (G * 0.8 + 0.015) * f * (amb(1) + 0.5 * S[1] * d); b0 += (B * 0.8 + 0.015) * f * (amb(2) + 0.5 * S[2] * d); }
    let sp = 0;
    if (mat === MATS.silk) sp = pow(ndh, 14) * 0.30 * am + pow(ndh, 60) * 0.25 * am + pow(e, 3) * 0.12;
    else if (mat === MATS.leather || mat === MATS.plain) sp = pow(ndh, 10 + 70 * am) * 0.5 * am + pow(e, 4) * 0.25 * am;
    else if (mat === MATS.lace) sp = pow(ndh, 24) * 0.22 * shine + pow(e, 3) * 0.1;
    else if (mat === MATS.pearl) sp = pow(ndh, 50) * 0.8 + pow(e, 2) * 0.35;
    sp *= 0.3 + 0.7 * sh;
    r0 += sp * S[0]; g0 += sp * S[1]; b0 += sp * S[2];
    const q = rim * 0.28; r0 += q * Lt.rim[0] * (R + 0.10); g0 += q * Lt.rim[1] * (G + 0.10); b0 += q * Lt.rim[2] * (B + 0.10);
  }
  const roll = c => c < 0.7 ? c : 0.7 + 0.3 * (1 - exp(-(c - 0.7) / 0.3));
  out[0] = roll(r0); out[1] = roll(g0); out[2] = roll(b0);
}
