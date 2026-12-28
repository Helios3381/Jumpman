// node view.mjs <figure[,figure]> [-v front,quarter,run,side,back] [-p rest] [-o out/x.jpg] [-only a,b] [-focus y] [-tall metres] [-cell n] [-light day] [-size WxH] [-bald]
import { pathToFileURL } from 'node:url';
import { existsSync } from 'node:fs';
import { sculpt } from './work.mjs';
import { picture, loadImage, useFaces, useWeave } from './render.mjs';
import { carry, skin } from './rig.mjs';

const args = process.argv.slice(2), names = args[0].split(',');
const opt = (k, d) => { const i = args.indexOf('-' + k); return i < 0 ? d : args[i + 1]; };
const from = pathToFileURL(new URL('./cast.mjs', import.meta.url).pathname.replace(/^\/(\w:)/, '$1')).href;
const VIEW = { front: 90, quarter: 45, run: 28, side: 0, back: -90, rear: -45, far: 135, away: 180, face: 62 };

const give = +opt('give', 0.62);
export const POSES = {
  up: { sideL: [11, 0, 0], sideR: [-11, 0, 0], armL: [0, 0, 150], armR: [0, 0, 90] },
  fore: { sideL: [11, 0, 0], sideR: [-11, 0, 0], armL: [0, 0, 80], armR: [0, 0, 80], elbowL: [0, 0, 10], elbowR: [0, 0, 10] },
  sit: { body: [0, 0, 24], legL: [0, 0, 66], legR: [0, 0, 57], kneeL: [0, 0, -26], kneeR: [0, 0, -12], sideL: [11, 0, 0], sideR: [-11, 0, 0], armL: [0, 14, -47], armR: [0, -14, -47], head: [0, 0, -8] },
  slide: { body: [0, 0, 52], legL: [0, 0, 50], legR: [0, 0, 28], kneeL: [0, 0, -34], kneeR: [0, 0, -6], sideL: [11, 0, 0], sideR: [-11, 0, 0], armL: [0, 0, 30], armR: [0, 0, -72], elbowL: [0, 0, 72], elbowR: [0, 0, 12], skirtF: [0, 0, 50 * give], skirt: [0, 0, -6], tail: [0, 0, -30] },
  bind: {},
  rest: { sideL: [11, 0, 0], sideR: [-11, 0, 0], armL: [0, 0, 5], armR: [0, 0, 5], elbowL: [0, 0, 12], elbowR: [0, 0, 12], look: [0, 0, 0] },
  tea: { sideL: [11, 0, 0], sideR: [-11, 0, 0], armL: [0, 0, 15], armR: [0, 0, 6], elbowL: [0, 0, 74], elbowR: [0, 0, 14] },
  run: s => { const c = Math.sqrt(1 - s * s), w = s * 42, a = -s * 38; return { body: [0, 0, -7], legL: [0, 0, w], legR: [0, 0, -w], kneeL: [0, 0, -(9 + 74 * Math.max(0, c))], kneeR: [0, 0, -9], sideL: [11, 0, 0], sideR: [-11, 0, 0], armL: [0, 0, a], armR: [0, 0, -a], elbowL: [0, 0, 74 - 14 * s], elbowR: [0, 0, 74 + 14 * s], torso: [0, -s * 9, 0], look: [0, 19 + s * 6, 0], braidL: [0, 0, -14], braidR: [0, 0, -14], tail: [0, 0, -14], skirtF: [0, 0, Math.abs(w) * give], skirtB: [0, 0, -Math.abs(w) * give] }; },
  jump: { legL: [0, 0, 48], legR: [0, 0, -20], kneeL: [0, 0, -62], kneeR: [0, 0, -46], sideL: [11, 0, 0], sideR: [-11, 0, 0], armL: [0, 0, 150], armR: [0, 0, 136], elbowL: [0, 0, 16], elbowR: [0, 0, 22], look: [0, 19, 0], skirtF: [0, 0, 28], skirtB: [0, 0, -12] },
};
const poseOf = q => { if (q.startsWith('run')) return POSES.run(+(q.slice(3) || 0.9)); return POSES[q] ?? {}; };

const lin = v => v <= .04045 ? v / 12.92 : ((v + .055) / 1.055) ** 2.4, gam = v => v <= .0031308 ? v * 12.92 : 1.055 * v ** (1 / 2.4) - .055, hex = h => [1, 3, 5].map(i => parseInt(h.slice(i, i + 2), 16) / 255);
/** the colours of this person, as Figure.cs sets them */
function tinted(m, tints) { if (!tints || !m.tint?.some(v => v)) return m; const col = m.col.slice(); m.tint.forEach((t, i) => { if (!tints[t]) return; const c = hex(tints[t]); for (let k = 0; k < 3; k++) col[i * 3 + k] = gam(lin(col[i * 3 + k]) * lin(c[k])); }); return { ...m, col }; }

const t0 = performance.now();
const only = opt('only', null)?.split(',');
const made = await sculpt(names, from, { only });
const t1 = performance.now();
const [W, H] = opt('size', '1600x900').split('x').map(Number), views = opt('v', 'front,quarter,side,back').split(','), pose = opt('p', 'rest').split(',');
if (existsSync('out/faces.png')) useFaces(loadImage('out/faces.png', 2048, 2048));
if (existsSync('out/weave.png')) useWeave(loadImage('out/weave.png', 1024, 512));
const tall = +opt('tall', 2.25), focus = +opt('focus', 1.0), scale = H / tall * 0.98, shots = [];
const cols = opt('list', null)?.split(',').length ?? names.length * views.length * pose.length; let i = 0;
const list = opt('list', null)?.split(',').map(q => q.split(':'));
const plan = list ?? names.flatMap(n => pose.flatMap(q => views.map(v => [n, v, q])));
for (const [n, v, q] of plan) {
  const { fig, meshes } = made[n], P = poseOf(q), C = carry(fig.sk, fig.bind, { ...fig.rest, ...P });
  const m = meshes.filter(o => !args.includes('-bald') || !/hair|braid|bun|tail|wisps|bow|ends/i.test(o.name)).map(o => tinted(skin(o, C), fig.tints));
  shots.push({ meshes: m, yaw: VIEW[v] ?? +v, pitch: +opt('pitch', 6), focus: [0, focus, 0], scale, x: W * (i + 0.5) / cols, y: H * 0.5, width: W / cols / scale, cell: +(opt('cell', 0)) + (fig.face ?? 0) }); i++;
}
picture(shots, W, H, { out: opt('o', 'out/view.jpg'), light: opt('light', 'day'), ss: +opt('ss', 2), ground: !args.includes('-air') });
const t2 = performance.now();
for (const n of names) {
  const s = made[n].meshes; let v = 0, t = 0; for (const m of s) { v += m.stat.verts; t += m.stat.tris; }
  console.log(`${n}: ${v} verts, ${t} tris in ${s.length} pieces` + (args.includes('-stat') ? '\n' + s.map(m => `   ${m.name.padEnd(12)} ${String(m.stat.verts).padStart(6)} v ${String(m.stat.tris).padStart(6)} t  raw ${String(m.stat.raw).padStart(7)}  ${m.stat.ms} ms`).join('\n') : ''));
}
console.log(`sculpt ${Math.round(t1 - t0)} ms, picture ${Math.round(t2 - t1)} ms`);
