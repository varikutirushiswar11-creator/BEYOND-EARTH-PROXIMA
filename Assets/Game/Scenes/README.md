# Scene Architecture — BEYOND EARTH: PROXIMA

This document defines the initial 5-scene structure under `Assets/Game/Scenes/`.
Actual `.unity` scene files are intentionally **not** generated until the Unity Editor & URP version are verified in STEP 02.

---

## Planned Scenes

| # | Scene Name | Intended Purpose |
| :--- | :--- | :--- |
| 1 | `MainMenu` | Application entry point. Hosts title visuals, graphics/audio/control settings (PC & Android), save/load selection, and future 4-player co-op lobby UI. |
| 2 | `Spaceship` | Cinematic opening sequence aboard the orbital vessel approaching Proxima Centauri b. Introduces diegetic cockpit/suit systems, narrative briefing, and transition to planetary descent. |
| 3 | `PlanetLanding` | Primary open exploration and survival zone on Proxima Centauri b. Features red-dwarf lighting, oxygen/hazard survival, resource gathering, scientific scanning, and modular base building. |
| 4 | `ResearchCentre` | Human scientific outpost (abandoned or partially powered). Focused on environmental storytelling, equipment upgrades, data logs, and structured mission objectives. |
| 5 | `AlienCity` | Ancient alien civilisation ruins and subterranean/monolithic structures. Hosts advanced scanning discoveries, alien technology interactions, and late-game narrative progression. |

---

## Scene Management Guidelines

- **Build Settings Order**: `MainMenu` will occupy build index `0`.
- **Additive Loading**: Large planetary zones or persistent UI/core managers may use additive scene loading (`LoadSceneMode.Additive`) in later steps to keep transitions seamless and memory-bounded on Android.
- **Self-Contained Lighting**: Each scene will maintain its own URP lighting/volume profile tailored to its atmosphere (orbital starlight, Proxima b red-dwarf twilight, sterile interior, or bioluminescent alien ruins).
