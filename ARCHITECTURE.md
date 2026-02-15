## Dungeoneer Architecture & Implementation Plan

### 1. Purpose
Dungeoneer is a sprite-based, isometric tower-defense game built on MonoGame. This document translates the original architecture notes into an action-oriented plan that guides implementation, testing, and future feature work.

### 2. Product & Technical Goals
- Deliver modular dungeon encounters composed from reusable room tiles.
- Enable pixel-level sprite manipulation at runtime (lighting, recolors, outlines, status effects) without perceptible frame drops.
- Build an Entity-Component-System (ECS) core that favors composition, memory locality, and easy unit testing.
- Maintain a deterministic tick/timeline that allows global speed modifiers (slow/normal/fast).
- Keep the project reusable for future MonoGame efforts by enforcing clear layering, dependency inversion, and automated tests.

### 3. High-Level System Overview
| Layer | Responsibilities | Primary Tech |
| --- | --- | --- |
| Presentation | Rendering pipeline, UI, post-processing, input to commands | MonoGame, custom render helpers |
| Gameplay Core | ECS (entities, components, systems), tick scheduler, state machines, pathfinding | Custom C# ECS | 
| Content/Data | Dungeon tile set, enemy definitions, tower stats, wave scripts | JSON/Scriptable configs |
| Tooling | Debug overlays, hot-reload hooks, profiling dashboards | Diagnostics + optional ImGui layer |

### 4. Entity-Component-System Design
- **Entity model**: immutable `EntityId` (hash) plus a `ComponentMask`/`HashSet<Type>` for quick membership checks.
- **Component inheritance**: limited to shallow specialization (e.g., `RenderComponent -> AnimatedRenderComponent`). Favor composition over deep trees.
- **Component pools**: per-type `ArrayPool`/`StructArray` storing dense data for cache-friendly iteration. Pools expose `Borrow/Return` APIs for reuse.
- **Systems**: iterate over filtered entity sets by intersecting component masks. Example pipelines:
  - `TransformSystem` → `PhysicsSystem` → `PathingSystem` → `CombatSystem` → `RenderSystem`.
- **Registration**: Use a `SystemRegistry` to declare execution order and to inject shared services (renderer, asset cache, input router).
- **Testing hooks**: every system takes deterministic inputs (delta time, component pools) so unit tests can run without MonoGame context.

### 5. Rendering Pipeline Plan
1. **Render Graph Setup**
	- Stage assets via `ContentManager` wrappers that support hot reload for spritesheets and normal maps.
	- Maintain layered `SpriteBatch` passes: background tiles, interactive props, units, overlays, UI.
2. **Isometric Grid Rendering**
	- Precompute tile world coordinates and depth-sorting keys (row + column) to guarantee seamless outlines.
	- Use `RenderComponent` data to reference tile indices, color modifiers, and normal-map handles.
3. **Dynamic Sprite Modification**
	- Implement a `PixelModifier` shader pipeline for recolors/outlines and a `LightingPass` using sprite-space normal maps (ref: https://www.youtube.com/watch?v=UavoVWHrebM).
4. **Post-Processing**
	- Add configurable passes (bloom, vignette) that can be toggled per scene for performance testing.
5. **Diagnostics**
	- Provide an overlay to visualize draw-call counts, batch switches, and GPU frame time for optimization.

### 6. Tick & Time Management
- Global `TickService` emits discrete ticks (e.g., 60 per second). Systems subscribe and receive `tickDelta`.
- Speed controls scale `tickDelta` but leave physics and animation deterministic.
- Render interpolation uses accumulator-based approach to smooth between ticks.

### 7. UI & Input Strategy
- **Input abstraction**: channel keyboard/mouse (and future controller) input into command objects consumed by systems.
- **UI toolkit**: lightweight retained-mode UI for HUD + menus with support for:
  - Resolution scaling & safe zones.
  - 9-slice widgets and icon fonts.
  - Cursor-state feedback for build/target modes.
- **Testing**: decouple UI logic from MonoGame draw calls via view-models that can be snapshot-tested.

### 8. Grid & Dungeon Composition
- Author dungeon rooms as tilemaps stored in JSON; each tile references art, collision flags, and metadata (spawn points, interactables).
- Compose full dungeons by stitching room definitions with seamless transitions (matching tile edges, reusing autotiling rules).
- Maintain a `GridService` that converts between tile coordinates and isometric screen coordinates, ensuring consistent snapping for placement and pathing.

### 9. Scene & State Management
- Scene stack abstraction with explicit loading/unloading lifecycle.
- Core scenes: `Boot`, `MainMenu`, `DungeonRun`, `Editor`, `Diagnostics`.
- Each scene owns its ECS world and can serialize/deserialize state for pause/resume or save slots.

### 10. Pathfinding & AI
- Grid-based A* pathfinding with heuristics tuned for isometric cost (diagonal + axial). Cache nav-mesh per room.
- Enemy AI state machines consume path nodes and emit desired movement/attack actions processed by systems.
- Future optimization: hierarchical pathfinding between rooms and flow-field support for swarms.

### 11. Testing & Tooling Approach
- **Unit tests**: component lifecycle, systems (with test doubles), grid math, pathfinding algorithms.
- **Integration tests**: scripted waves run headless to validate tick determinism and outcome.
- **Profiling hooks**: instrumentation for ECS update durations and render passes to catch regressions early.

### 12. Implementation Roadmap
| Phase | Focus | Definition of Done |
| --- | --- | --- |
| 1. Engine Foundations | ECS core, tick service, content pipeline bootstrap | Entities spawn/despawn, systems run deterministically, sample scene renders static tiles |
| 2. Gameplay Slice | Towers, enemies, projectile + damage systems, basic UI | Playable encounter with win/lose, responsive HUD, build UI |
| 3. Polish & Advanced Features | Dynamic lighting, scene stack, tooling, expanded content | Lighting pass stable, editor scene exports rooms, profiling overlay active |

### 13. Risks & Open Questions
- **UI toolkit choice**: evaluate custom solution vs. integrating existing MonoGame UI libraries.
- **Asset workflow**: automate sprite/normal-map export from art tools to avoid manual packing.
- **Legacy reuse**: audit https://github.com/GooberGabe/dungeoneer-legacy for transferable enemy/tower configs without inheriting architectural baggage.

### 14. Next Steps
1. Spike a minimal ECS prototype with 2–3 components and one render system.
2. Stand up the tick service and prove time-speed adjustments with automated tests.
3. Implement the base render passes (tiles + units) and verify dynamic recolor shader hooks.
4. Draft the UI/input abstraction and plug into the ECS command bus.
5. Begin documenting JSON schemas for dungeon tiles and entity archetypes.

