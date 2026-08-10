using UnityEngine;

public class EntityFactory : Singleton<EntityFactory>
{
    private const int MaxSpawnSearchRadius = 5;

    public Building CreateBuilding(BuildingData data, Vector2Int originCell)
    {
        GridManager grid = GameManager.Instance.Grid;
        Vector3 worldPosition = grid.FootprintCenterWorld(originCell, data.FootprintSize);

        GameObject instance = ObjectPoolManager.Instance.Get(data.Prefab, worldPosition, Quaternion.identity);
        Building building = instance.GetComponent<Building>();

        building.Initialize(data, originCell, grid);
        grid.Occupancy.OccupyArea(originCell, data.FootprintSize);

        return building;
    }

    public Unit CreateUnit(UnitData data, Vector3 desiredWorldPosition)
    {
        GridManager grid = GameManager.Instance.Grid;
        Vector3 spawnPosition = FindFreeSpawnPosition(grid, desiredWorldPosition);

        GameObject instance = ObjectPoolManager.Instance.Get(data.Prefab, spawnPosition, Quaternion.identity);
        Unit unit = instance.GetComponent<Unit>();

        unit.Initialize(data, spawnPosition);

        return unit;
    }

    // Barracks always hands us the same fixed spawn point, so producing several units before the
    // first one is given a move order stacks them on top of each other - two solid Rigidbody2D
    // colliders overlapping makes Box2D shove them apart on the next physics step, which looks
    // like a spawned soldier hopping backward for no reason. Search outward in expanding rings for
    // the nearest free cell instead of always returning the exact requested point.
    private static Vector3 FindFreeSpawnPosition(GridManager grid, Vector3 desiredWorldPosition)
    {
        Vector2Int desiredCell = grid.WorldToCell(desiredWorldPosition);

        if (grid.IsAreaFree(desiredCell, Vector2Int.one))
        {
            return desiredWorldPosition;
        }

        for (int radius = 1; radius <= MaxSpawnSearchRadius; radius++)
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

                    if (grid.IsAreaFree(candidate, Vector2Int.one))
                    {
                        return grid.CellToWorldCenter(candidate);
                    }
                }
            }
        }

        return desiredWorldPosition;
    }
}
