// The skeleton: the same bones as in the game (ModelFactory.Rig), so that a pose can be checked here before anything is built in Unity.
import { turn } from './sdf.mjs';

export function skeleton(list) {
  const bones = list.map(([name, parent, pos]) => ({ name, parent: parent ? list.findIndex(b => b[0] === parent) : -1, pos }));
  const id = Object.fromEntries(bones.map((b, i) => [b.name, i]));
  return { bones, id };
}
// a matrix is { R: 9 numbers, t: 3 numbers, s }
const mulR = (A, B) => [
  A[0] * B[0] + A[1] * B[3] + A[2] * B[6], A[0] * B[1] + A[1] * B[4] + A[2] * B[7], A[0] * B[2] + A[1] * B[5] + A[2] * B[8],
  A[3] * B[0] + A[4] * B[3] + A[5] * B[6], A[3] * B[1] + A[4] * B[4] + A[5] * B[7], A[3] * B[2] + A[4] * B[5] + A[5] * B[8],
  A[6] * B[0] + A[7] * B[3] + A[8] * B[6], A[6] * B[1] + A[7] * B[4] + A[8] * B[7], A[6] * B[2] + A[7] * B[5] + A[8] * B[8]];
const apply = (R, p) => [R[0] * p[0] + R[1] * p[1] + R[2] * p[2], R[3] * p[0] + R[4] * p[1] + R[5] * p[2], R[6] * p[0] + R[7] * p[1] + R[8] * p[2]];
const I = [1, 0, 0, 0, 1, 0, 0, 0, 1];

/** pose = { bone: [x, y, z] degrees, or { r: [x, y, z], p: [x, y, z] } to shift it as well } */
export function world(sk, pose = {}) {
  const W = [];
  sk.bones.forEach((b, i) => {
    const q = pose[b.name], r = Array.isArray(q) ? q : q?.r, sh = Array.isArray(q) ? null : q?.p;
    const R = r ? turn(...r) : I, t = sh ? b.pos.map((v, k) => v + sh[k]) : b.pos;
    if (b.parent < 0) W[i] = { R, t: [...t] };
    else { const p = W[b.parent], o = apply(p.R, t); W[i] = { R: mulR(p.R, R), t: [p.t[0] + o[0], p.t[1] + o[1], p.t[2] + o[2]] }; }
  });
  return W;
}
/** what carries a point from the pose it was made in to another pose */
export function carry(sk, bind, pose) {
  const A = world(sk, bind), B = world(sk, pose);
  return A.map((a, i) => {
    const T = [a.R[0], a.R[3], a.R[6], a.R[1], a.R[4], a.R[7], a.R[2], a.R[5], a.R[8]], R = mulR(B[i].R, T), o = apply(R, a.t);
    return [...R, B[i].t[0] - o[0], B[i].t[1] - o[1], B[i].t[2] - o[2]];
  });
}
export function skin(m, C) {
  const n = m.pos.length / 3, P = new Float32Array(n * 3), N = new Float32Array(n * 3), T = new Float32Array(n * 3);
  for (let i = 0; i < n; i++) {
    const a = C[m.bone[i * 2]], b = C[m.bone[i * 2 + 1]], w = m.share[i], v = 1 - w, x = m.pos[i * 3], y = m.pos[i * 3 + 1], z = m.pos[i * 3 + 2];
    for (let k = 0; k < 3; k++) {
      const r = k * 3, q0 = a[r] * v + b[r] * w, q1 = a[r + 1] * v + b[r + 1] * w, q2 = a[r + 2] * v + b[r + 2] * w;
      P[i * 3 + k] = q0 * x + q1 * y + q2 * z + a[9 + k] * v + b[9 + k] * w;
      N[i * 3 + k] = q0 * m.nor[i * 3] + q1 * m.nor[i * 3 + 1] + q2 * m.nor[i * 3 + 2];
      T[i * 3 + k] = q0 * m.tan[i * 3] + q1 * m.tan[i * 3 + 1] + q2 * m.tan[i * 3 + 2];
    }
  }
  return { ...m, pos: P, nor: N, tan: T };
}
