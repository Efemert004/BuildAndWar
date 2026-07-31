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
            elapsed += Time.deltaTime;
            yield return null;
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
}
