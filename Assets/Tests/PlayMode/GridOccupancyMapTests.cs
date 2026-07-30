using NUnit.Framework;
using UnityEngine;

public class GridOccupancyMapTests
{
    [Test]
    public void IsAreaFree_ReturnsTrue_WhenNothingOccupied()
    {
        var map = new GridOccupancyMap();

        Assert.IsTrue(map.IsAreaFree(new Vector2Int(0, 0), new Vector2Int(2, 2)));
    }

    [Test]
    public void OccupyArea_BlocksOverlappingArea()
    {
        var map = new GridOccupancyMap();
        map.OccupyArea(new Vector2Int(0, 0), new Vector2Int(2, 2));

        Assert.IsFalse(map.IsAreaFree(new Vector2Int(1, 1), new Vector2Int(2, 2)));
    }

    [Test]
    public void FreeArea_UnblocksPreviouslyOccupiedCells()
    {
        var map = new GridOccupancyMap();
        map.OccupyArea(new Vector2Int(0, 0), new Vector2Int(2, 2));

        map.FreeArea(new Vector2Int(0, 0), new Vector2Int(2, 2));

        Assert.IsTrue(map.IsAreaFree(new Vector2Int(0, 0), new Vector2Int(2, 2)));
    }

    [Test]
    public void IsAreaFree_DoesNotFalsePositiveOnAdjacentNonOverlappingArea()
    {
        var map = new GridOccupancyMap();
        map.OccupyArea(new Vector2Int(0, 0), new Vector2Int(2, 2));

        Assert.IsTrue(map.IsAreaFree(new Vector2Int(2, 0), new Vector2Int(2, 2)));
    }
}
