# Don't Squish Me - VR Asymmetric Multiplayer POC

A proof-of-concept VR game where one player hunts as a Human while the other evades as a Fly. Built for PC VR using OpenXR and SteamVR.

## Overview

**Don't Squish Me** is an asymmetric multiplayer game:
- **Human Player**: Uses room-scale VR to hunt the fly with a swatter and spray
- **Fly Player**: Flies at insect scale, collects crumbs, and tries to survive

## Requirements

### Software
- Unity 2022.3 LTS or newer
- SteamVR Runtime
- OpenXR compatible VR headset (Quest via Link, Valve Index, HTC Vive, etc.)

### Hardware
- VR headset with motion controllers
- Mid-range GPU (GTX 1070 / RTX 2060 or better)
- 16GB RAM recommended

## Installation

### 1. Clone the Repository
```bash
git clone <repository-url>
cd DontSquishMe
```

### 2. Open in Unity
1. Open Unity Hub
2. Click "Add" and select the `DontSquishMe` folder
3. Open the project with Unity 2022.3 LTS

### 3. Install Required Packages
Unity should automatically install packages from the manifest. If not:
1. Window → Package Manager
2. Ensure these are installed:
   - OpenXR Plugin (1.9.1+)
   - XR Interaction Toolkit (2.5.2+)
   - Input System (1.7.0+)
   - Netcode for GameObjects (1.7.1+)

### 4. Configure OpenXR
1. Edit → Project Settings → XR Plug-in Management
2. Enable "OpenXR" for Standalone
3. Under OpenXR Settings:
   - Add "Oculus Touch Controller Profile" or your controller profile
   - Add "HTC Vive Controller Profile" if applicable
   - Enable "Eye Gaze Interaction Profile" (optional)

### 5. Configure SteamVR
1. Launch SteamVR
2. Ensure your headset is connected and tracking
3. In Unity, the XRSetupBootstrap will automatically detect SteamVR

## Project Structure

```
DontSquishMe/
├── Assets/
│   ├── Scenes/
│   │   ├── BootScene.unity         # Lobby and role selection
│   │   └── MatchScene.unity        # Game arena
│   ├── Scripts/
│   │   ├── Core/                   # Game management
│   │   ├── Gameplay/               # Player controllers, tools
│   │   ├── Networking/             # Multiplayer sync
│   │   ├── XR/                     # VR setup and input
│   │   ├── UI/                     # HUD and menus
│   │   ├── Audio/                  # Sound management
│   │   ├── Editor/                 # Dev tools and cheats
│   │   └── Tests/                  # Unit and play mode tests
│   ├── Prefabs/                    # Player and object prefabs
│   ├── Settings/                   # Input actions, configs
│   └── Resources/                  # Runtime-loaded assets
├── Packages/                       # Package dependencies
└── ProjectSettings/                # Unity project settings
```

## Running the Game

### In Unity Editor
1. Open `Assets/Scenes/BootScene`
2. Press Play
3. The XR system will initialize automatically
4. Select your role (Human or Fly)
5. Click "Start Match" to load the game

### Desktop Fallback Mode
If no VR headset is detected:
- Uses standard mouse/keyboard controls
- WASD for movement
- Mouse for camera
- Left-click for primary action
- Press ESC to toggle cursor lock

### Testing Both Roles Locally
1. Run two instances of the build
2. One player hosts, one joins using session ID
3. Or use single player with role selection

## Controls

### Human (VR)
- **Room Movement**: Physical walking in play space
- **Left Thumbstick**: Short dash
- **Right Trigger**: Swing swatter
- **Left Trigger**: Spray can
- **Menu Button**: Pause

### Fly (VR)
- **Left Thumbstick**: Pitch and yaw (flight direction)
- **Right Thumbstick**: Roll and snap turn
- **Left A Button**: Dash burst
- **Right Grip**: Land/Take off
- **Menu Button**: Pause

### Desktop (Debug)
- **WASD**: Movement
- **Mouse**: Look
- **Left Shift**: Sprint
- **Left Click**: Primary action
- **ESC**: Pause/Unlock cursor

## Game Rules

### Win Conditions
- **Human Wins**: Kill the fly before time expires
- **Fly Wins**:
  - Survive until the timer runs out, OR
  - Collect enough crumbs and return to nest

### Gameplay
- Round timer: 3 minutes (configurable)
- Fly has limited health (1-2 swatter hits fatal)
- Spray slows and damages fly over time
- Fly has stamina for flight
- Crumbs scattered around the kitchen
- Hiding spots provide cover from detection

## Configuration

### Game Balance (GameConfig ScriptableObject)
Located in `Assets/Resources/GameConfig.asset`:

```csharp
// Round Settings
roundDuration = 180f;        // 3 minutes
crumbsToWin = 5;

// Fly Settings
flyMaxHealth = 100f;
flyMoveSpeed = 2f;
flyDashCooldown = 3f;
flyStaminaMax = 100f;

// Human Tools
swatterDamage = 60f;         // 2 hits to kill
sprayDamagePerSecond = 25f;
spraySlowMultiplier = 0.5f;
```

## Developer Tools

### Cheat Keys (Development Build)
- **F1**: Toggle invulnerability
- **F2**: Refill spray pressure
- **F3**: Spawn crumb at camera
- **F4**: Teleport fly to next point
- **F5**: Swap roles
- **F6**: Restart match
- **F7**: Add 30 seconds to timer
- **F8**: End round immediately
- **F12**: Toggle performance meter

### Debug HUD
Shows:
- FPS counter
- Current role
- Session ID
- Network ping
- Game state

## Networking

### Local Testing
1. Run the game in Unity Editor
2. Build a standalone player
3. Host in one instance, join in another

### Session Flow
1. Boot Scene → Role Selection
2. Host creates session (generates ID)
3. Client joins with session ID
4. Both players select different roles
5. Both click "Ready"
6. Host starts match

## Performance Targets
- **Target FPS**: 90 (VR standard)
- **Frame Budget**: 11.1ms
- Object pooling for particles
- Optimized collision layers
- Baked lighting where possible

## Known Limitations (POC)
- No host migration
- Limited to 2 players
- Basic placeholder art
- No persistent progression
- Simplified audio

## Building for Distribution

### Standalone Build
1. File → Build Settings
2. Add scenes: BootScene (0), MatchScene (1)
3. Target Platform: Windows
4. Click Build

### Steam Distribution
1. Configure Steamworks SDK (not included)
2. Set up Steam app ID
3. Enable SteamNetworkingSockets transport
4. Build and upload to Steam

## Troubleshooting

### XR Not Initializing
- Check SteamVR is running
- Verify OpenXR settings in Project Settings
- Check console for loader errors
- Try restarting Unity

### Poor Performance
- Lower quality settings
- Check for duplicate cameras
- Verify object pooling is active
- Profile with Unity Profiler

### Networking Issues
- Check firewall settings
- Verify NetworkManager configuration
- Test with localhost first

## Next Steps (Backlog)

### Priority 1: Core Polish
- [ ] Add proper 3D models for kitchen environment
- [ ] Implement haptic feedback for VR controllers
- [ ] Add more varied hiding spots
- [ ] Polish spray particle effects
- [ ] Add near-miss audio feedback

### Priority 2: Gameplay Features
- [ ] AI practice mode (bot Human/Fly)
- [ ] Additional fly abilities (decoy buzz, freeze)
- [ ] More tool options for Human
- [ ] Procedural crumb placement
- [ ] Multiple kitchen layouts

### Priority 3: Multiplayer
- [ ] Steam lobby integration
- [ ] Match history/leaderboards
- [ ] Spectator mode
- [ ] Voice chat support
- [ ] Rematch voting

### Priority 4: Content
- [ ] Multiple fly species (different abilities)
- [ ] Unlockable tools and cosmetics
- [ ] Additional maps (bathroom, garage, etc.)
- [ ] Seasonal events
- [ ] Tutorial level

### Priority 5: Technical
- [ ] Dedicated server support
- [ ] Cloud save integration
- [ ] Analytics and telemetry
- [ ] Localization support
- [ ] Accessibility options

## Code Architecture

### Namespaces
- `DSM.Core`: Game state, events, configuration
- `DSM.Gameplay`: Player controllers, tools, mechanics
- `DSM.Networking`: Multiplayer sync and lobbies
- `DSM.XR`: VR setup and input handling
- `DSM.UI`: HUD, menus, world-space canvases
- `DSM.Audio`: Sound management and mixing
- `DSM.Editor`: Development tools and cheats

### Key Patterns
- Singleton managers (RoleManager, MatchManager)
- Event-driven communication (GameEvents)
- ScriptableObject configuration
- Component-based player systems
- NetworkVariable synchronization

## Testing

### Run Unit Tests
1. Window → General → Test Runner
2. Select "Edit Mode" tab
3. Click "Run All"

### Run Play Mode Tests
1. Open Test Runner
2. Select "Play Mode" tab
3. Click "Run All"
4. Tests will run in isolated scenes

## Contributing

1. Fork the repository
2. Create a feature branch
3. Follow existing code conventions
4. Add tests for new features
5. Submit pull request

## License

This is a proof-of-concept project for educational purposes.

## Credits

Built with:
- Unity 2022.3 LTS
- OpenXR Plugin
- XR Interaction Toolkit
- Netcode for GameObjects
- TextMeshPro

---

**Note**: This is a POC/prototype. Production deployment requires additional polish, testing, and optimization.
