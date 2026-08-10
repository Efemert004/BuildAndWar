using System.Collections.Generic;
using UnityEngine;

public enum OccupantKind
{
    Building,
    Unit
}

public class GridOccupancyMap
{
    private readonly Dictionary<Vector2Int, OccupantKind> occupants = new Dictionary<Vector2Int, OccupantKind>();

    public bool IsCellOccupied(Vector2Int cell)
    {
        return occupants.ContainsKey(cell);
    }

    // Pathfinding clearance rings only need to stay clear of buildings - they're permanent solid
    // obstacles a unit must actually route around. Other units are mobile and packed together
    // near a shared spawn point; requiring a wide clearance ring against them too let a small
    // cluster of units permanently wall each other in with nowhere to path to.
    public bool IsCellOccupiedByBuilding(Vector2Int cell)
    {
        return occupants.TryGetValue(cell, out OccupantKind kind) && kind == OccupantKind.Building;
    }

    public bool IsAreaFree(Vector2Int origin, Vector2Int size)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                if (occupants.ContainsKey(origin + new Vector2Int(x, y)))
                {
                    return false;
                }
            }
        }

        return true;
    }

    public void OccupyArea(Vector2Int origin, Vector2Int size, OccupantKind kind = OccupantKind.Building)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                occupants[origin + new Vector2Int(x, y)] = kind;
            }
        }
    }

    public void FreeArea(Vector2Int origin, Vector2Int size)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                occupants.Remove(origin + new Vector2Int(x, y));
            }
        }
    }
}
