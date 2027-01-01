export const realms = ['Citrus Shoals', 'The Hanging Sea', 'Starwater']
export const routes = [
  'Citrus Shoals', 'Kelp Switchbacks', 'Honeycomb Reef',
  'The Hanging Sea', 'Sugar Jetstream', 'Sunset Spires',
  'Starwater', 'Gravity Garden', 'Lunar Crown'
]
export const guardians = [
  'Mango Puff', 'Macaron Crab', 'Conch Cake',
  'Cocoa Zeppelin', 'Honey Wyvern', 'Bell Palace',
  'Prism Ray', 'Eclipse Engine', 'Bell Moon'
]
export const maxLevel = 6
export const food = [
  'Citrus Pearl', 'Berry Clam', 'Sun Urchin', 'Conch Cake',
  'Cloud Plum', 'Kite Melon', 'Garden Tart', 'Bell Palace',
  'Comet Drop', 'Gas Peach', 'Starfruit Sun', 'Bell Moon'
]
export const traits = ['Bite force', 'Reach', 'Swim speed']
export const threshold = [0, 4, 11, 25]
export const radius = [.74, 1.15, 1.86, 3.85]
export const shoal = [
  [0,4,-9.6], [-3,3,-9], [3,4.7,-8], [-4,5,-5], [4.5,2,-4], [0,2,-3], [-9,6,0], [9,4,2],
  [-1,4.8,-4], [3,6,0], [-6,3,1], [8,7,-4], [-10,8,5], [10,3,7],
  [-2,3,3], [6,5,6], [-6,7,7], [0,9,0], [0,6,12]
]
const energy = [1, 2, 4, 8]
export const kind = slot => slot < 8 ? 0 : slot < 14 ? 1 : slot < 18 ? 2 : 3
export const storageKey = 'brinebell.web.v1'

export class Voyage {
  // Keep the exact stored value outside the JSON, including pre-campaign saves.
  #snapshot = null
  stage = 0
  leg = 0
  medals = 0
  bossDamage = 0
  seals = 0
  chained = false
  pearls = 0
  discoveries = 0
  eaten = 0
  levels = [0,0,0]
  cleared = 0
  elapsed = 0
  frenzy = 0
  chainTime = 0
  flavors = 0

  static load() {
    const run = new Voyage()
    try {
      run.#snapshot = localStorage.getItem(storageKey)
      const data = JSON.parse(run.#snapshot)
      if (!data) return run
      if (data.leg === undefined) {
        Object.assign(data,{leg:0,medals:0,bossDamage:0,seals:0,chained:false})
        if (data.stage === 2 && (data.cleared & (1<<18))) {
          Object.assign(data,{leg:2,bossDamage:76,seals:3})
        }
      }
      for (const key of ['stage','pearls','discoveries','eaten','cleared','flavors','leg','medals','bossDamage','seals']) {
        if (!Number.isSafeInteger(data[key]) || data[key] < 0) return run
      }
      if (data.stage > 2 || data.discoveries >= 4096 || data.cleared >= 524288 ||
          data.leg > 2 || data.medals >= 1<<27 || typeof data.chained !== 'boolean' ||
          data.eaten > 171 || data.flavors > 7 || !Array.isArray(data.levels) || data.levels.length !== 3 ||
          data.levels.some(n => !Number.isInteger(n) || n < 0 || n > maxLevel)) return run
      for (const key of ['elapsed','chainTime','frenzy']) {
        if (!Number.isFinite(data[key]) || data[key] < 0) return run
      }
      for (const key of Object.keys(run)) run[key] = data[key]
      if (run.gone(18) && !run.finished || run.bossDamage > run.health(3) ||
          run.gone(18) !== (run.bossDamage === run.health(3)) || run.seals > run.phase ||
          run.phase-run.seals > 1 || run.bossDamage && !run.ready(3)) return run.reset()
      for (let i = 0; i < shoal.length; ++i) {
        if (run.gone(i) && (!run.ready(kind(i)) || !run.found(run.stage * 4 + kind(i)))) return run.reset()
      }
    } catch { return run.reset() }
    return run
  }

  reset() {
    // Reset the gameplay fields but retain the checkpoint this tab can replace.
    return Object.assign(this, new Voyage())
  }

  get outdated() {
    try { return localStorage.getItem(storageKey) !== this.#snapshot }
    catch { return false }
  }

  save() {
    try {
      if (this.outdated) return false
      const next = JSON.stringify(this)
      localStorage.setItem(storageKey, next)
      this.#snapshot = next
    }
    catch { return false }
    return true
  }

  get mass() {
    let sum = 0
    for (let i = 0; i < 18; i++) if (this.gone(i)) sum += energy[kind(i)]
    return sum
  }

  get route() { return this.stage * 3 + this.leg }
  get place() { return routes[this.route] }
  get guardian() { return guardians[this.route] }
  get goal() { return 25 + this.leg*4 }
  get locks() { return this.leg + 1 }
  get phase() { return Math.min(this.locks, Math.floor(this.bossDamage*(this.locks+1)/this.health(3))) }
  get shielded() { return this.phase > this.seals }
  get stars() { return this.medals.toString(2).split('1').length-1 }
  get finished() { return this.route === 8 && this.gone(18) }
  get power() { return (this.levels[0]+1) * (this.frenzy > 0 ? 2 : 1) }
  get reach() { return 4.6 + .85 * this.levels[1] + Math.min(this.goal, this.mass) * .075 }
  get speed() { return 5.2 + .85 * this.levels[2] + (this.frenzy > 0 ? 2 : 0) }
  health(k) { return [2,4,7,12][k] + (k===3 ? this.route*19 : this.route*(k+1)) }
  found(i) { return !!(this.discoveries & (1 << i)) }
  gone(i) { return !!(this.cleared & (1 << i)) }
  ready(k) { return k===3 ? this.finished || (this.mass>=this.goal && !!(this.cleared & (15<<14))) : this.mass >= threshold[k] }
  cost(i) { return [6,14,24,36,50,68][this.levels[i]] ?? 0 }

  strike() {
    if (!this.ready(3) || this.shielded || this.finished) return 0
    const stop = Math.ceil(this.health(3)*(this.seals+1)/(this.locks+1))
    const damage = Math.min(this.power,stop-this.bossDamage)
    this.bossDamage += damage
    return damage
  }

  breakSeal() {
    if (!this.shielded) return
    this.seals++
    this.frenzy = Math.max(this.frenzy,3)
  }

  buy(i) {
    if (this.levels[i] >= maxLevel || this.pearls < this.cost(i)) return false
    this.pearls -= this.cost(i)
    this.levels[i]++
    return true
  }

  tick(dt) {
    this.elapsed += dt
    this.frenzy = Math.max(0, this.frenzy - dt)
    this.chainTime = Math.max(0, this.chainTime - dt)
    if (!this.chainTime) this.flavors = 0
  }

  swallow(slot) {
    const k = kind(slot)
    if (this.gone(slot) || !this.ready(k) || (k===3 && this.bossDamage<this.health(3))) return 0
    const payout = energy[k] * (this.frenzy > 0 ? 2 : 1)
    this.cleared |= 1 << slot
    this.discoveries |= 1 << (this.stage*4+k)
    this.pearls += payout
    this.eaten++
    if (k === 3) {
      const award = 1 | (this.chained ? 2 : 0) | (this.cleared === (1<<19)-1 ? 4 : 0)
      this.medals |= award << (this.route*3)
      if (!this.finished) {
        if (++this.leg === 3) { this.leg=0; this.stage++ }
        this.bossDamage = this.seals = 0
        this.chained = false
        this.cleared = this.flavors = this.frenzy = this.chainTime = 0
      }
    } else {
      this.flavors |= 1 << k
      this.chainTime = 12
      if (this.flavors === 7) {
        this.flavors = this.chainTime = 0
        this.frenzy = 10
        this.chained = true
      }
    }
    return payout
  }
}
