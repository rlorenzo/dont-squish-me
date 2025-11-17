# Don't Squish Me - Development Backlog

## Sprint 1: Core Polish (Next 2 Weeks)

### High Priority
- [ ] **ENV-001**: Create basic kitchen environment with primitive meshes
  - Table (scaled cube)
  - Chairs (simple geometry)
  - Cabinets (box colliders)
  - Floor with proper scale reference

- [ ] **VR-001**: Implement proper XR Origin rig setup
  - Configure tracked pose driver
  - Set up hand tracking visualization
  - Add controller models

- [ ] **HAPTIC-001**: Add haptic feedback
  - Swatter hit vibration
  - Spray activation rumble
  - Fly dash pulse
  - Near-miss warning

- [ ] **AUDIO-001**: Implement spatial audio
  - 3D positioned fly buzz
  - Human footstep detection range
  - Swatter whoosh sound
  - Impact effects

### Medium Priority
- [ ] **UI-001**: Create world-space VR UI panels
  - Role selection panel
  - Health/stamina bars
  - Timer display
  - Detection warning indicators

- [ ] **FX-001**: Particle effects polish
  - Spray cone visualization
  - Hit spark effects
  - Crumb collection sparkle
  - Death effect

- [ ] **PERF-001**: Performance optimization pass
  - Object pooling for particles
  - LOD setup for distant objects
  - Occlusion culling configuration
  - Physics layer matrix optimization

## Sprint 2: Gameplay Features (Weeks 3-4)

### Fly Enhancements
- [ ] **FLY-001**: Compound eye post-processing effect
  - Fish-eye distortion shader
  - Chromatic aberration
  - Limited color perception

- [ ] **FLY-002**: Buzz decoy ability
  - Create sound distraction
  - 5 second duration
  - 30 second cooldown

- [ ] **FLY-003**: Freeze/stealth mode
  - Reduce visual profile
  - Mute buzz sound
  - Slower movement while active

### Human Enhancements
- [ ] **HUMAN-001**: Tool switching system
  - Quick swap between swatter and spray
  - Visual tool holsters
  - Hand-specific tool assignment

- [ ] **HUMAN-002**: Detection UI improvements
  - Sound wave visualization
  - Direction indicator for buzzing
  - Heat map of recent fly activity

## Sprint 3: Maps and Content (Weeks 5-6)

### Environment
- [ ] **MAP-001**: Kitchen detail pass
  - Appliances (microwave, toaster)
  - Sink and faucet
  - Window with outdoor view
  - Light fixtures

- [ ] **MAP-002**: Interactive elements
  - Opening cabinet doors
  - Moveable small objects
  - Light switches
  - Water effects

- [ ] **CRUMB-001**: Crumb variety
  - Different sizes
  - Various food types
  - Point values
  - Special golden crumb

### Hiding Spots
- [ ] **HIDE-001**: Variety of cover types
  - Under appliances
  - Inside cabinets
  - Behind objects
  - Ceiling corners

## Sprint 4: Networking Polish (Weeks 7-8)

### Multiplayer
- [ ] **NET-001**: Steam lobby integration
  - Create public/private lobbies
  - Friend invites
  - Lobby browser

- [ ] **NET-002**: Network reconciliation
  - Smooth fly movement interpolation
  - Swatter hit validation
  - Spray cone sync

- [ ] **NET-003**: Anti-cheat basics
  - Server-authoritative hit detection
  - Speed hack prevention
  - Position validation

### Social Features
- [ ] **SOCIAL-001**: Match history
  - Win/loss tracking
  - Statistics per role
  - Recent matches list

- [ ] **SOCIAL-002**: Simple leaderboard
  - Fastest fly survival
  - Most crumbs collected
  - Quickest human victory

## Future Features (Post-MVP)

### AI Mode
- [ ] **AI-001**: Bot human player
  - Patrol patterns
  - Sound investigation
  - Vision cone behavior

- [ ] **AI-002**: Bot fly player
  - Crumb pathfinding
  - Evasion patterns
  - Random flight behavior

### Multiple Fly Species
- [ ] **SPECIES-001**: House Fly (Default)
  - Balanced stats
  - Standard abilities

- [ ] **SPECIES-002**: Fruit Fly
  - Smaller size
  - Faster flight
  - Lower health

- [ ] **SPECIES-003**: Horsefly
  - Larger size
  - Higher health
  - Slower speed
  - Can attack back

### Additional Maps
- [ ] **MAP-BATH**: Bathroom arena
  - Mirror reflections
  - Water hazards
  - Smaller space

- [ ] **MAP-GARAGE**: Garage environment
  - Large open space
  - Vehicle obstacles
  - Power tools

- [ ] **MAP-GARDEN**: Outdoor garden
  - Natural lighting changes
  - Plant obstacles
  - Wind effects

### Progression System
- [ ] **PROG-001**: XP and leveling
  - Role-specific progression
  - Unlock abilities
  - Cosmetic rewards

- [ ] **PROG-002**: Unlockable tools
  - Electric swatter
  - Bug vacuum
  - Trap placement

- [ ] **PROG-003**: Cosmetics
  - Fly skins
  - Swatter decorations
  - Human hand customization

## Technical Debt

### Code Quality
- [ ] Add XML documentation to all public methods
- [ ] Implement dependency injection
- [ ] Add error handling and logging
- [ ] Create integration tests

### Performance
- [ ] Profile memory allocation
- [ ] Optimize garbage collection
- [ ] Reduce draw calls
- [ ] Implement LOD system

### Accessibility
- [ ] Color-blind modes
- [ ] Adjustable text size
- [ ] Audio descriptions
- [ ] One-handed control options
- [ ] Seated play mode

## Bug Fixes (Known Issues)

- [ ] Fly can clip through thin walls
- [ ] Spray particles don't follow nozzle rotation perfectly
- [ ] Desktop mode camera can see through objects when close
- [ ] Network player interpolation stutters at high latency
- [ ] Timer doesn't pause properly on disconnect

## Documentation Needs

- [ ] API documentation generation
- [ ] Architecture decision records
- [ ] Performance budgets document
- [ ] Multiplayer netcode guide
- [ ] Asset creation guidelines

---

**Priority Legend**:
- 🔴 Critical (Blocking)
- 🟠 High (Important for MVP)
- 🟡 Medium (Nice to have)
- 🟢 Low (Future enhancement)

**Status Legend**:
- [ ] Not started
- [~] In progress
- [x] Completed
- [!] Blocked
