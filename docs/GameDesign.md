# Trailblazer — Game Design Doc (living draft)

## Pitch
You are the advance crew for an automated frontier factory. **Your factory makes the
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
- Each region ends at an objective (for example: reach the next valley's deposits, or
  build a route to a launch site or rail head) that unlocks the next, harder region.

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
- [ ] **Step 2**: terrain (heightmap and noise hills) with collision
- [ ] **Step 3**: road tool: click points to draw a spline road that conforms to the terrain
- [ ] **Step 4**: drivable vehicle (VehicleBody3D) with mud and slope handling
- [ ] **Step 5**: resource deposits and extractors
- [ ] **Step 6**: haul trucks that follow the road network (pathfinding on a road graph)
- [ ] **Step 7**: factory buildings and recipes (ore → gravel/asphalt/beams)
- [ ] **Step 8**: road tiers and bridges using factory output
- [ ] **Step 9**: UI: build menu, inventory, objectives
- [ ] **Step 10**: save/load
- [ ] **Step 11**: first full region, playtest, polish
- [ ] **Step 12**: Steam integration (achievements, cloud saves), store page, builds

## Open questions
- Setting: realistic frontier (1950s-style construction), or an alien or colony planet?
- Single player only, or co-op later? (Co-op has to be planned early.)
- Art style: low-poly stylized (fast to make solo) or realistic?
