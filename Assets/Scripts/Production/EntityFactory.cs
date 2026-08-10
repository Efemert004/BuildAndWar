using UnityEngine;

public class EntityFactory : Singleton<EntityFactory>
{
    private const int MinimumAlternateSpawnDistance = 2;

    public Building CreateBuilding(BuildingData data, Vector2Int originCell)
    {
        GridManager grid = GameManager.Instance.Grid;
        Vector3 worldPosition = grid.FootprintCenterWorld(originCell, data.FootprintSize);

        GameObject instance = ObjectPoolManager.Instance.Get(data.Prefab, worldPosition, Quaternion.identity);
        Building building = instance.GetComponent<Building>();

        building.Initialize(data, originCell, grid);
        grid.Occupancy.OccupyArea(originCell, data.FootprintSize, OccupantKind.Building);

        return building;
    }

    public Unit CreateUnit(UnitData data, Vector3 desiredWorldPosition)
    {
        GridManager grid = GameManager.Instance.Grid;
        Vector2Int footprint = UnitFootprintCells(data, grid.cellSize);

        if (!TryFindFreeSpawnPosition(grid, desiredWorldPosition, footprint, out Vector3 spawnPosition))
        {
            Debug.LogWarning($"{data.DisplayName} could not be produced: there is no free spawn area on the grid.");
            return null;
        }

        GameObject instance = ObjectPoolManager.Instance.Get(data.Prefab, spawnPosition, Quaternion.identity);
        Unit unit = instance.GetComponent<Unit>();

        unit.Initialize(data, spawnPosition);

        return unit;
    }

    // Mirrors UnitMover.FootprintSizeCells, but computed from the prefab asset directly (before any
    // instance exists) so the spawn-point search below can reserve the same area the unit will
    // actually claim once UnitMover.ClaimCurrentCell runs post-spawn.
    private static Vector2Int UnitFootprintCells(UnitData data, float cellSize)
    {
        if (data.Prefab == null || !data.Prefab.TryGetComponent(out BoxCollider2D prefabCollider))
        {
            return Vector2Int.one;
        }

        Vector2 worldSize = prefabCollider.size * Unit.VisualScale;
        const float CellRoundingTolerance = 0.0001f;
        int width = Mathf.Max(1, Mathf.CeilToInt(worldSize.x / cellSize - CellRoundingTolerance));
        int height = Mathf.Max(1, Mathf.CeilToInt(worldSize.y / cellSize - CellRoundingTolerance));

        return new Vector2Int(width, height);
    }

    // Barracks always hands us the same fixed spawn point, so producing several units before the
    // first one is given a move order stacks them on top of each other - two solid Rigidbody2D
    // colliders overlapping makes Box2D shove them apart on the next physics step, which looks
    // like a spawned soldier hopping backward for no reason. Search outward in expanding rings for
    // the nearest free cell instead of always returning the exact requested point. The area checked
    // at each candidate matches the unit's real footprint (centered the same way
    // UnitMover.OccupyFootprint centers it), not just the single cell it's centered on - otherwise
    // two units with a footprint wider than 1 cell could still end up with overlapping bounds.
    private static bool TryFindFreeSpawnPosition(
        GridManager grid,
        Vector3 desiredWorldPosition,
        Vector2Int footprint,
        out Vector3 spawnPosition)
    {
        Vector2Int desiredCell = grid.WorldToCell(desiredWorldPosition);

        if (IsSpawnAreaFree(grid, desiredCell, footprint))
        {
            // Spawn at the cell centre even when the authored spawn offset lies on a cell edge.
            // Otherwise the occupancy map and the physical collider describe different areas.
            spawnPosition = grid.CellToWorldCenter(desiredCell);
            return true;
        }

        // Keep expanding around the building's preferred spawn point until the whole grid has
        // been considered. A fixed radius made production fall back onto the occupied point when
        // a large barracks or a group of idle soldiers filled that small neighbourhood.
        int maxHorizontalDistance = Mathf.Max(
            Mathf.Abs(desiredCell.x),
            Mathf.Abs(desiredCell.x - (grid.width - 1)));
        int maxVerticalDistance = Mathf.Max(
            Mathf.Abs(desiredCell.y),
            Mathf.Abs(desiredCell.y - (grid.height - 1)));
        int maxRadius = Mathf.Max(maxHorizontalDistance, maxVerticalDistance);

        for (int radius = MinimumAlternateSpawnDistance; radius <= maxRadius; radius++)
        {
            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    if (Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)) != radius)
                    {
                        continue;
                    }

                    Vector2Int candidate = desiredCell + new Vector2Int(dx, dy);

                    if (IsSpawnAreaFree(grid, candidate, footprint))
                    {
                        spawnPosition = grid.CellToWorldCenter(candidate);
                        return true;
                    }
                }
            }
        }

        spawnPosition = default;
        return false;
    }

    private static bool IsSpawnAreaFree(GridManager grid, Vector2Int centerCell, Vector2Int footprint)
    {
        return grid.IsAreaFree(FootprintOrigin(centerCell, footprint), footprint);
    }

    private static Vector2Int FootprintOrigin(Vector2Int centerCell, Vector2Int footprint)
    {
        return centerCell - new Vector2Int(footprint.x / 2, footprint.y / 2);
    }
}
