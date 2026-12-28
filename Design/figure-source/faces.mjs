// The painted faces, in the spirit of the first version of the game: small upright dots for eyes, pink cheeks, a tiny smile.
// Drawn as vector art, 512 units per face. A face covers 0.64 x 0.64 of the head: x = (z + 0.32) * 800, y = (0.64 - height) * 800.
import { writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
let id = 0;
const G = (kind, attrs, stops) => { const n = 'g' + id++; return [n, `<defs><${kind} id="${n}" ${attrs}>${stops.map(([o, c, a = 1]) => `<stop offset="${o}" stop-color="${c}" stop-opacity="${a}"/>`).join('')}</${kind}></defs>`]; };

/** one eye; outer corner at +x */
function eye(p, mode, side) {
  const { rx, ry, ink } = p; let s = '';
  const arc = (x0, y0, bow, w) => `<path d="M ${-x0} ${y0} Q 0 ${y0 + bow} ${x0} ${y0}" fill="none" stroke="${ink}" stroke-width="${w}" stroke-linecap="round"/>`;
  if (mode === 'shut') { s += arc(rx * 1.15, ry * 0.05, ry * 0.62, 8.5); if (p.lash) s += `<path d="M ${rx * 1.05} ${ry * 0.12} l 9 5 M ${rx * 0.72} ${ry * 0.3} l 7 9" stroke="${ink}" stroke-width="5" stroke-linecap="round"/>`; return s; }
  if (mode === 'happy') return arc(rx * 1.2, ry * 0.32, -ry * 1.05, 9);
  if (mode === 'squeeze') return `<path d="M ${rx * 0.95} ${-ry * 0.42} L ${-rx * 0.85} ${ry * 0.02} L ${rx * 0.95} ${ry * 0.46}" fill="none" stroke="${ink}" stroke-width="9" stroke-linecap="round" stroke-linejoin="round"/>`;
  const k = mode === 'wide' ? 1.12 : 1, a = rx * k, b = ry * k;
  const [g, d] = G('linearGradient', 'x1="0" y1="0" x2="0" y2="1"', [[0, ink], [0.55, ink], [1, p.glow]]);
  s += d + `<ellipse cx="0" cy="0" rx="${a}" ry="${b}" fill="url(#${g})"/>`;
  // one round light, on the same side in both eyes
  s += `<circle cx="${-side * a * 0.3}" cy="${-b * 0.42}" r="${a * 0.34}" fill="#FFFFFF"/><circle cx="${side * a * 0.3}" cy="${b * 0.44}" r="${a * 0.15}" fill="#FFFFFF" opacity="0.6"/>`;
  if (p.lash) s += `<path d="M ${a * 0.86} ${-b * 0.42} q 9 -3 14 -11 M ${a * 0.62} ${-b * 0.74} q 5 -4 7 -12" fill="none" stroke="${ink}" stroke-width="5.4" stroke-linecap="round"/>`;
  return s;
}
function mouth(p, kind) {
  const { my, mw, line } = p, x = 256; let s = '';
  if (kind === 'smile') {
    if (p.lip) s += `<path d="M ${x - mw * 0.62} ${my + 6} Q ${x} ${my + 24} ${x + mw * 0.62} ${my + 6} Q ${x} ${my + 13} ${x - mw * 0.62} ${my + 6} Z" fill="${p.lip}" opacity="0.9"/>`;
    s += `<path d="M ${x - mw} ${my} Q ${x} ${my + mw * 0.92} ${x + mw} ${my}" fill="none" stroke="${line}" stroke-width="7" stroke-linecap="round"/>`;
  } else if (kind === 'laugh') {
    const c = 'c' + id++, w = mw * 1.12, d = `M ${x - w} ${my - 3} Q ${x} ${my + 3} ${x + w} ${my - 3} C ${x + w} ${my + 20} ${x + w * 0.5} ${my + 31} ${x} ${my + 31} C ${x - w * 0.5} ${my + 31} ${x - w} ${my + 20} ${x - w} ${my - 3} Z`;
    s += `<defs><clipPath id="${c}"><path d="${d}"/></clipPath></defs><path d="${d}" fill="#A33A48"/><ellipse clip-path="url(#${c})" cx="${x}" cy="${my + 33}" rx="${w * 0.7}" ry="15" fill="#FF9AA0"/><path d="${d}" fill="none" stroke="${line}" stroke-width="5" stroke-linejoin="round"/>`;
  } else if (kind === 'oh') s += `<ellipse cx="${x}" cy="${my + 9}" rx="${mw * 0.42}" ry="${mw * 0.52}" fill="#A33A48" stroke="${line}" stroke-width="5"/>`;
  else if (kind === 'wobble') s += `<path d="M ${x - mw} ${my + 8} q ${mw * 0.25} -13 ${mw * 0.5} 0 t ${mw * 0.5} 0 t ${mw * 0.5} 0 t ${mw * 0.5} 0" fill="none" stroke="${line}" stroke-width="6.5" stroke-linecap="round" stroke-linejoin="round"/>`;
  return s;
}
export function face(p, mood) {
  const [eyes, lips, up = 0, tilt = 0] = { calm: ['open', 'smile'], blink: ['shut', 'smile'], joy: ['happy', 'laugh', 7], oh: ['wide', 'oh', 12], old: ['happy', 'smile', 2], merry: ['happy', 'laugh', 8], dizzy: ['squeeze', 'wobble', 4, -8] }[mood];
  let s = '';
  const [bl, d] = G('radialGradient', 'cx="0.5" cy="0.5" r="0.5"', [[0, p.blush, 0.82], [0.55, p.blush, 0.72], [0.82, p.blush, 0.3], [1, p.blush, 0]]);
  s += d;
  for (const e of [-1, 1]) {
    s += `<ellipse cx="${256 + e * p.cx}" cy="${p.cy}" rx="${p.cr * 1.32}" ry="${p.cr * 0.8}" fill="url(#${bl})"/>`;
    s += `<g transform="translate(${256 + e * p.ex} ${p.ey}) scale(${e} 1)">${eye(p, eyes, e)}</g>`;
    if (p.brow) s += `<path transform="translate(${256 + e * p.ex} ${p.by - up}) scale(${e} 1) rotate(${tilt})" d="M ${-p.bw} 2 Q ${p.bw * 0.1} ${-p.arch} ${p.bw} ${4}" fill="none" stroke="${p.brow}" stroke-width="${p.bt}" stroke-linecap="round"/>`;
  }
  if (p.folds) for (const e of [-1, 1]) s += `<g fill="none" stroke="${p.folds}" stroke-width="4.5" stroke-linecap="round" opacity="0.8"><path d="M ${256 + e * (p.ex + 34)} ${p.ey - 10} q ${e * 10} 3 ${e * 17} -3 M ${256 + e * (p.ex + 34)} ${p.ey + 3} q ${e * 10} 5 ${e * 16} 5"/><path d="M ${256 + e * 44} ${p.my - 20} q ${e * 9} 11 ${e * 3} 26"/></g>`;
  return s + mouth(p, lips);
}

export const HIM = { ex: 88, ey: 318, rx: 29, ry: 41, ink: '#2A1C22', glow: '#5B3F3C', by: 252, bw: 22, bt: 9.5, arch: 6, brow: '#33262A', my: 380, mw: 20, line: '#A8484E', blush: '#FF8C96', cx: 150, cy: 370, cr: 28 };
export const HER = { ex: 88, ey: 320, rx: 30.5, ry: 44, ink: '#2A1A20', glow: '#6A4440', lash: true, by: 250, bw: 18, bt: 6, arch: 7, brow: '#4A3436', my: 383, mw: 18, line: '#C24A5A', lip: '#F0727E', blush: '#FF8397', cx: 150, cy: 373, cr: 29 };

// everyone else: a man, a woman, somebody old
const MAN = { ...HIM, rx: 23, ry: 33, bw: 24, bt: 10.5, by: 256, mw: 22, brow: '#3A2C2A', blush: '#FF9A96', cr: 25 };
const WOMAN = { ...HER, rx: 24.5, ry: 36, ink: '#33211F', glow: '#7A5146', brow: '#5A4038', lip: '#EE6470', line: '#B8424F', mw: 18.5 };
const OLD = { ...HIM, rx: 22, ry: 30, bw: 22, bt: 8.5, by: 266, arch: 9, brow: '#B9B2AD', ink: '#4A3632', line: '#A5564F', mw: 24, blush: '#FF9C92', cr: 29, folds: '#C98F77' };
const MOODS = ['calm', 'blink', 'joy', 'oh'];
export function sheet(rows, cell) {
  let s = `<svg xmlns="http://www.w3.org/2000/svg" width="${cell * 4}" height="${cell * rows.length}" viewBox="0 0 2048 ${512 * rows.length}">`;
  rows.forEach((r, j) => r.forEach(([p, mood], i) => { s += `<g transform="translate(${i * 512} ${j * 512})">${face(p, mood)}</g>`; }));
  return s + '</svg>';
}
export function draw(path, rows, cell = 512) {
  writeFileSync(path + '.svg', sheet(rows, cell * 2));
  const w = cell * 4, h = cell * rows.length;
  const r = spawnSync('ffmpeg', ['-v', 'error', '-i', path + '.svg', '-vf', `scale=${w}:${h}:flags=area`, '-f', 'rawvideo', '-pix_fmt', 'rgba', '-'], { maxBuffer: 1 << 28 });
  if (r.status) throw new Error(String(r.stderr));
  // the painter multiplies its colours with their opacity; undo that, and give empty places the colour of skin
  const d = r.stdout;
  for (let i = 0; i < d.length; i += 4) { const a = d[i + 3]; if (a === 0) { d[i] = 226; d[i + 1] = 172; d[i + 2] = 146; } else if (a < 255) for (let k = 0; k < 3; k++) d[i + k] = Math.min(255, Math.round(d[i + k] * 255 / a)); }
  const q = spawnSync('ffmpeg', ['-v', 'error', '-y', '-f', 'rawvideo', '-pix_fmt', 'rgba', '-s', `${w}x${h}`, '-i', '-', path + '.png'], { input: d, maxBuffer: 1 << 28 });
  if (q.status) throw new Error(String(q.stderr));
}
export const couple = [MOODS.map(m => [HIM, m]), MOODS.map(m => [HER, m]), [...['calm', 'blink', 'joy'].map(m => [MAN, m]), [OLD, 'old']], [...['calm', 'blink', 'joy'].map(m => [WOMAN, m]), [OLD, 'merry']]];
if (process.argv[1]?.endsWith('faces.mjs')) {
  const dir = process.argv[2] ?? '.';
  draw(dir + '/faces', couple); draw(dir + '/faces_small', couple, 256);
  spawnSync('ffmpeg', ['-v', 'error', '-y', '-f', 'lavfi', '-i', 'color=0xF3CDB0:s=2048x1024', '-f', 'lavfi', '-i', 'color=0xF9DCC8:s=2048x1024', '-i', dir + '/faces.png', '-filter_complex', '[0][1]vstack[b];[b][2]overlay=format=auto,scale=1536:-1', '-frames:v', '1', dir + '/faces_on_skin.jpg'], { stdio: 'inherit' });
}
