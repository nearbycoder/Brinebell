import * as T from './three.module.min.js'

const Ink = '152450', Cream = 'FFF4C6', Gold = 'FFB638', Mint = '66FFDB'
const radians = Math.PI / 180
// X follows the current. Y and Z stagger the swimmers, W sets their size.
const formation = [
  [2.55, .24, 0, 1.06],
  [1.25, -.54, .42, .84],
  [.85, .93, -.38, .96],
  [.03, .03, .14, .87],
  [-.68, -1.03, -.43, .77],
  [-1.17, .67, .39, .91],
  [-1.84, -.36, -.23, 1],
  [-2.91, .48, .16, .73]
]
// Flight lanes clear each realm's scenery: orbit radius, height and size.
const lanes = [[22.5, 14.45, 1], [20.9, 17.5, .9], [21.8, 13.6, .74]]

// Bake one articulated section from Ocean's Bloodshot shapes. Each section
// is drawn once for all of its swimmers, including the forked tails.
function section(library, stage, build, side) {
  const vertices = [], normals = [], colors = [], indices = []
  const pose = new T.Object3D(), point = new T.Vector3(), color = new T.Color()
  const normalMatrix = new T.Matrix3()
  function put(shape, rgb, x, y, z, sx, sy, sz, rx=0, ry=0, rz=0) {
    const source = library[shape]
    const {position, normal} = source.attributes
    const base = vertices.length / 3
    pose.position.set(x, y, z)
    pose.rotation.set(rx*radians, ry*radians, rz*radians, 'YXZ')
    pose.scale.set(sx, sy, sz)
    pose.updateMatrix()
    normalMatrix.getNormalMatrix(pose.matrix)
    color.set('#' + rgb)
    for (let i = 0; i < position.count; i++) {
      point.fromBufferAttribute(position, i).applyMatrix4(pose.matrix)
      vertices.push(point.x, point.y, point.z)
      point.fromBufferAttribute(normal, i).applyNormalMatrix(normalMatrix)
      normals.push(point.x, point.y, point.z)
      colors.push(color.r, color.g, color.b)
    }
    for (const index of source.index.array) indices.push(base + index)
  }
  build(put, stage, side)
  const mesh = new T.BufferGeometry()
  mesh.setAttribute('position', new T.Float32BufferAttribute(vertices, 3))
  mesh.setAttribute('normal', new T.Float32BufferAttribute(normals, 3))
  mesh.setAttribute('color', new T.Float32BufferAttribute(colors, 3))
  mesh.setIndex(indices)
  return mesh
}

export class Wildlife {
  constructor(scene, library, stage) {
    this.stage = stage
    this.flock = new T.Group()
    this.flock.name = 'Wildlife'
    this.flock.scale.z = -1
    this.material = new T.MeshPhongMaterial({
      vertexColors: true, shininess: 32, specular: 0x484854
    })
    const batch = (build, count, side) => {
      const geometry = section(library, stage, build, side)
      const mesh = new T.InstancedMesh(geometry, this.material, count)
      mesh.instanceMatrix.setUsage(T.DynamicDrawUsage)
      // Each batch moves around the entire arena, always spanning opposite sides.
      mesh.frustumCulled = false
      this.flock.add(mesh)
      return mesh
    }
    this.fish = batch(fish, formation.length * 4)
    this.forks = batch(fork, formation.length * 4)
    this.visitors = batch(body, 2)
    this.tails = batch(tail, 2)
    this.wings = [batch(wing, 2, -1), batch(wing, 2, 1)]
    this.current = new T.Object3D()
    this.body = new T.Object3D()
    this.hinge = new T.Object3D()
    this.animate(0)
    scene.add(this.flock)
  }

  animate(elapsed) {
    if (!this.flock) return
    for (let i = 0; i < 4; i++) this.swim(i, elapsed)
    for (let i = 0; i < 2; i++) this.glide(i, elapsed)
    const meshes = this.flock.children
    for (let i = 0; i < meshes.length; i++) meshes[i].instanceMatrix.needsUpdate = true
  }

  orbit(angle, radius, height, direction) {
    const current = this.current
    current.position.set(radius * Math.sin(angle), height, radius * Math.cos(angle))
    current.rotation.y = angle + (direction < 0 ? Math.PI : 0)
    current.updateMatrix()
  }

  place(batch, index, pose, parent) {
    pose.updateMatrix()
    pose.matrix.premultiply(parent.matrix)
    batch.setMatrixAt(index, pose.matrix)
  }

  swim(index, t) {
    const direction = index < 2 ? 1 : -1
    const phase = t * .83 + index * 1.8
    const speed = (index < 2 ? .143 : .114) + this.stage * .012
    const angle = (index < 2 ? -1.24 : .83) + (index % 2) * Math.PI
      + direction * (speed * t + .046 * Math.sin(phase))
    const height = (index < 2 ? 6.2 : 10.45) + .76 * Math.sin(phase * .61)
    this.orbit(angle, index < 2 ? 20.1 : 20.8, height, direction)
    const body = this.body, hinge = this.hinge
    hinge.position.set(-.43, 0, 0)
    for (let i = 0; i < formation.length; i++) {
      const slot = formation[i]
      const ripple = phase * 1.7 - i * .83
      const beat = t * (8 + this.stage + .27*i) + index + i * 2.4
      body.position.set(slot[0] + .18 * Math.sin(ripple),
        slot[1] + .21 * Math.sin(ripple + .8), slot[2] + .21 * Math.cos(ripple))
      body.rotation.set(8 * Math.sin(ripple) * radians,
        (direction * slot[0] * 2.8 + 6 * Math.sin(beat)) * radians,
        9 * Math.cos(ripple + .8) * radians, 'YXZ')
      body.scale.setScalar(slot[3])
      const id = index * formation.length + i
      this.place(this.fish, id, body, this.current)
      hinge.rotation.set(0, 34 * Math.cos(beat) * radians, 0)
      this.place(this.forks, id, hinge, body)
    }
  }

  glide(index, t) {
    const stage = this.stage
    const wave = t * .56 + index * 2.5
    const beat = t * (stage === 0 ? 1.76 : stage === 1 ? 1.25 : 3.32) + index * 2
    const stroke = Math.sin(beat)
    this.orbit(-.65 + index * Math.PI + t * (.062 + stage * .009),
      lanes[stage][0] + .46 * Math.sin(wave),
      lanes[stage][1] + 1.24 * Math.sin(wave) - .24 * stroke, 1)
    const body = this.body, hinge = this.hinge
    body.position.set(0, 0, 0)
    body.scale.setScalar((index === 0 ? 2.65 : 2.1) * lanes[stage][2])
    body.rotation.set(14 * Math.cos(wave) * radians, 5 * stroke * radians,
      11 * Math.cos(wave) * radians, 'YXZ')
    this.place(this.visitors, index, body, this.current)
    hinge.position.set(-.51, 0, 0)
    hinge.rotation.set(0, 14 * Math.cos(beat) * radians,
      (stage === 1 ? 28 : 11) * stroke * radians, 'YXZ')
    this.place(this.tails, index, hinge, body)
    const lift = stage === 2 ? 12 + 47 * stroke : -12 + 26 * stroke
    for (let i = 0; i < 2; i++) {
      const side = 2*i - 1
      hinge.position.set(.14, 0, side*.19)
      hinge.rotation.set(-side * lift * radians, side * 12 * Math.cos(beat) * radians, 0, 'YXZ')
      this.place(this.wings[i], index, hinge, body)
    }
  }

  clear() {
    if (!this.flock) return
    this.flock.removeFromParent()
    for (const mesh of this.flock.children) {
      mesh.dispose()
      mesh.geometry.dispose()
    }
    this.material.dispose()
    this.flock = null
  }
}

function fish(put, stage) {
  const color = stage === 0 ? 'FF692C' : stage === 1 ? 'FFF2CD' : '7652EA'
  put('drop', color, -.07, 0, 0, .5, 1.05, .35, 0, 0, 90)
  if (stage === 0) {
    put('ball', Cream, .06, 0, 0, .19, .53, .38, 0, 0, -12)
    put('gem', Gold, -.08, .23, 0, .29, .35, .1, 0, 0, 32)
    put('gem', 'C83944', -.12, -.03, 0, .24, .15, .59, 0, 0, 22)
  } else if (stage === 1) {
    put('ball', 'EF4436', .22, .15, 0, .37, .2, .27)
    put('gem', Gold, -.12, .2, 0, .21, .62, .08, 0, 0, 49)
    put('gem', '15BEBD', -.12, -.04, 0, .39, .12, 1.1)
  } else {
    put('gem', Mint, -.09, -.03, 0, .64, .16, .47)
    put('gem', 'FF6BD9', .18, .27, 0, .07, .36, .07, 0, 0, -35)
    put('ball', Mint, .28, .42, 0, .17, .17, .17)
  }
  for (let s = -1; s <= 1; s += 2)
    put('ball', Ink, .268, .033, s*.147, .115, .14, .065)
}

function fork(put, stage) {
  for (let s = -1; s <= 1; s += 2) {
    if (stage === 0)
      put('drop', Gold, -.16, s*.094, 0, .2, .49, .1, 0, 0, 90-s*32)
    else if (stage === 1)
      put('drop', 'F45338', -.28, s*.105, 0, .15, .77, .07, 0, 0, 90-s*21)
    else
      put('gem', s === 1 ? Mint : 'FF6BD9', -.23, s*.076, 0, .15, .64, .09, 0, 0, 90-s*19)
  }
}

function body(put, stage) {
  if (stage === 0) {
    put('ball', Cream, 0, -.09, 0, 1.1, .39, .93)
    put('ball', Gold, 0, 0, 0, 1.19, .18, 1.04)
    put('ball', '117D87', 0, .08, 0, 1.14, .62, .97)
    put('ball', '42D9A6', .6, .03, 0, .55, .43, .45)
    put('ball', Cream, .65, -.059, 0, .47, .26, .411)
    for (let i = -1; i <= 1; i++)
      put('gem', Mint, i*.3, .38-i*i*.06, 0, .31, .13, .4, 0, 0, -i*22)
  } else if (stage === 1) {
    put('drop', '3289C4', 0, 0, 0, .94, 1.69, .84, 0, 0, 90)
    put('drop', Cream, 0, -.14, 0, .73, 1.63, .81, 0, 0, 94)
    put('cone', Gold, .78, .39, 0, .17, .59, .17, 0, 0, -46)
    for (let i = -1; i <= 1; i++)
      put('ball', 'E2FAFF', .11+i*.23, .44-i*i*.115, 0, .42, .4, .44)
  } else {
    put('drop', '5147BC', 0, 0, 0, .48, 1.24, .44, 0, 0, 90)
    put('ball', Mint, .42, .07, 0, .49, .47, .48)
    put('ring', Gold, .14, 0, 0, .65, .09, .65, 0, 0, 90)
  }
  for (let s = -1; s <= 1; s += 2) {
    const x = stage === 0 ? .704 : stage === 1 ? .54 : .5
    const z = s * (stage === 0 ? .191 : stage === 1 ? .355 : .21)
    put('ball', Ink, x, .062, z, .118, .148, .09)
    put('ball', 'FFFFFF', x+.017, .091, z+s*.038, .04, .04, .03)
    if (stage === 0)
      for (let i = -1; i <= 1; i++)
        put('ball', '3BE3A2', i*.27, .21, s*(.409-i*i*.061), .21, .22, .14)
    else if (stage === 1)
      put('ball', 'FF9A86', x-.1, -.038, s*.39, .18, .07, .045)
    else {
      put('ball', Gold, .53, .36, s*.18, .04, .48, .04, s*22, 0, -24)
      put('gem', 'FF8BDD', .62, .56, s*.264, .145, .24, .145)
    }
  }
}

function tail(put, stage) {
  for (let s = -1; s <= 1; s += 2) {
    if (stage === 0)
      put('drop', '31C9A1', -.025, -.1, s*.34, .12, .63, .25, 0, s*38, 90)
    else if (stage === 1)
      put('drop', '1BBEBE', -.29, .04, s*.2, .16, .79, .28, 0, s*48, 78)
    else
      put('drop', 'F673C1', -.36, -.04, s*.11, .14, .98, .11, 0, s*19, 95)
  }
}

function wing(put, stage, s) {
  if (stage === 0) {
    put('drop', '42D9A6', -.09, -.06, s*.44, .12, 1.18, .36, 0, s*64, 90)
    put('ball', Mint, -.16, -.06, s*.67, .22, .131, .14)
  } else if (stage === 1) {
    put('drop', '159CB3', -.24, -.06, s*.42, .19, 1.16, .31, 0, s*55, 90)
    put('drop', Cream, -.09, -.06, s*.43, .145, .92, .22, 0, s*70, 90)
  } else {
    put('drop', 'A05DF1', -.1, 0, s*.56, .11, 1.57, .79, 0, s*94, 90)
    put('drop', 'F778D3', -.46, -.03, s*.39, .12, 1.21, .48, 0, s*49, 90)
    put('ball', Ink, -.065, 0, s*.79, .48, .14, .48)
    put('gem', Mint, -.065, 0, s*.79, .36, .24, .43)
    put('gem', Gold, -.47, -.03, s*.39, .23, .18, .31)
  }
}
