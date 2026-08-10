# BuildAndWar

A 2D real-time strategy demo built for the **Panteon Games Game Developer take-home assignment**. Place buildings on a grid, produce soldiers, and command them to move and fight with A*-based pathfinding.

For a deeper dive into why each system is designed the way it is (grid occupancy, pathfinding clearance, spawn deconfliction, pooling, etc.), see [`NASIL_CALISIYOR.md`](NASIL_CALISIYOR.md).

## Getting started

1. Open the project with **Unity 6000.3.18f1** via Unity Hub.
   - The assignment spec asks for Unity 2021 LTS; this project was built and tested on 6000.3.18f1 (the only editor version available while developing it).
2. Open `Assets/Scenes/SampleScene.unity`.
3. Press Play.

## Controls

- **Left-click** a unit or building to select it.
- **Left-click** a building icon in the production menu, then **left-click** a grid cell to place it. Invalid placement (out of bounds, overlapping something) is shown in red.
- **Right-click** to cancel an in-progress placement.
- With a Barracks selected, its producible unit icons appear in the info panel — click one to spawn a soldier (instant, unlimited production).
- With a soldier selected, **right-click** a grid cell to move there, or **right-click** an enemy unit/building to attack it. Soldiers path around obstacles automatically and re-route if the path gets blocked mid-move.

## Buildings and units

| Building | HP | Produces units |
|---|---|---|
| Barracks | 100 | Yes |
| Power Plant | 50 | No |
| Watchtower | 75 | No |
| Wall | 40 | No |

| Soldier | HP | Attack damage |
|---|---|---|
| Soldier 1 | 10 | 10 |
| Soldier 2 | 10 | 5 |
| Soldier 3 | 10 | 2 |

Units and buildings are destroyed once their HP reaches 0.

## Architecture

- **OOP / SOLID**: `SelectableDamageableEntity` is the shared base for `Building` and `Unit`; behavior is split across small interfaces (`ICommandable`, `IAttacker`, `IDamageable`, `ISelectable`, `IUnitProducer`) so systems depend on capabilities rather than concrete types.
- **Factory pattern**: `EntityFactory` centralizes building/unit spawning, including spawn-position deconfliction.
- **Singleton pattern**: a generic `Singleton<T>` base backs the manager classes (`GameManager`, `EntityFactory`, `ObjectPoolManager`, `SelectionManager`, `PlayerCommandController`, etc.).
- **Object pooling**: `ObjectPoolManager` recycles GameObjects (units, buildings, projectiles, explosions, UI list items) instead of repeated Instantiate/Destroy calls; `RecyclingScrollView` applies the same idea to the production menu for an infinitely-scrollable list with a fixed number of live cells.
- **MVC-ish UI**: UI is split into controllers (`InfoPanelController`, `ProductionMenuController`) that hold logic and views (`InfoPanelView`, `ProductionMenuItemView`) that only touch UI components.
- **Events & coroutines**: health, selection, and scroll changes are pushed via C# events; movement, attacking, and VFX are driven by coroutines (`UnitMover`, `Soldier.AttackRoutine`, `Explosion`, `Projectile`).
- **Pathfinding**: `AStarPathfinder` is a grid A* implementation with a binary min-heap open set and per-unit clearance so multi-cell units path around obstacles without clipping through them.
- **Rendering**: the ground is a single `Tilemap` (not per-cell GameObjects) and sprites share an atlas, keeping the project well under the 20 SetPass call budget.

## Project structure

```
Assets/Scripts/
  Buildings/      Building, ProductionBuilding, Barracks, PlainBuilding
  Combat/         Health, Projectile, Explosion, and their pooled managers
  Core/           GameManager, GridManager, GridOccupancyMap, Singleton<T>
  Data/           ScriptableObject definitions for buildings and units
  Interfaces/     ICommandable, IAttacker, IDamageable, ISelectable, IUnitProducer
  Movement/       UnitMover (grid-aware movement, occupancy, re-pathing)
  Pathfinding/    AStarPathfinder, PathNode
  Placement/      BuildingPlacementController, PlacementGhost
  Production/     EntityFactory, ObjectPoolManager
  Selection/      SelectionManager, PlayerCommandController
  UI/             Controllers, Views, RecyclingScrollView, CollapsiblePanel
  Units/          Unit, Soldier
```

## Tests

PlayMode tests live under `Assets/Tests/PlayMode` and cover pathfinding, movement/occupancy, combat, spawning, and UI recycling. Run them from Unity's **Test Runner** window (`Window > General > Test Runner`), or headlessly:

```
Unity -batchmode -nographics -projectPath . -runTests -testPlatform PlayMode -quit
```
