import { Wildlife } from './wildlife.js'
import * as T from './three.module.min.js'
import { realms, food, radius, kind, shoal } from './voyage.js'

const palette = [0x047aaf,0x07558f,0x6a50a8,0xf89783,0xa77bea,0xf67271,0x31206b,0x174680,0x652668]
const up = new T.Vector3(0,1,0)
const pi = Math.PI
const radians = pi / 180

// Decode the same Bloodshot vertex, normal and triangle records used by Unity.
function shapes(text) {
  const data = text.trim().split(/\s+/)
  const result = {}
  let offset = 0
  while (offset < data.length) {
    if (data[offset++] !== 'mesh') throw Error('Invalid mesh record')
    const name = data[offset++]
    const size = Number(data[offset++])
    const count = Number(data[offset++])
    const mesh = new T.BufferGeometry()
    const positions = [], normals = []
    for (let i=0; i<size; i++) {
      for (let j=0; j<3; j++) positions.push(+data[offset++])
      for (let j=0; j<3; j++) normals.push(+data[offset++])
    }
    mesh.setAttribute('position', new T.Float32BufferAttribute(positions, 3))
    mesh.setAttribute('normal', new T.Float32BufferAttribute(normals, 3))
    mesh.setIndex(data.slice(offset, offset + count).map(Number))
    offset += count
    if (name === 'stone') {
      result[name] = mesh.toNonIndexed()
      result[name].computeVertexNormals()
    } else result[name] = mesh
  }
  return result
}

function sculpture(parts, library) {
  const vertices = [], normals = [], colors = [], indices = []
  const transform = new T.Matrix4(), normalMatrix = new T.Matrix3()
  const point = new T.Vector3()
  for (const [shape, rgb, x,y,z, sx,sy,sz, rx,ry,rz] of parts) {
    const color = new T.Color('#'+rgb)
    const source = library[shape]
    const rotation = new T.Quaternion().setFromEuler(new T.Euler(rx*radians,ry*radians,rz*radians,'YXZ'))
    transform.compose(new T.Vector3(x,y,z), rotation, new T.Vector3(sx,sy,sz))
    normalMatrix.getNormalMatrix(transform)
    const base = vertices.length/3
    const { position, normal } = source.attributes
    for (let i = 0; i < position.count; ++i) {
      point.fromBufferAttribute(position, i).applyMatrix4(transform)
      vertices.push(point.x,point.y,point.z)
      point.fromBufferAttribute(normal, i).applyNormalMatrix(normalMatrix)
      normals.push(point.x,point.y,point.z)
      colors.push(color.r,color.g,color.b)
    }
    if (source.index) {
      for (const index of source.index.array) indices.push(base+index)
    } else {
      for (let i=0; i<position.count; ++i) indices.push(base+i)
    }
  }
  const geo = new T.BufferGeometry()
  geo.setAttribute('position',new T.Float32BufferAttribute(vertices,3))
  geo.setAttribute('normal',new T.Float32BufferAttribute(normals,3))
  geo.setAttribute('color',new T.Float32BufferAttribute(colors,3))
  geo.setIndex(indices)
  return geo
}

function glaze(light) {
  const cuts = Array.from({length:12}, () => new T.Vector4(0,0,0,0))
  const uniforms = { cuts:{value:cuts}, count:{value:0}, flash:{value:0}, tint:{value:1} }
  const material = new T.MeshPhongMaterial({
    vertexColors:true, side:T.DoubleSide, shininess:35, specular:0x484854
  })
  material.userData = uniforms
  material.onBeforeCompile = shader => {
    Object.assign(shader.uniforms,uniforms,light)
    shader.vertexShader = 'varying vec3 objectPosition, world;\n' + shader.vertexShader.replace(
      '#include <begin_vertex>', '#include <begin_vertex>\nobjectPosition=position; world=(modelMatrix*vec4(position,1.)).xyz;')
    shader.fragmentShader = `
      varying vec3 objectPosition,world;
      uniform float time;
      uniform int stage;
      uniform vec4 cuts[12];
      uniform int count;
      uniform float flash;
      uniform float tint;
    ` + shader.fragmentShader.replace('#include <color_fragment>', `
      #include <color_fragment>
      float edge=1.;
      for(int i=0;i<12;i++){
        if(i>=count) break;
        vec3 d=objectPosition-cuts[i].xyz;
        edge=min(edge,dot(d,d)-cuts[i].w);
      }
      if(edge<0.) discard;
      diffuseColor.rgb *= vec3(tint,tint,sqrt(tint));
      if(!gl_FrontFacing) diffuseColor.rgb=mix(diffuseColor.rgb,vec3(1.,.21,.03),.6);
    `).replace('#include <opaque_fragment>', `
      float rim=pow(1.-max(0.,dot(normalize(vViewPosition),normal)),3.);
      if(stage==0 && length(vViewPosition)>.3){
        vec2 p=world.xz*1.8+world.y*.61;
        p+=sin(p.yx*.93+time*.41)+sin(p*.77-time*.55)*.5;
        float wave=abs(sin(p.x+time*.72)+cos(p.y*.94-time*.54));
        float caustic=1.-smoothstep(.02,.18,wave);
        outgoingLight*=.76+.28*cos(p.y*.37+p.x*.6);
        outgoingLight+=vec3(.31,.49,.39)*caustic*(.14+outgoingLight);
      }
      outgoingLight+=vec3(.12,.44,.57)*rim+flash*(rim+.13);
      outgoingLight+=vec3(1.,.55,.13)*(1.-smoothstep(.0,.035,edge));
      #include <opaque_fragment>
    `)
  }
  return material
}

function sky() {
  const material = new T.ShaderMaterial({
    side:T.BackSide, depthWrite:false,
    uniforms:{ time:{value:0}, stage:{value:0}, horizon:{value:null}, route:{value:0} },
    vertexShader:`
      varying vec3 ray;
      void main(){
        ray=position;
        gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);
      }
    `,
    fragmentShader:`
      varying vec3 ray;
      uniform float time;
      uniform int stage;
      uniform sampler2D horizon;
      uniform float route;
      float hash(vec2 p){return fract(sin(dot(p,vec2(127.1,311.7)))*43758.5453);}
      float noise(vec2 p){
        vec2 f=fract(p), i=floor(p);
        f=f*f*(3.-2.*f);
        return mix(mix(hash(i),hash(i+vec2(1,0)),f.x),mix(hash(i+vec2(0,1)),hash(i+1.),f.x),f.y);
      }
      void main(){
        vec3 d=normalize(ray);
        float h=max(d.y,0.);
        vec2 uv=d.xz/(abs(d.y)+.16);
        vec3 sun=normalize(vec3(-.55,.65,-.5));
        float glow=pow(max(0.,dot(sun,d)),12.);
        vec3 c;
        if(stage==0){
          c=mix(vec3(.005,.18,.39),vec3(.03,.89,.84),smoothstep(-.5,1.,d.y));
          float beams=noise(vec2(d.x*21.+d.z*16.+time*.17,d.y*.6));
          float ripples=noise(uv*8.+time*.3)+noise(uv*14.-time*.2);
          c+=vec3(.44,.87,.85)*(glow*.53+.14*beams+h*smoothstep(1.16,1.6,ripples));
        }else if(stage==1){
          c=mix(vec3(1.,.48,.29),vec3(.08,.51,1.),smoothstep(-.16,.8,d.y));
          float clouds=noise(uv*1.8+time*.04)+.45*noise(uv*5.);
          c=mix(c,vec3(1.,.9,.74),.8*smoothstep(.8,1.22,clouds));
          c+=vec3(1.,.73,.27)*(glow*.6+pow(glow,40.));
        }else{
          vec2 p=d.xy*4.+d.z*2.;
          float dust=noise(p)+noise(p*3.)*.38;
          c=mix(vec3(.009,.006,.065),vec3(.38,.025,.55),pow(dust*.8,3.));
          c+=vec3(.04,.45,.85)*glow;
          vec2 cell=d.xy*250.+d.z*20.;
          c+=step(.993,hash(floor(cell)))*(1.-smoothstep(.0,.39,length(fract(cell)-.5)));
        }
        vec2 coords=vec2(.46+atan(d.x,-d.z)*.159155+.173*route,.5+asin(d.y)*.31831);
        vec3 painting=texture2D(horizon,coords).rgb;
        c=mix(c,painting,.91*(1.-smoothstep(.78,1.,abs(d.y))));
        gl_FragColor=vec4(c,1.);
        #include <colorspace_fragment>
      }
    `
  })
  return new T.Mesh(new T.SphereGeometry(96,36,18),material)
}

export class Ocean {
  static async load(canvas) {
    const [records, parts] = await Promise.all([
      fetch(new URL('./Sculptures.txt', import.meta.url)).then(r=>r.text()),
      fetch(new URL('./models.json', import.meta.url)).then(r=>r.json())
    ])
    const loader = new T.TextureLoader()
    const horizons = await Promise.all([0,1,2].map(i=>
      loader.loadAsync(new URL('./Horizon'+i+'.webp',import.meta.url).href)))
    for (const tex of horizons) {
      tex.wrapS = T.RepeatWrapping
      tex.colorSpace = T.SRGBColorSpace
    }
    return new Ocean(canvas, shapes(records), parts, horizons)
  }

  constructor(canvas, library, parts, horizons) {
    this.renderer = new T.WebGLRenderer({canvas,antialias:true,alpha:false})
    this.scene = new T.Scene()
    this.eye = new T.PerspectiveCamera(72, 1, .025, 120)
    this.eye.rotation.order = 'YXZ'
    this.scene.add(this.eye)
    this.background = sky()
    this.light = this.background.material.uniforms
    this.horizons = horizons
    this.scene.add(this.background)
    const sun = this.sun = new T.DirectionalLight(0xffefcd, 2.25)
    sun.position.set(-8,32,6)
    this.renderer.shadowMap.enabled = !matchMedia('(pointer:coarse)').matches
    this.renderer.shadowMap.type = T.PCFSoftShadowMap
    sun.castShadow = true
    sun.shadow.mapSize.set(1024,1024)
    sun.shadow.normalBias = .055
    Object.assign(sun.shadow.camera,{left:-18,right:18,bottom:-18,top:18,near:1,far:65})
    sun.shadow.camera.updateProjectionMatrix()
    const fill = this.fill = new T.HemisphereLight(0xb6efff,0x577bea,1.48)
    const rim = new T.DirectionalLight(0xffbc90,1.36)
    rim.position.set(4,2,-6)
    this.scene.add(sun,fill,rim)
    this.library = library
    this.parts = parts
    this.models = new Map()
    this.feast = new T.Group()
    this.scene.add(this.feast)
    this.fins = [-1,1].map(side => {
      const fin = new T.Mesh(this.model('flipper'), glaze(this.light))
      fin.scale.set(.00092*side,.00092,-.00092)
      this.eye.add(fin)
      return fin
    })
    this.crumbs = Array.from({length:54}, (_, i) => {
      const crumb = new T.Mesh(library[i%3===0?'ball':'gem'], new T.MeshBasicMaterial())
      crumb.visible = false
      this.scene.add(crumb)
      return crumb
    })
    this.cursor = 0
    this.pulse = 0
    this.velocity = new T.Vector3()
    this.direction = new T.Vector3()
    this.resize()
  }

  model(name) {
    if (!this.models.has(name)) this.models.set(name,sculpture(this.parts[name],this.library))
    return this.models.get(name)
  }

  resize(w=innerWidth,h=innerHeight,ratio=Math.min(devicePixelRatio,1.6)) {
    this.renderer.setPixelRatio(ratio)
    this.renderer.setSize(w,h,false)
    this.eye.aspect = w/h
    this.eye.updateProjectionMatrix()
  }

  build(run) {
    for (const child of this.feast.children) child.material.dispose()
    this.feast.clear()
    this.wildlife?.clear()
    this.wildlife = new Wildlife(this.scene,this.library,run.stage)
    for (const crumb of this.crumbs) crumb.visible=false
    this.scene.fog = new T.FogExp2(palette[run.route],[.039,.026,.018][run.stage])
    this.light.stage.value = run.stage
    this.light.route.value = run.route
    this.light.horizon.value = this.horizons[run.stage]
    this.sun.color.setHex([0xffefcd,0xa0edff,0xffa074][run.leg])
    this.fill.color.setHex([0xb6efff,0x94a1ff,0xffabe6][run.leg])
    const terrain = new T.Mesh(this.model(realms[run.stage]),glaze(this.light))
    terrain.receiveShadow = true
    terrain.scale.z=-1
    this.feast.add(terrain)
    this.ring = new T.Mesh(this.model('Tide ring'),glaze(this.light))
    this.ring.visible = false
    this.feast.add(this.ring)
    this.meals = []
    shoal.forEach(([x,y,z],slot)=>{
      if (run.gone(slot)) return
      const k = kind(slot), name = k===3 ? run.guardian : food[4*run.stage+k]
      const mesh = new T.Mesh(this.model(name),glaze(this.light))
      mesh.castShadow = true
      this.feast.add(mesh)
      const max = run.health(k)
      const hp = k===3 ? max-run.bossDamage : max
      this.meals.push({mesh,slot,k,x,y,z:-z,name,hp,max,flash:0})
    })
    this.eye.position.set(0,4,13)
    this.eye.rotation.set(0,0,0)
    if (run.route && this.meals.length) {
      const start = this.meals[0]
      this.placeMeal(start,run)
      this.eye.lookAt(start.mesh.position)
    }
    this.velocity.set(0,0,0)
    this.target = this.guide = null
    this.update(run,0)
  }

  move(run,dt,controls) {
    const eye = this.eye
    eye.rotation.y -= controls.dx
    eye.rotation.x = T.MathUtils.clamp(eye.rotation.x-controls.dy,-1.52,1.52)
    const movement = new T.Vector3(controls.x,0,-controls.forward).applyQuaternion(eye.quaternion)
    movement.y += controls.lift
    movement.clampLength(0,1).multiplyScalar(run.speed*(controls.fast?1.6:1))
    this.velocity.lerp(movement,1-Math.exp(-12*dt))
    eye.position.addScaledVector(this.velocity,dt)
    const r = Math.hypot(eye.position.x,eye.position.z)
    if (r>18) {
      eye.position.x *= 18/r
      eye.position.z *= 18/r
    }
    eye.position.y = T.MathUtils.clamp(eye.position.y,1,13)
  }

  placeMeal(meal,run) {
    const {x,y,z,k,slot,mesh} = meal
    const t = run.elapsed
    const wave = t*1.4 + slot*1.67
    let angle = run.stage*71
    let height = y
    if (k===3) {
      angle += run.phase*95 + Math.sin(t*.47)*(6+run.route*1.4)
      height += (1+run.stage)*Math.sin(.73*t)
    } else if (run.leg===1) {
      angle += 115+Math.sin(t*.38+k)*22
      height = 6.5+3.7*Math.sin(slot*1.95+t*.46)
    } else if (run.leg===2) {
      angle += 218+(k===1?-1:1)*t*(5+run.stage*2)
      height += 1.5*Math.sin(wave*.6)
    }
    mesh.position.set(x,height+.18*Math.sin(wave),z).applyAxisAngle(up,-angle*radians)
    if (k===3) mesh.lookAt(this.eye.position)
    else mesh.rotation.set(0,Math.sin(wave*.45)*.3,Math.cos(wave)*.07)
  }

  breakRing(run) {
    if (!run.shielded || this.eye.position.distanceTo(this.ring.position)>1.5) return false
    this.ring.visible = false
    run.breakSeal()
    return true
  }

  update(run,dt,leftovers=false) {
    const eye = this.eye, t=run.elapsed
    this.pulse = Math.max(0,this.pulse-dt*5)
    this.wildlife?.animate(t)
    this.target = this.guide = null
    let best = Infinity
    eye.getWorldDirection(this.direction)
    for (const meal of this.meals) {
      if (meal.hp<=0) continue
      const {mesh,k} = meal
      meal.flash = Math.max(0,meal.flash-2*dt)
      meal.radius = radius[k]*(.46+.54*Math.sqrt(meal.hp/meal.max))*(1-meal.flash*.28)
      const r = meal.radius
      this.placeMeal(meal,run)
      mesh.scale.set(r,r,-r)
      const delta = mesh.position.clone().sub(eye.position)
      const distance = delta.length()
      if (distance < r*1.03+.1) eye.position.addScaledVector(delta.normalize(),distance-r*1.03-.1)
    }
    for (const meal of this.meals) {
      if (meal.hp<=0) continue
      const delta = meal.mesh.position.clone().sub(eye.position)
      const depth = delta.dot(this.direction)
      const chord = (.85*meal.radius)**2 - delta.lengthSq() + depth*depth
      meal.distance = depth>0 && chord>=0 ? depth-Math.sqrt(chord) : Infinity
      if (meal.distance < (this.target?.distance ?? Infinity)) this.target = meal
      if (!run.ready(meal.k)) continue
      let cost = delta.length()
      if (!(run.flavors & (1<<meal.k))) cost-=40
      if (meal.k===3) cost += leftovers ? 100 : -100
      if (cost<best) { best=cost; this.guide=meal }
    }
    for (const meal of this.meals) {
      const uniforms = meal.mesh.material.userData
      uniforms.flash.value=meal.flash + (meal===this.target ? .2 : 0)
      uniforms.tint.value=run.ready(meal.k) && !(meal.k===3 && run.shielded) ? 1 : .6
    }
    this.ring.visible=run.shielded
    if (run.shielded) {
      const angle = (run.stage*71+run.phase*95-50)*radians
      this.ring.position.set(14*Math.sin(angle),5.5+2.5*Math.sin(t*.6+run.phase),-14*Math.cos(angle))
      this.ring.lookAt(eye.position)
      this.ring.rotateZ(t*.65)
      this.ring.material.userData.flash.value=.38+.22*Math.sin(t*6)
      this.guide = {mesh:this.ring, name:'Tide ring'}
    }
    eye.fov = 72 + Math.min(25,run.mass)*.2 + this.velocity.length()*.32 + (run.frenzy>0?5:0)-6*this.pulse
    eye.updateProjectionMatrix()
    this.background.material.uniforms.time.value=t
    this.background.position.copy(eye.position)
    this.fins.forEach((fin,i)=>{
      const side = i===0 ? -1 : 1
      fin.position.set(side*(.092*eye.aspect+.002*Math.cos(t*2+side)-this.pulse*.046),
        -.108+.003*Math.sin(t*2+side)+this.pulse*.014,-.15)
      fin.rotation.z=side*(.05*Math.cos(t*2)-.17*this.pulse)
    })
    for (const crumb of this.crumbs) {
      if (!crumb.visible) continue
      const p = Math.min(1,(t-crumb.start)/crumb.duration)
      crumb.visible = p<1
      crumb.position.copy(crumb.origin).addScaledVector(crumb.velocity,4*p*(1-p))
      crumb.position.lerp(eye.position,p*p)
      crumb.rotation.x+=dt*6
      crumb.scale.setScalar(crumb.size*(1-p))
    }
  }

  chomp(run) {
    const meal = this.target
    if (!meal || !run.ready(meal.k) || meal.distance>run.reach) return null
    const damage = meal.k===3 ? run.strike() : run.power
    if (!damage) return null
    const point = this.eye.position.clone().addScaledVector(this.direction,meal.distance)
    const local = meal.mesh.worldToLocal(point.clone())
    const {cuts,count} = meal.mesh.material.userData
    const size = T.MathUtils.clamp(.97*Math.sqrt(run.power/meal.max),.21,.68)
    const existing = cuts.value.slice(0,count.value).find(c=>local.distanceToSquared(c)<c.w)
    if (existing) existing.w+=size*size
    else {
      cuts.value[Math.min(count.value,11)].set(local.x,local.y,local.z,size*size)
      count.value = Math.min(12,count.value+1)
    }
    this.pulse = 1
    meal.hp = Math.max(0,meal.hp-damage)
    meal.flash = .3
    for (let i=0; i<(meal.hp?9:18); ++i) {
      const crumb = this.crumbs[this.cursor++ % 54]
      crumb.visible = true
      crumb.start = run.elapsed
      crumb.duration = .34 + Math.random()*.2
      crumb.size = .032 * meal.distance
      crumb.origin = point
      crumb.velocity = new T.Vector3().randomDirection().addScaledVector(up,.35).multiplyScalar(meal.distance*.14)
      crumb.material.color.setHex([0x89fff5,0xffbd45,0xff7953][i%3])
    }
    meal.mesh.visible = meal.hp>0
    return meal
  }

  marker() {
    if (!this.guide || this.guide===this.target) return null
    const p = this.guide.mesh.position.clone()
    const behind = p.clone().sub(this.eye.position).dot(this.direction)<0
    p.project(this.eye)
    if (!behind && Math.abs(p.x)<.16 && Math.abs(p.y)<.14) p.y=.28
    const scale = Math.max(1,Math.abs(p.x)/.76,Math.abs(p.y)/.62)
    return { x:behind?(p.x>0?10:90):50+50*p.x/scale, y:50+(behind?50:-50)*p.y/scale }
  }

  render() { this.renderer.render(this.scene,this.eye) }
}
