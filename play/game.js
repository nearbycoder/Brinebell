import { Ocean } from './ocean.js'
import { Voyage, guardians, food, traits, threshold, maxLevel, storageKey } from './voyage.js'

const ui = Object.fromEntries([...document.querySelectorAll('[id]')].map(el => [el.id, el]))
const canvas = document.querySelector('canvas')
const title = document.querySelector('h1')
// Start from the primary pointer, then follow whichever pointer the player actually uses.
let touch = matchMedia('(pointer:coarse)').matches
document.body.classList.toggle('touch', touch)
let run = Voyage.load()
let ocean, page = 'title', audio, muted = false, cooldown = 0, toastUntil = 0
const keys = new Set()
const fingers = new Map()
let stickX = 0, stickY = 0, dx = 0, dy = 0
ui.music.volume = .46

function note(frequency, length = .13, end = frequency * 1.35) {
  if (!audio || muted) return
  const osc = audio.createOscillator(), gain = audio.createGain()
  const t = audio.currentTime
  osc.frequency.setValueAtTime(frequency, t)
  osc.frequency.exponentialRampToValueAtTime(end, t + length)
  gain.gain.setValueAtTime(.001,t)
  gain.gain.linearRampToValueAtTime(.23,t+.012)
  gain.gain.exponentialRampToValueAtTime(.001,t+length)
  osc.connect(gain).connect(audio.destination)
  osc.start()
  osc.stop(t+length)
}

function toast(message) {
  ui.toast.textContent = message
  toastUntil = run.elapsed + 2.15
}

function journal() {
  ui.summary.textContent = run.pearls + ' pearls   ·   ' + run.eaten + ' meals   ·   ' + run.stars + ' / 27 stars'
  ui.book.replaceChildren()
  traits.forEach((trait,i) => {
    const button = document.createElement('button')
    const max = run.levels[i] === maxLevel
    button.textContent = trait + ' ' + run.levels[i] + '/' + maxLevel + '  ·  ' + (max ? 'Max' : run.cost(i) + ' pearls')
    button.disabled = max || run.pearls < run.cost(i)
    button.onclick = () => {
      if (run.buy(i)) {
        note(530,.27,1060)
        run.save()
        journal()
      }
    }
    ui.book.append(button)
  })
  food.slice(0,9).forEach((_,index) => {
    const i = (index % 3) * 4 + Math.floor(index / 3)
    const item = document.createElement('span')
    item.textContent = run.found(i) ? food[i] : '???'
    ui.book.append(item)
  })
  guardians.forEach((name,i)=>{
    const item = document.createElement('span')
    const stars = (run.medals >> (i*3)) & 7
    item.textContent = i<=run.route ? name : 'Locked'
    item.className = i===run.route ? 'active' : 'guardian'
    const rating = document.createElement('small')
    rating.textContent = [1,2,4].map(bit=>stars & bit ? '★' : '☆').join(' ')
    item.append(rating)
    ui.book.append(item)
  })
  const help = document.createElement('div')
  help.textContent = 'Earn a star for beating the guardian, chaining three flavors, and finishing all 19 meals in a dive.'
  ui.book.append(help)
}

function releaseControls() {
  fingers.clear()
  keys.clear()
  dx = dy = stickX = stickY = 0
  ui.stick.firstElementChild.style.transform = ''
}

const controlsHelp = () => touch
  ? 'Swim with the pad and drag to look around. Hold Bite to eat. Find points to your next meal.'
  : 'WASD to swim, mouse to aim. Hold left click to bite and right click to find food. Space rises, C dives and Shift sprints. Tab opens upgrades.'

function lockPointer() {
  if (!touch && canvas.requestPointerLock) {
    canvas.requestPointerLock()?.catch(()=>toast('Drag to aim · E to bite'))
  }
}

function usePointer(type) {
  const next = type !== 'mouse'
  if (next === touch) return
  touch = next
  document.body.classList.toggle('touch', touch)
  releaseControls()
  if (page === 'title') ui.summary.textContent = 'Eat your way from the reef to the moon.\n' + controlsHelp()
  else if (page === 'pause') ui.summary.textContent = controlsHelp()
  else if (page === 'dive') {
    if (touch) document.exitPointerLock?.()
    else lockPointer()
  }
}

function menu(next) {
  page = next
  releaseControls()
  document.exitPointerLock?.()
  ui.music.pause()
  ui.hud.hidden = true
  ui.menu.hidden = false
  ui.menu.classList.toggle('overlay', next !== 'title')
  ui.start.hidden = ui.sound.hidden = false
  ui.book.hidden = next !== 'journal'
  ui.log.hidden = next !== 'pause' && next !== 'won'
  ui.reset.hidden = next !== 'pause'
  ui.start.textContent = 'Resume'
  title.textContent = 'Brinebell'
  ui.summary.textContent = controlsHelp()
  if (next === 'title') {
    ui.start.textContent = run.eaten ? 'Continue dive' : 'Dive in'
    ui.summary.textContent = 'Eat your way from the reef to the moon.\n' + ui.summary.textContent
  } else if (next === 'journal') {
    title.textContent = 'Dive log'
    ui.start.textContent = run.finished ? 'Back' : 'Resume'
    journal()
  } else if (next === 'won') {
    title.textContent = 'Moon devoured!'
    ui.summary.textContent = 'You swallowed the Bell Moon in ' + Math.round(run.elapsed) + ' seconds.\n' +
      run.eaten + ' meals   ·   ' + run.stars + ' of 27 stars'
    ui.start.textContent = 'Dive again'
  } else if (next === 'stale') {
    title.textContent = 'Dive updated'
    ui.summary.textContent = 'Another tab changed your saved voyage.'
    ui.start.textContent = 'Load latest dive'
  } else if (next === 'confirm') {
    title.textContent = 'Start over?'
    ui.summary.textContent = 'A new dive replaces your saved voyage.'
    ui.start.textContent = 'Start over'
    ui.reset.textContent = 'Keep my dive'
    ui.reset.hidden = false
  } else {
    title.textContent = 'Paused'
    ui.reset.textContent = 'New dive'
  }
}

function resume() {
  if (page === 'stale' || run.outdated) {
    run = Voyage.load()
    ocean.build(run)
    cooldown = toastUntil = 0
  } else if (page === 'won' || page === 'confirm') {
    run.reset()
    run.save()
    ocean.build(run)
    cooldown = toastUntil = 0
  }
  if (run.finished) return menu('won')
  page = 'dive'
  ui.menu.hidden = true
  ui.hud.hidden = false
  audio ??= window.AudioContext ? new AudioContext() : null
  audio?.resume()
  if (!muted) ui.music.play().catch(()=>{})
  lockPointer()
  if (!run.eaten) toast('Try the Citrus Pearl')
}

ui.start.onclick = resume
ui.sound.onclick = () => {
  muted = !muted
  ui.sound.textContent = muted ? 'Sound off' : 'Sound on'
}
ui.reset.onclick = () => menu(page === 'confirm' ? 'pause' : 'confirm')
ui.pause.onclick = () => menu('pause')
ui.journal.onclick = ui.log.onclick = () => menu('journal')

addEventListener('keydown', e => {
  if (!ocean || e.repeat) return
  if (e.code === 'Tab' && (page === 'dive' || page === 'journal')) {
    e.preventDefault()
    if (page === 'dive') menu('journal')
    else resume()
  } else if (page === 'dive') {
    if (['Escape','KeyP'].includes(e.code)) menu('pause')
    else keys.add(e.code)
  } else if (e.code === 'Escape' && page === 'journal') {
    menu(run.finished ? 'won' : 'pause')
  }
})
addEventListener('keyup',e=>keys.delete(e.code))
addEventListener('blur',()=>{ if (page === 'dive') menu('pause') })
addEventListener('pagehide',()=>{
  if (page === 'dive' || page === 'pause' || page === 'journal') run.save()
})
addEventListener('storage',e=>{
  if (e.key !== storageKey && e.key !== null) return
  if (ocean && page !== 'title' && page !== 'stale' && run.outdated) menu('stale')
})
document.addEventListener('pointerlockchange',()=>{
  if (!document.pointerLockElement && page === 'dive' && !touch) menu('pause')
})
addEventListener('contextmenu',e=>e.preventDefault())

function aim(e) {
  const finger = fingers.get(e.pointerId)
  if (finger?.id === 'stick') {
    const box = ui.stick.getBoundingClientRect()
    const x = e.clientX - box.left - box.width/2, y = e.clientY - box.top - box.height/2
    const scale = Math.max(box.width*.3,Math.hypot(x,y))
    stickX = x/scale
    stickY = -y/scale
    ui.stick.firstElementChild.style.transform = 'translate(' + (stickX*70) + '%, ' + (-stickY*70) + '%)'
  } else if (finger?.id === 'look') {
    dx += (e.clientX-finger.x)*.0045
    dy += (e.clientY-finger.y)*.0045
    finger.x = e.clientX
    finger.y = e.clientY
  }
}
addEventListener('pointerdown',e=>{
  usePointer(e.pointerType)
  if (page !== 'dive' || ['pause','journal'].includes(e.target.id)) return
  const id = e.target.closest('button')?.id ?? 'look'
  if (e.pointerType === 'mouse' && id === 'look' && document.pointerLockElement) return
  fingers.set(e.pointerId,{id,x:e.clientX,y:e.clientY})
  aim(e)
})
addEventListener('pointermove',aim)
function release(e) {
  if (fingers.get(e.pointerId)?.id === 'stick') {
    stickX = stickY = 0
    ui.stick.firstElementChild.style.transform = ''
  }
  fingers.delete(e.pointerId)
}
addEventListener('pointerup',release)
addEventListener('pointercancel',release)
addEventListener('mousemove',e=>{
  if (document.pointerLockElement && page === 'dive') {
    dx += e.movementX*.0025
    dy += e.movementY*.0025
  }
})
addEventListener('mousedown',e=>{
  if (page === 'dive' && !touch) keys.add('Mouse'+e.button)
})
addEventListener('mouseup',e=>keys.delete('Mouse'+e.button))
const pressed = code => Number(keys.has(code))
const held = id => [...fingers.values()].some(f=>f.id===id)

function bite() {
  cooldown = run.frenzy > 0 ? .125 : .265
  const meal = ocean.chomp(run)
  if (!meal) return
  note(235,.11,58)
  if (meal.hp) {
    if (meal.k===3 && run.shielded) {
      run.save()
      note(240,.45,680)
      toast('Shield up! Find the golden ring')
    }
    return
  }
  const payout = run.swallow(meal.slot)
  const saved = run.save()
  if (run.finished) {
    note(330,.9,1320)
    menu('won')
  } else if (meal.k === 3) {
    ocean.build(run)
    toast('Dive ' + (run.route+1) + ' · ' + run.place)
    note(285,.75,1140)
  } else {
    note(540+meal.k*130,.22)
    toast(meal.name + '   +' + payout + (payout===1?' pearl':' pearls'))
  }
  if (saved) return
  if (run.outdated) menu('stale')
  else toast('Storage unavailable · progress lasts this session')
}

function hud() {
  const meal = ocean.target
  ui.place.textContent = run.place
  ui.mass.textContent = 'Dive ' + (run.route+1) + '/9   ·   Mass ' + run.mass + '/' + run.goal
  ui.growth.max = run.goal
  ui.growth.value = run.mass
  ui.journal.textContent = run.pearls + ' pearls · Log' + (touch?'':' [Tab]')
  ui.chain.textContent = run.frenzy > 0 ? '2× Frenzy!  ' + Math.ceil(run.frenzy) + 's'
    : 'Flavors  ' + [1,2,4].filter(bit=>run.flavors & bit).length + '/3' +
      (run.chainTime > 0 ? '  ·  ' + Math.ceil(run.chainTime)+'s' : '')
  if (run.elapsed >= toastUntil) ui.toast.textContent = ''
  ui.target.hidden = !meal
  const ready = meal && run.ready(meal.k) && !(meal.k===3 && run.shielded)
  ui.cross.classList.toggle('ready', Boolean(ready && meal.distance <= run.reach))
  if (meal) {
    ui.name.textContent = meal.name
    ui.hp.max = meal.max
    ui.hp.value = meal.hp
    const required = meal.k===3 ? run.goal : threshold[meal.k]
    if (meal.k===3 && run.shielded) ui.hint.textContent = 'Shield up'
    else if (!ready) ui.hint.textContent = run.mass < required
      ? 'Needs ' + required + ' mass' : 'Eat a ' + food[run.stage*4+2]
    else if (meal.distance > run.reach) ui.hint.textContent = 'Swim closer'
    else ui.hint.textContent = touch ? 'Hold Bite' : 'Hold left click'
  }
  const marker = (held('track') || pressed('Mouse2') || pressed('KeyF') || run.ready(3)) && ocean.marker()
  ui.marker.hidden = !marker
  if (marker) {
    ui.marker.textContent = ocean.guide.name
    ui.marker.style.left = marker.x+'%'
    ui.marker.style.top = marker.y+'%'
  }
  if (run.shielded) ui.goal.textContent = 'Swim through the tide ring to break the shield'
  else if (run.ready(3)) ui.goal.textContent = run.guardian + '   ·   Phase ' + (run.seals+1) + '/' + (run.locks+1)
  else if (run.mass >= run.goal) ui.goal.textContent = 'Find a ' + food[run.stage*4+2]
  else ui.goal.textContent = 'Grow to ' + run.goal + ' mass  ·  ' + (touch ? 'Hold Find' : 'Hold F to find food')
}

let lastTime = performance.now()
function frame(now) {
  const dt = Math.min(.1,(now-lastTime)/1000)
  lastTime = now
  if (page === 'dive') {
    run.tick(dt)
    ocean.move(run,dt,{
      dx,dy,x:stickX+pressed('KeyD')-pressed('KeyA'),
      forward:stickY+pressed('KeyW')-pressed('KeyS'),
      lift:pressed('Space')-pressed('KeyC')+held('up')-held('down'),
      fast:Math.hypot(stickX,stickY)>.96 || pressed('ShiftLeft') || pressed('ShiftRight')
    })
    dx = dy = 0
    ocean.update(run,dt,held('track') || pressed('Mouse2') || pressed('KeyF'))
    if (ocean.breakRing(run)) {
      note(350,.32,1250)
      toast('Shield broken! Double bite force')
      run.save()
    }
    cooldown -= dt
    if (cooldown <= 0 && (held('bite') || pressed('Mouse0') || pressed('KeyE'))) bite()
    ocean.render()
    hud()
  }
  requestAnimationFrame(frame)
}

async function boot() {
  ocean = await Ocean.load(canvas)
  ocean.build(run)
  ocean.render()
  addEventListener('resize',()=>ocean.resize())
  menu(run.finished ? 'won' : 'title')
  requestAnimationFrame(frame)
}
boot().catch(error=>{
  console.error(error)
  ui.summary.textContent = 'The reef could not load. Check your connection and enable WebGL, then reload.'
})
