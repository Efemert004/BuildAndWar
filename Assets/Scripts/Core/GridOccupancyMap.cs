using System.Collections.Generic;
using UnityEngine;

public class GridOccupancyMap
{
    private readonly HashSet<Vector2Int> occupiedCells = new HashSet<Vector2Int>();

    public bool IsCellOccupied(Vector2Int cell)
    {
        return occupiedCells.Contains(cell);
    }

    public bool IsAreaFree(Vector2Int origin, Vector2Int size)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                if (occupiedCells.Contains(origin + new Vector2Int(x, y)))
                {
                    return false;
                }
            }
        }

        return true;
    }

    public void OccupyArea(Vector2Int origin, Vector2Int size)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                occupiedCells.Add(origin + new Vector2Int(x, y));
            }
        }
    }

    public void FreeArea(Vector2Int origin, Vector2Int size)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                occupiedCells.Remove(origin + new Vector2Int(x, y));
            }
        }
    }
}
