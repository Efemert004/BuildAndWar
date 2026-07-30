using NUnit.Framework;
using UnityEngine;

public class GridManagerBoundsTests
{
    [Test]
    public void IsInBounds_ReturnsFalse_ForNegativeOrOutOfRangeCells()
    {
        var go = new GameObject("TestGrid");
        var grid = go.AddComponent<GridManager>();
        grid.width = 5;
        grid.height = 5;
        grid.cellSize = 1f;

        Assert.IsFalse(grid.IsInBounds(new Vector2Int(-1, 0)));
        Assert.IsFalse(grid.IsInBounds(new Vector2Int(5, 0)));
        Assert.IsTrue(grid.IsInBounds(new Vector2Int(4, 4)));

        Object.DestroyImmediate(go);
    }

    [Test]
    public void IsAreaFree_ReturnsFalse_WhenFootprintExtendsPastGridEdge()
    {
        var go = new GameObject("TestGrid");
        var grid = go.AddComponent<GridManager>();
        grid.width = 4;
        grid.height = 4;
        grid.cellSize = 1f;

        bool free = grid.IsAreaFree(new Vector2Int(3, 3), new Vector2Int(2, 2));

        Assert.IsFalse(free);

        Object.DestroyImmediate(go);
    }

    [Test]
    public void FootprintCenterWorld_MatchesExpectedOffsetForMultiCellBuilding()
    {
        var go = new GameObject("TestGrid");
        var grid = go.AddComponent<GridManager>();
        grid.width = 10;
        grid.height = 10;
        grid.cellSize = 1f;

        Vector3 center = grid.FootprintCenterWorld(new Vector2Int(0, 0), new Vector2Int(2, 2));

        Assert.AreEqual(new Vector3(1f, 1f, 0f), center);

        Object.DestroyImmediate(go);
    }
}
