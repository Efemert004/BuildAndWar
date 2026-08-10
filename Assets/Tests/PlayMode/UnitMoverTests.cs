using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class UnitMoverTests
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

    [UnityTest]
    public IEnumerator MoveTo_MovesUnitTowardTarget_AndStopsWhenArrived()
    {
        GameObject gridGO = CreateGrid(10, 10);
        var grid = gridGO.GetComponent<GridManager>();

        var unitGO = new GameObject("Unit");
        var mover = unitGO.AddComponent<UnitMover>();

        Vector2Int targetCell = new Vector2Int(3, 0);
        mover.MoveTo(targetCell, grid, 100f);

        Assert.IsTrue(mover.IsMoving);

        float timeout = 3f;
        float elapsed = 0f;

        while (mover.IsMoving && elapsed < timeout)
        {
            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        Assert.IsFalse(mover.IsMoving);

        Vector3 expected = grid.CellToWorldCenter(targetCell);
        float distance = Vector3.Distance(unitGO.transform.position, expected);
        Assert.Less(distance, 0.05f);

        Object.DestroyImmediate(gridGO);
        Object.DestroyImmediate(unitGO);
    }

    [UnityTest]
    public IEnumerator MoveTo_WithNoPath_LeavesUnitStationary_AndNotMoving()
    {
        GameObject gridGO = CreateGrid(5, 5);
        var grid = gridGO.GetComponent<GridManager>();

        var unitGO = new GameObject("Unit");
        var mover = unitGO.AddComponent<UnitMover>();

        Vector3 startPosition = unitGO.transform.position;

        mover.MoveTo(new Vector2Int(50, 50), grid, 5f);

        yield return null;

        Assert.IsFalse(mover.IsMoving);
        Assert.AreEqual(startPosition, unitGO.transform.position);

        Object.DestroyImmediate(gridGO);
        Object.DestroyImmediate(unitGO);
    }

    [UnityTest]
    [Timeout(5000)]
    public IEnumerator MoveTo_ObstacleBlocksOwnClearanceRingMidMove_KeepsYieldingInsteadOfHanging()
    {
        GameObject gridGO = CreateGrid(10, 10);
        var grid = gridGO.GetComponent<GridManager>();

        // Needs a real footprint/clearance (like the Soldier prefab has) for this repro: a
        // 1-cell clearance ring means an obstacle *adjacent* to (not just on top of) the unit's
        // own cell still makes AStarPathfinder.IsWalkable(start) false, even after the unit's
        // own ReleaseCell() correctly frees its own exact footprint cell.
        var unitGO = new GameObject("Unit", typeof(BoxCollider2D));
        unitGO.GetComponent<BoxCollider2D>().size = new Vector2(1.2f, 1.2f);
        var mover = unitGO.AddComponent<UnitMover>();
        unitGO.transform.position = grid.CellToWorldCenter(new Vector2Int(5, 5));

        mover.MoveTo(new Vector2Int(9, 5), grid, 2f);
        yield return null;

        // Simulate a building placed adjacent to the unit's current cell mid-move - the
        // resulting re-path always finds the start cell's clearance ring "blocked", so this
        // used to spin forever with no yield and freeze the whole editor (see
        // UnitMover.FollowPathRoutine's re-path branch).
        Vector2Int currentCell = grid.WorldToCell(unitGO.transform.position);
        grid.Occupancy.OccupyArea(currentCell + new Vector2Int(1, 0), Vector2Int.one);

        for (int i = 0; i < 30; i++)
        {
            yield return null;
        }

        // Reaching this line at all (the test runner never hung) is the actual assertion.
        Assert.Pass();

        Object.DestroyImmediate(gridGO);
        Object.DestroyImmediate(unitGO);
    }

    [UnityTest]
    [Timeout(5000)]
    public IEnumerator MoveTo_ObstacleAdjacentToCurrentCell_UnitStillReachesTarget()
    {
        GameObject gridGO = CreateGrid(10, 10);
        var grid = gridGO.GetComponent<GridManager>();

        var unitGO = new GameObject("Unit", typeof(BoxCollider2D));
        unitGO.GetComponent<BoxCollider2D>().size = new Vector2(1.2f, 1.2f);
        var mover = unitGO.AddComponent<UnitMover>();
        unitGO.transform.position = grid.CellToWorldCenter(new Vector2Int(5, 5));

        Vector2Int currentCell = grid.WorldToCell(unitGO.transform.position);

        // Land the obstacle before the coroutine has taken a single step, so the very first
        // clearance check FollowPathRoutine performs happens at index 0 - the exact case that
        // used to deadlock the unit in place forever (see the test above). A unit that escapes
        // this and reaches (9, 5) proves it isn't just "not hanging" but actually still walking.
        mover.MoveTo(new Vector2Int(9, 5), grid, 4f);
        grid.Occupancy.OccupyArea(currentCell + new Vector2Int(0, 1), Vector2Int.one);

        float timeout = 3f;
        float elapsed = 0f;

        while (mover.IsMoving && elapsed < timeout)
        {
            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        Assert.IsFalse(mover.IsMoving);

        Vector3 expected = grid.CellToWorldCenter(new Vector2Int(9, 5));
        float distance = Vector3.Distance(unitGO.transform.position, expected);
        Assert.Less(distance, 0.05f);

        Object.DestroyImmediate(gridGO);
        Object.DestroyImmediate(unitGO);
    }
}
