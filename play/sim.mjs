// Node 24+, run from project root or docs/play. No browser or npm packages needed.
// node brinebell-sim.mjs --all --upgrade
// node brinebell-sim.mjs --all
// node brinebell-sim.mjs --start=41 --fps=60
// Default follows Find with no purchases. --all seeks leftover meals before a boss.
// --upgrade spends as soon as possible in trait order. Instant aiming and zero menu
// time provide a fast-path benchmark, not a prediction of human completion times.
import { existsSync, readFileSync } from 'node:fs'
import { registerHooks } from 'node:module'
import { pathToFileURL } from 'node:url'

const options = process.argv.slice(2)
function numericOption(name, fallback) {
  const raw = options.find(arg => arg.startsWith(name + '='))
  const value = raw ? Number(raw.slice(name.length + 1)) : fallback
  if (!Number.isFinite(value) || value < 0) throw Error('Invalid ' + name)
  return value
}
const start = numericOption('--start', 0)
const fps = numericOption('--fps', 30)
if (fps < 10) throw Error('Use --fps=10 or higher')
const fullClear = options.includes('--all')
const upgrade = options.includes('--upgrade')
const base = pathToFileURL(process.cwd() + (existsSync('docs/play/ocean.js') ? '/docs/play/' : '/'))
const oceanURL = new URL('ocean.js', base)

// Expose the real mesh decoder and stub the renderer in memory only.
registerHooks({
  load(url, context, next) {
    const loaded = next(url, context)
    if (url !== oceanURL.href) return loaded
    const source = String(loaded.source).replace(/new T\.WebGLRenderer\([^\n]*\)/,
      '{shadowMap: {}, setPixelRatio() {}, setSize() {}}')
    return { ...loaded, source: source + '\nexport { shapes }' }
  }
})
const { Voyage } = await import(new URL('voyage.js', base))
const { Ocean, shapes } = await import(oceanURL)
Object.assign(globalThis, {
  innerWidth: 1200, innerHeight: 800, devicePixelRatio: 1,
  matchMedia: () => ({ matches: false })
})
const read = name => readFileSync(new URL(name, base), 'utf8')
const ocean = new Ocean(null, shapes(read('Sculptures.txt')), JSON.parse(read('models.json')), [0, 1, 2])
const run = new Voyage()
run.elapsed = start
ocean.build(run)

function nextGuide() {
  if (!fullClear || !run.ready(3)) return ocean.guide
  const remaining = ocean.meals.filter(meal => meal.hp > 0 && meal.k < 3)
  const distance = meal => meal.mesh.position.distanceTo(ocean.eye.position)
  remaining.sort((a, b) => distance(a) - distance(b))
  return remaining[0] ?? ocean.guide
}

const dt = 1 / fps
let cooldown = 0, lastProgress = start, diveStart = start
let hits = 0, rings = 0, slots = []
while (!run.finished && run.elapsed - start < 2400) {
  run.tick(dt)
  const guide = nextGuide()
  if (!guide) throw Error('No guide at ' + run.place)
  const distance = guide.mesh.position.distanceTo(ocean.eye.position)
  ocean.eye.lookAt(guide.mesh.position)
  const forward = run.shielded || distance > run.reach * .7 || guide !== ocean.target
  ocean.move(run, dt, { dx: 0, dy: 0, x: 0, forward: Number(forward), fast: true, lift: 0 })
  ocean.update(run, dt)
  if (ocean.breakRing(run)) {
    lastProgress = run.elapsed
    rings++
    continue
  }
  if (run.elapsed - lastProgress > 15) {
    throw Error(JSON.stringify({ stuck: run.place, time: run.elapsed, mass: run.mass,
      slots, guide: guide.name, target: ocean.target?.name, position: ocean.eye.position }))
  }
  cooldown -= dt
  if (cooldown > 0 || run.shielded) continue
  cooldown = run.frenzy > 0 ? .125 : .265
  const meal = ocean.chomp(run)
  if (!meal) continue
  lastProgress = run.elapsed
  if (meal.k === 3) hits++
  if (meal.hp > 0) continue
  run.swallow(meal.slot)
  slots.push(meal.slot)
  if (meal.k === 3) {
    console.log(meal.name, (run.elapsed - diveStart).toFixed(2) + 's',
      'hits', hits, 'levels', run.levels.join('/'), 'pearls', run.pearls,
      'stars', run.stars, 'slots', slots.join(','))
    diveStart = run.elapsed
    hits = 0
    slots = []
    if (!run.finished) ocean.build(run)
  }
  if (upgrade && !run.finished) {
    for (let i = 0; i < run.levels.length; ++i) {
      while (run.buy(i)) { /* Keep buying while this trait is affordable. */ }
    }
  }
}
if (!run.finished) throw Error('Campaign exceeded 2400 simulated seconds')
console.log('Finished', (run.elapsed - start).toFixed(2) + 's',
  'rings', rings, 'stars', run.stars, 'meals', run.eaten, 'pearls', run.pearls)
