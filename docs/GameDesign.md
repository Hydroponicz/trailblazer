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

## Roadmap (one step at a time)
- [x] **Step 1**: project setup, test ground, builder camera
- [x] **Step 2**: terrain: Terrain3D, generator (hills, river valley, base camp), TerrainService height queries
- [x] **Step 3**: ground textures (Poly Haven CC0), slope/valley painting, taiga atmosphere
- [ ] **Step 4**: road tool: click points to draw a spline road that conforms to the terrain
- [ ] **Step 5**: drivable vehicle (VehicleBody3D) with mud and slope handling
- [ ] **Step 6**: resource deposits and extractors
- [ ] **Step 7**: haul trucks that follow the road network (pathfinding on a road graph)
- [ ] **Step 8**: factory buildings and recipes (ore → gravel/asphalt/beams)
- [ ] **Step 9**: road tiers and bridges using factory output
- [ ] **Step 10**: UI: build menu, inventory, objectives
- [ ] **Step 11**: save/load
- [ ] **Step 12**: first full region, playtest, polish
- [ ] **Step 13**: Steam integration (achievements, cloud saves), store page, builds

## Open questions
- Exact era (affects vehicles: ZIL-157, GAZ-66, KrAZ-255, DT-75...). Use fictional
  look-alike designs and names on Steam to avoid trademark issues.
- Meshy asset pipeline: decimation, LODs, PBR materials, scale and collision. Check that
  your Meshy plan allows commercial use.
