# BEYOND EARTH: PROXIMA

## 1. Game Concept

**BEYOND EARTH: PROXIMA** is a cinematic science-fiction exploration, survival, and cooperative multiplayer game set on a scientifically inspired version of **Proxima Centauri b** — a tidally locked exoplanet orbiting the red dwarf star Proxima Centauri.

### Core Pillars
- **First-Person Immersion**: Grounded, atmospheric first-person perspective with diegetic HUD elements and cinematic spacecraft opening sequences.
- **Oxygen-Based Survival**: Atmospheric management, suit oxygen reserves, power consumption, and environmental hazards driven by Proxima b's red-dwarf illumination and terminator-zone climate.
- **Scientific Exploration & Discovery**: Field scanning of exoplanet geology, flora/microbial life, and ancient alien artifacts, feeding into a structured research progression.
- **Alien Research Centres & Civilisation**: Investigating abandoned human/research outposts and uncovering remnants of an ancient alien civilisation.
- **Crafting & Base Building**: Resource gathering, modular habitat construction, and life-support infrastructure.
- **Cooperative Multiplayer (Up to 4 Players)**: Drop-in/drop-out co-op designed around shared survival, exploration, and mission objectives (optional free exploration alongside structured missions).

---

## 2. Target Platforms

| Platform | Role | Key Constraints |
| :--- | :--- | :--- |
| **Windows PC** | Primary development & high-fidelity target | DirectX 11/12, full URP post-processing, high-resolution textures & shadows |
| **Android** | Secondary mobile/tablet target | Vulkan / OpenGL ES 3.x, strict draw-call & memory budgets, ASTC texture compression, scalable URP quality tiers, touch/controller input abstraction |

---

## 3. Current Development Status

**Current Phase:** `STEP 01 — Project Foundation` (In Progress / Awaiting Unity Project Initialization)

- **Completed:**
  - Clean modular `Assets/Game/` directory hierarchy established.
  - Scene architecture and intended purposes documented (`MainMenu`, `Spaceship`, `PlanetLanding`, `ResearchCentre`, `AlienCity`).
  - Technical architecture, platform targets, and milestone roadmap defined.
- **Pending / Unverified:**
  - No Unity Editor / Unity Hub installation or existing Unity project (`ProjectSettings/`, `Packages/manifest.json`) was present on this machine at the time of setup.
  - Unity LTS version and URP (`Universal Render Pipeline`) configuration must be initialized/verified in Unity Hub before STEP 02.

---

## 4. Technical Architecture

### Architectural Principles
1. **Modular C# Systems**: Gameplay domains (`Survival`, `Research`, `Inventory`, `Crafting`, `Building`, `Spaceship`, `Missions`, etc.) are isolated under `Assets/Game/Scripts/<Domain>/` with assembly-definition-ready boundaries to prevent circular dependencies.
2. **Data-Driven Configuration**: Configurable game data (oxygen rates, item definitions, crafting recipes, alien lore entries, mission definitions, planet biomes) will live in `ScriptableObject` assets under `Assets/Game/ScriptableObjects/`.
3. **Multiplayer-Ready Separation**:
   - Gameplay state, player input, and simulation logic are separated from rendering/UI so networking (e.g., Unity Netcode for GameObjects) can be layered in later without rewriting core systems.
   - Avoid static/global mutable singletons for player-specific state (prefer scoped services or player-indexed components).
4. **Cross-Platform Performance (PC + Android)**:
   - Target **Universal Render Pipeline (URP)** with separate PC and Android URP Asset quality presets in `Assets/Game/Settings/`.
   - Use object pooling, LODs, baked/mixed lighting where appropriate, and input abstraction (Unity Input System) to support keyboard/mouse, gamepad, and touch controls cleanly.
5. **Clear Naming Conventions**:
   - PascalCase for classes, structs, enums, public methods, properties, and ScriptableObjects.
   - `_camelCase` for private serialized/instance fields; `camelCase` for local variables and parameters.
   - Prefix interfaces with `I` (e.g., `IScannable`, `IInteractable`).

---

## 5. Folder Structure

```text
Assets/
  Game/
    Scenes/             # Game scenes (MainMenu, Spaceship, PlanetLanding, ResearchCentre, AlienCity)
    Scripts/
      Core/             # App bootstrap, service locator/events, game state, scene flow
      Player/           # First-person character controller, interaction, locomotion
      Camera/           # First-person camera, cinematic rigs, FOV/head-bob/effects
      Spaceship/        # Opening spacecraft sequence, cockpit systems, landing/orbit logic
      Planet/           # Proxima Centauri b environment, weather, red-dwarf lighting, hazards
      Survival/         # Oxygen, suit power, temperature, vitals, hazard damage
      Navigation/       # Compass, waypoints, minimap/holo-map, beacons
      Research/         # Scanner tool, flora/mineral/artifact analysis, codex entries
      Aliens/           # Alien civilisation lore, monoliths, tech interactions
      Missions/         # Optional mission tracker, objectives, narrative triggers
      Inventory/        # Player/container inventory, item slots, weight/stacking
      Crafting/         # Recipes, fabricator/workbench logic
      Building/         # Modular base placement, power/oxygen network connections
      AI/               # Drones, wildlife, or autonomous systems
      Multiplayer/      # Network abstractions, lobby/session hooks (deferred until co-op phase)
      UI/               # HUD, diegetic displays, menus, Android touch overlays
      Audio/            # Spatial audio managers, ambient/sfx controllers
    Prefabs/            # Reusable prefabs organized by domain
    Materials/          # URP materials and shader graphs
    Models/             # 3D meshes (characters, props, architecture, spacecraft)
    Textures/           # Source textures and atlases
    Animations/         # Animator controllers and animation clips
    Audio/              # Music, ambience, SFX, voiceovers
    UI/                 # UI Toolkit / UGUI assets, fonts, sprites
    ScriptableObjects/  # Data assets (items, recipes, scan entries, missions, settings)
    Settings/           # URP pipeline assets (PC/Android), input action assets, quality profiles
```

---

## 6. Initial Scene Structure

See [Assets/Game/Scenes/README.md](Assets/Game/Scenes/README.md) for the full scene breakdown.

1. **MainMenu** — Entry point, settings, single-player / co-op lobby entry.
2. **Spaceship** — Cinematic spacecraft opening, orbit over Proxima Centauri b, pre-landing sequence.
3. **PlanetLanding** — Primary surface exploration zone on Proxima Centauri b (survival, scanning, base building).
4. **ResearchCentre** — Abandoned/active human scientific outpost for lore, equipment, and mission progression.
5. **AlienCity** — Ancient alien civilisation ruins, advanced tech, and late-game narrative discoveries.

---

## 7. Development Milestones

- **STEP 01 — Project Foundation** *(Current)*: Folder architecture, scene plan, documentation, Unity URP verification.
- **STEP 02 — Unity URP & Core Bootstrap**: Verify Unity LTS + URP setup, Input System package, PC/Android quality profiles, and `Core` scene-loading bootstrap.
- **STEP 03 — First-Person Astronaut & Camera**: Modular first-person movement, interaction raycast (`IInteractable`), and camera rig.
- **STEP 04 — Survival & Scanner Prototype**: Oxygen/power loop (`Survival`) and field scanner (`Research`) with `ScriptableObject` data.
- **STEP 05 — Spaceship Opening & Planet Landing**: Cinematic spacecraft intro transitioning into `PlanetLanding`.
- **STEP 06 — Inventory, Crafting & Base Building**: Resource loop and modular habitat construction.
- **STEP 07 — ResearchCentre & AlienCity**: Interior/ruin environments, missions, and alien tech discoveries.
- **STEP 08 — Cooperative Multiplayer (4-Player)**: Networked state sync, co-op lobby, shared base/survival systems.
- **STEP 09 — Android Optimization & Cross-Platform Polish**: Touch UI, LODs, ASTC compression, profiling on target hardware.

---

## 8. How to Open and Run the Project

1. Install **Unity Hub** and a supported **Unity LTS** release (recommended: **Unity 6 LTS** or **Unity 2022.3 LTS**) with **Universal Render Pipeline (URP)** and **Android Build Support** (SDK/NDK/OpenJDK) modules.
2. If you have not yet initialized the Unity project files (`ProjectSettings/`, `Packages/`), create a new **3D (URP)** project in Unity Hub and merge/move this `Assets/Game/` structure and `README.md` into its root—or point Unity Hub to this folder once initialized.
3. Open the project in Unity Editor.
4. Verify in **Edit > Project Settings > Graphics** that a `UniversalRenderPipelineAsset` is assigned.
5. Open `Assets/Game/Scenes/MainMenu.unity` (once created in STEP 02) and press **Play**.

---

## 9. Important Technical Decisions

- **Universal Render Pipeline (URP)** is selected over HDRP and Built-in RP because the game targets both **Windows PC** and **Android**, requiring a single scalable pipeline with Shader Graph support and predictable mobile GPU performance.
- **No Premature Networking**: Multiplayer networking is intentionally deferred until single-player core loops are proven, while keeping simulation/state decoupled so co-op integration remains clean.
- **ScriptableObject-First Data**: Game balance, scan logs, recipes, and mission definitions are data-driven to allow rapid iteration without code changes.
