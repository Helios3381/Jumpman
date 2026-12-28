// Woven surfaces, 4 x 2 repeating tiles of 256 pixels: red = height, green = colour of the thread, blue / alpha = slope across / along.
// 0 knit, 1 lace, 2 denim with fine stripes, 3 pinstripe suiting, 4 canvas, 5 beads, 6 brocade, 7 ribbed
import { spawnSync } from 'node:child_process';
const { sqrt, min, max, abs, sin, cos, PI, exp, floor, atan2, hypot } = Math, N = 256;
const sm = (a, b, x) => { const t = min(1, max(0, (x - a) / (b - a))); return t * t * (3 - 2 * t); };
const wrap = d => d - Math.round(d);
const petals = (x, y, n, r, turn, w = 0.42) => { let h = 0; for (let k = 0; k < n; k++) { const a = turn + k * 2 * PI / n, c = cos(a), s = sin(a), u = (x * c + y * s) / r, v = (-x * s + y * c) / r, q = hypot((u - 0.56) / 0.44, v / w); h = max(h, sm(1, 0.72, q) * (0.72 + 0.28 * sm(0, 0.12, abs(v)))); } return max(h, sm(0.2, 0.13, hypot(x, y) / r)); };
const leaf = (x, y, cx, cy, a, l) => { x = wrap(x - cx); y = wrap(y - cy); const u = (x * cos(a) + y * sin(a)) / l, v = (-x * sin(a) + y * cos(a)) / l; return sm(1, 0.7, hypot(u, v / 0.36)) * (0.7 + 0.3 * sm(0, 0.1, abs(v))); };
const T = [
  (u, v) => { const cu = u * 2, x = (cu - floor(cu)) * 2 - 1, f = v * 2 + 0.62 * abs(x), t = abs((f - floor(f)) * 2 - 1); const h = sqrt(max(0, 1 - t * t)) * (1 - 0.8 * abs(x) ** 7) * (1 - 0.55 * exp(-((x / 0.13) ** 2))); return [h, 0]; },
  (u, v) => {
    let h = 0; for (const [cx, cy, n, r, a] of [[0.28, 0.3, 5, 0.23, 0.3], [0.78, 0.76, 5, 0.20, 0.9], [0.80, 0.24, 6, 0.115, 0], [0.26, 0.80, 6, 0.10, 0.4]]) h = max(h, petals(wrap(u - cx), wrap(v - cy), n, r, a));
    for (const [x, y, a, l] of [[0.55, 0.42, 0.7, 0.105], [0.56, 0.12, -0.6, 0.095], [0.03, 0.55, 1.5, 0.10], [0.50, 0.66, -0.4, 0.10], [0.52, 0.92, 0.8, 0.09], [0.02, 0.05, 0.1, 0.085], [0.98, 0.50, -0.9, 0.08], [0.33, 0.58, 0.5, 0.085]]) h = max(h, 0.86 * leaf(u, v, x, y, a, l));
    const net = 0.07 * (sm(0.75, 1, abs(sin((u + v) * PI * 12))) + sm(0.75, 1, abs(sin((u - v) * PI * 12)))); return [max(h, net * (1 - h)), h];
  },
  (u, v) => { const l = exp(-(((u - 0.5) / 0.055) ** 2)), tw = 0.5 + 0.5 * sin((u * 6 + v * 6) * 2 * PI); return [0.5 + 0.10 * tw, 0.42 + 0.42 * l + 0.10 * tw]; },
  (u, v) => { const l = exp(-(((u - 0.5) / 0.05) ** 2)) * (0.72 + 0.28 * sin(v * 2 * PI * 8)), tw = 0.5 + 0.5 * sin((u * 7 + v * 7) * 2 * PI); return [0.5 + 0.05 * tw, l]; },
  (u, v) => { const a = sin(u * 2 * PI * 8), b = sin(v * 2 * PI * 8), k = (floor(u * 16) + floor(v * 16)) & 1; return [0.5 + 0.4 * (k ? abs(a) : abs(b)), 0]; },
  (u, v) => { let h = 0; for (let j = -1; j <= 4; j++) for (let i = -1; i <= 4; i++) { const cx = (i + (j & 1) * 0.5) / 4, cy = j / 4, d = hypot(u - cx, v - cy) / 0.115; h = max(h, sqrt(max(0, 1 - d * d))); } return [h, h > 0 ? 1 : 0]; },
  (u, v) => { const x = wrap(u - 0.5), y = wrap(v - 0.5), r = hypot(x, y), p = max(petals(x, y, 6, 0.3, 0), sm(0.03, 0.012, abs(r - 0.40)) * 0.8); const x2 = wrap(u), y2 = wrap(v), q = petals(x2, y2, 4, 0.16, 0.785); return [max(p, q), max(p, q)]; },
  (u, v) => [abs(sin(u * PI * 4)), 0],
];
const W = N * 4, H = N * 2, d = Buffer.alloc(W * H * 4);
T.forEach((f, t) => {
  const h = new Float32Array(N * N), ink = new Float32Array(N * N);
  for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) { let a = 0, b = 0; for (const [p, q] of [[0.25, 0.25], [0.75, 0.25], [0.25, 0.75], [0.75, 0.75]]) { const r = f((x + p) / N, 1 - (y + q) / N); a += r[0] / 4; b += r[1] / 4; } h[y * N + x] = a; ink[y * N + x] = b; }
  const at = (x, y) => h[((y + N) % N) * N + (x + N) % N], k = 7;
  for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) {
    const o = (((t >> 2) * N + y) * W + (t & 3) * N + x) * 4, dx = (at(x + 1, y) - at(x - 1, y)) * k, dy = (at(x, y - 1) - at(x, y + 1)) * k, c = v => Math.round(255 * min(1, max(0, v)));
    d[o] = c(h[y * N + x]); d[o + 1] = c(ink[y * N + x]); d[o + 2] = c(0.5 + dx * 0.5); d[o + 3] = c(0.5 + dy * 0.5);
  }
});
const r = spawnSync('ffmpeg', ['-v', 'error', '-y', '-f', 'rawvideo', '-pix_fmt', 'rgba', '-s', `${W}x${H}`, '-i', '-', 'out/weave.png'], { input: d, maxBuffer: 1 << 28 });
if (r.status) throw new Error(String(r.stderr));
spawnSync('ffmpeg', ['-v', 'error', '-y', '-i', 'out/weave.png', '-vf', 'format=rgba,extractplanes=r', 'out/weave_h.jpg']);
