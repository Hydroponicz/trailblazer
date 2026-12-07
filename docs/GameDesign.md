# Trailblazer — Game Design Doc (living draft)

## Decisions so far
- **Setting:** the Soviet Union, roughly 1950s to 1970s. Remote Siberian or taiga regions,
  developed under Five-Year Plan directives.
- **Art style:** as realistic as possible. Assets are made with Meshy, then cleaned up for real-time use.
- **Players:** single player only.

## Pitch
You are the advance crew for a new industrial *kombinat* (combine) in the wilderness. **Your factory makes the
roads, and the roads feed your factory.** Drive heavy vehicles through rough terrain,
lay roads and bridges, and connect raw resource deposits to a growing production
chain. Better roads move more resources, which makes better road materials, which lets
you push further into harder land.

## The twist: why you build roads
In most road-building games the road is the goal. Here the road is **logistics**:
- Ore, timber and stone deposits are scattered across the map.
- Automated haul trucks move resources from deposits to your factory **only on roads you built**.
- Road quality sets truck speed and how much they carry: dirt track → gravel → asphalt → highway.
- Higher-tier road materials (gravel, asphalt, steel bridge beams) come **out of the factory**.
- Each region is a **Five-Year Plan directive** from the ministry: quotas such as
  "deliver 500 t of timber to the railhead" or "connect the mine to the smelter".
  Meeting the plan unlocks the next, harder region and new equipment.

## Progression: by hand → machines → automation
1. **By hand (opening ~20-30 min):** cut a track with shovel and axe, lay timber corduroy
   over mud, and dump gravel from a single truck. It is slow and physical on purpose, so the
   player feels every metre.
2. **Machines:** bulldozer, grader, roller and asphalt paver. The same jobs, done much faster.
3. **Automation:** worker brigades and haul convoys run routes you designed.
   The manual phase makes automation feel earned (like hand-mining early in Satisfactory).
   Rules: keep it short, give it great feedback (deforming mud, visible progress), and
   never make the player do it by hand again once it is automated.

## Core loop
1. **Scout** the region in a vehicle. Find deposits, dangerous terrain and possible routes.
2. **Build** roads and bridges using what you have.
3. **Automate**: place extractors and production buildings, and send trucks along routes.
4. **Upgrade**: the factory produces better materials, so you build better roads and push further.

## Pillars
1. **Terrain matters**: mud, slopes, rivers and cliffs change where a road can go.
2. **The road network is the factory's conveyor belt.** Every road has a purpose.
3. **Hands-on, then automated**: you drive it first, and later your trucks drive it for you.

## Road construction (the core mechanic)
Roads are built the way real roads are: in **layers and stages**, by driving the machines
yourself. Every stage is physical: the terrain really changes, and the material really gets
dumped, spread and pressed. Skipping or rushing a stage is allowed, but the road will be
worse and will fail sooner.

### Stages
| # | Stage | By hand (early game) | With machines | What it does in the game |
|---|---|---|---|---|
| 1 | **Survey** | Walk the route, hammer in stakes | Same, from a survey jeep | Places the road plan: curve, width, target height. Shows slope and cut/fill estimates |
| 2 | **Clearing** | Axe and saw: fell trees, pull stumps | Bulldozer pushes trees and stumps aside | Removes trees and rocks from the corridor. Felled logs are a resource |
| 3 | **Earthworks** (cut and fill) | Shovels, wheelbarrows, slow | Bulldozer and excavator, with dump trucks hauling soil | The terrain is reshaped toward the planned height. Soil you cut can fill a dip elsewhere |
| 4 | **Drainage** | Dig ditches by hand | Excavator ditches, culvert pipes under the road | Without it, rain turns the road to mud and spring melt washes it out |
| 5 | **Compaction** | Hand tamper (tiny areas only) | Roller, several passes | Raises the compaction %. Loose ground sinks and rutts under traffic |
| 6 | **Base layer** | Shovel gravel from a truck | Dump truck, then grader spreads it, then roller | Gravel layer thickness and evenness |
| 7 | **Surface** | Corduroy (logs laid across mud) | Gravel, asphalt (paver and roller), or Soviet **concrete road slabs** laid by crane | Sets the road tier: speed, load limit, durability |

Bridges are a separate, bigger project (log bridge, then timber trestle, then steel beam bridge).

### Road quality
Each short piece of road (about 2 m) tracks its own:
- **Shape**: how closely the ground matches the planned height and camber
- **Compaction %**
- **Layer thickness** (base and surface)
- **Drainage**: connected to a ditch or culvert, or not
- **Wear**: rises with traffic, weather and season

Quality sets truck speed, how much they can carry, and how fast the road wears out.
A **state inspection commission** rates finished roads from one to five stars. Good ratings
count toward the Five-Year Plan and unlock better equipment.

### Seasons and weather
- **Rasputitsa** (spring and autumn mud season): badly drained or badly compacted roads
  turn to mud and become impassable. Well-built ones survive.
- **Winter**: frozen ground is hard to dig, but you can build **ice roads** over frozen rivers and swamps.
- Roads need **maintenance** (grading potholes, clearing snow). Later, road brigades do this for you.

### Keeping it fun, not tedious
- **Satisfying feedback**: soil piles up in front of the blade, the roller leaves a smooth
  shine, gravel pours from the truck, and the stage overlay fills in as you work.
- **Clear guidance**: a colour overlay shows "cut here" (red), "fill here" (blue) and
  "done" (green), so you always know what to do next.
- **Machine assists** that you unlock: grader auto-levelling to the plan, GPS-style
  blade guidance on the dozer. Realism first, but the tedious parts get easier over time.
- **No repeated grind**: once a stage is mechanized or automated (worker brigades), you
  never have to do it by hand again. You plan, and they build.
- **Time compression** for waiting (curing, long hauls).

## Roadmap (one step at a time)
- [x] **Step 1**: project setup, test ground, builder camera
- [x] **Step 2**: terrain: Terrain3D, generator (hills, river valley, base camp), TerrainService height queries
- [x] **Step 3**: ground textures (Poly Haven CC0), slope/valley painting, taiga atmosphere
- [ ] **Step 4**: road survey tool and road data: plan a curved road on the terrain, split into 2 m sections, with a target height profile, slope warnings and a cut/fill overlay
- [ ] **Step 5**: terrain editing at runtime: raise, lower and smooth the ground in the road corridor, with section progress tracked
- [ ] **Step 6**: first drivable vehicle (tracked bulldozer) with a working blade that cuts and pushes soil
- [ ] **Step 7**: dump truck: load, haul and dump soil or gravel; a soil and material system
- [ ] **Step 8**: roller and grader: compaction and base-layer spreading; the road surface appears as you build
- [ ] **Step 9**: clearing: trees (taiga forest), felling, logs as a resource
- [ ] **Step 10**: drainage, mud and weather (rain, the rasputitsa mud season, wear)
- [ ] **Step 11**: by-hand construction for the opening (shovel, axe, corduroy road)
- [ ] **Step 12**: resource deposits, the factory and recipes (gravel, asphalt, concrete slabs)
- [ ] **Step 13**: haul trucks on the road network, then worker brigades (automation)
- [ ] **Step 14**: bridges
- [ ] **Step 15**: UI: build menu, inventory, Five-Year Plan objectives, inspection ratings
- [ ] **Step 16**: save/load
- [ ] **Step 17**: first full region, playtest, polish
- [ ] **Step 18**: Steam integration (achievements, cloud saves), store page, builds

## Open questions
- Exact era (affects vehicles: ZIL-157, GAZ-66, KrAZ-255, DT-75...). Use fictional
  look-alike designs and names on Steam to avoid trademark issues.
- Meshy asset pipeline: decimation, LODs, PBR materials, scale and collision. Check that
  your Meshy plan allows commercial use.
