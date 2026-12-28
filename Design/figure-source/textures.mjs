import { spawnSync } from 'node:child_process';
import { readFileSync, copyFileSync } from 'node:fs';
import { brotliCompressSync } from 'node:zlib';
const dir = process.argv[2];
copyFileSync('out/faces_small.png', dir + '/Faces.png');
const r = spawnSync('ffmpeg', ['-v', 'error', '-y', '-i', 'out/weave.png', '-vf', 'scale=512:256:flags=area', '-pix_fmt', 'rgba', dir + '/Weave.png']); if (r.status) throw new Error(String(r.stderr));
for (const f of ['Faces', 'Weave']) { const q = spawnSync('ffmpeg', ['-v', 'error', '-i', `${dir}/${f}.png`, '-f', 'rawvideo', '-pix_fmt', 'rgba', '-'], { maxBuffer: 1 << 28 }); console.log(f, readFileSync(`${dir}/${f}.png`).length, 'png', q.stdout.length, 'raw', brotliCompressSync(q.stdout).length, 'packed'); }
