using NUnit.Framework;
using UnityEngine;

public class AStarPathfinderTests
{
    private GameObject CreateGrid(int width, int height)
    {
        var go = new GameObject("TestGrid");
        var grid = go.AddComponent<GridManager>();
        grid.width = width;
        grid.height = height;
        grid.cellSize = 1f;

        return go;
    }

    [Test]
    public void FindPath_ReturnsDirectPath_WhenNoObstacles()
    {
        GameObject gridGO = CreateGrid(10, 10);
        var grid = gridGO.GetComponent<GridManager>();

        var path = AStarPathfinder.FindPath(grid, new Vector2Int(0, 0), new Vector2Int(3, 0));

        Assert.IsNotNull(path);
        Assert.AreEqual(new Vector2Int(0, 0), path[0]);
        Assert.AreEqual(new Vector2Int(3, 0), path[path.Count - 1]);

        Object.DestroyImmediate(gridGO);
    }

    [Test]
    public void FindPath_RoutesAroundObstacle_WhenDirectPathBlocked()
    {
        GameObject gridGO = CreateGrid(10, 10);
        var grid = gridGO.GetComponent<GridManager>();

        for (int y = 0; y < 9; y++)
        {
            grid.Occupancy.OccupyArea(new Vector2Int(5, y), Vector2Int.one);
        }

        var path = AStarPathfinder.FindPath(grid, new Vector2Int(0, 5), new Vector2Int(9, 5));

        Assert.IsNotNull(path);

        foreach (Vector2Int cell in path)
        {
            Assert.IsFalse(grid.Occupancy.IsCellOccupied(cell), $"Path should not cross occupied cell {cell}");
        }

        Object.DestroyImmediate(gridGO);
    }

    [Test]
    public void FindPath_ReturnsNull_WhenGoalCompletelyWalledIn()
    {
        GameObject gridGO = CreateGrid(10, 10);
        var grid = gridGO.GetComponent<GridManager>();

        Vector2Int goal = new Vector2Int(5, 5);
        grid.Occupancy.OccupyArea(new Vector2Int(4, 4), new Vector2Int(1, 3));
        grid.Occupancy.OccupyArea(new Vector2Int(6, 4), new Vector2Int(1, 3));
        grid.Occupancy.OccupyArea(new Vector2Int(4, 4), new Vector2Int(3, 1));
        grid.Occupancy.OccupyArea(new Vector2Int(4, 6), new Vector2Int(3, 1));

        var path = AStarPathfinder.FindPath(grid, new Vector2Int(0, 0), goal);

        Assert.IsNull(path);

        Object.DestroyImmediate(gridGO);
    }

    // Regression test: clearance used to check ALL occupants uniformly, so a small cluster of
    // units near a shared spawn point could permanently wall each other in (no cell far enough
    // from every neighbor to satisfy the ring). Units should only need the wider clearance ring
    // to stay clear of buildings - a unit sitting immediately adjacent to another unit shouldn't
    // make that neighboring cell unwalkable.
    [Test]
    public void IsWalkable_ClearanceRing_IgnoresNeighboringUnits()
    {
        GameObject gridGO = CreateGrid(10, 10);
        var grid = gridGO.GetComponent<GridManager>();

        grid.Occupancy.OccupyArea(new Vector2Int(5, 5), Vector2Int.one, OccupantKind.Unit);

        Assert.IsTrue(AStarPathfinder.IsWalkable(grid, new Vector2Int(4, 5), clearance: 1));

        Object.DestroyImmediate(gridGO);
    }

    [Test]
    public void IsWalkable_ClearanceRing_StillBlockedByNeighboringBuilding()
    {
        GameObject gridGO = CreateGrid(10, 10);
        var grid = gridGO.GetComponent<GridManager>();

        grid.Occupancy.OccupyArea(new Vector2Int(5, 5), Vector2Int.one, OccupantKind.Building);

        Assert.IsFalse(AStarPathfinder.IsWalkable(grid, new Vector2Int(4, 5), clearance: 1));

        Object.DestroyImmediate(gridGO);
    }

    [Test]
    public void IsWalkable_ExactCell_BlockedRegardlessOfOccupantKind()
    {
        GameObject gridGO = CreateGrid(10, 10);
        var grid = gridGO.GetComponent<GridManager>();

        grid.Occupancy.OccupyArea(new Vector2Int(5, 5), Vector2Int.one, OccupantKind.Unit);

        Assert.IsFalse(AStarPathfinder.IsWalkable(grid, new Vector2Int(5, 5), clearance: 0));

        Object.DestroyImmediate(gridGO);
    }

    [Test]
    public void FindPath_ReturnsNull_WhenGoalOutOfBounds()
    {
        GameObject gridGO = CreateGrid(5, 5);
        var grid = gridGO.GetComponent<GridManager>();

        var path = AStarPathfinder.FindPath(grid, new Vector2Int(0, 0), new Vector2Int(9, 9));

        Assert.IsNull(path);

        Object.DestroyImmediate(gridGO);
    }
}
