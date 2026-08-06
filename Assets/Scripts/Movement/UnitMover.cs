using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class UnitMover : MonoBehaviour
{
    private const float ArrivalThresholdSqr = 0.0004f;

    private Rigidbody2D rb;
    private Collider2D bodyCollider;
    private Coroutine moveRoutine;

    private GridManager occupancyGrid;
    private Vector2Int occupiedOrigin;
    private Vector2Int occupiedSize;
    private bool hasOccupiedCell;

    public bool IsMoving => moveRoutine != null;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
    }

    public void ClaimCurrentCell(GridManager grid)
    {
        occupancyGrid = grid;
        OccupyFootprint(grid.WorldToCell(transform.position));
    }

    public void ReleaseCell()
    {
        if (!hasOccupiedCell)
        {
            return;
        }

        occupancyGrid.Occupancy.FreeArea(occupiedOrigin, occupiedSize);
        hasOccupiedCell = false;
    }

    private void OccupyFootprint(Vector2Int centerCell)
    {
        Vector2Int size = FootprintSizeCells(occupancyGrid.cellSize);
        Vector2Int origin = centerCell - new Vector2Int(size.x / 2, size.y / 2);

        if (hasOccupiedCell && origin == occupiedOrigin && size == occupiedSize)
        {
            return;
        }

        ReleaseCell();
        occupancyGrid.Occupancy.OccupyArea(origin, size);
        occupiedOrigin = origin;
        occupiedSize = size;
        hasOccupiedCell = true;
    }

    private Vector2Int FootprintSizeCells(float cellSize)
    {
        if (bodyCollider == null)
        {
            return Vector2Int.one;
        }

        Bounds bounds = bodyCollider.bounds;
        int width = Mathf.Max(1, Mathf.RoundToInt(bounds.size.x / cellSize));
        int height = Mathf.Max(1, Mathf.RoundToInt(bounds.size.y / cellSize));

        return new Vector2Int(width, height);
    }

    public void MoveTowards(Vector3 targetPosition, float speed)
    {
        rb.MovePosition(Vector2.MoveTowards(rb.position, targetPosition, speed * Time.fixedDeltaTime));
        OccupyFootprint(occupancyGrid.WorldToCell(rb.position));
    }

    public void MoveTo(Vector2Int targetCell, GridManager grid, float moveSpeed)
    {
        occupancyGrid = grid;
        int clearance = ClearanceCells(grid.cellSize);
        List<Vector2Int> path = FindPathIgnoringSelf(grid, targetCell, clearance);

        if (path == null || path.Count == 0)
        {
            return;
        }

        Stop();
        moveRoutine = StartCoroutine(FollowPathRoutine(path, targetCell, grid, moveSpeed, clearance));
    }

    private List<Vector2Int> FindPathIgnoringSelf(GridManager grid, Vector2Int targetCell, int clearance)
    {
        Vector2Int start = grid.WorldToCell(transform.position);

        ReleaseCell();
        List<Vector2Int> path = AStarPathfinder.FindPath(grid, start, targetCell, clearance);
        OccupyFootprint(start);

        return path;
    }

    private bool IsPathClearIgnoringSelf(List<Vector2Int> path, int fromIndex, GridManager grid, int clearance)
    {
        Vector2Int self = grid.WorldToCell(transform.position);

        ReleaseCell();
        bool clear = AStarPathfinder.IsPathClear(grid, path, fromIndex, clearance);
        OccupyFootprint(self);

        return clear;
    }

    private int ClearanceCells(float cellSize)
    {
        if (bodyCollider == null)
        {
            return 0;
        }

        float radius = Mathf.Max(bodyCollider.bounds.extents.x, bodyCollider.bounds.extents.y);
        return Mathf.RoundToInt(radius / cellSize);
    }

    public void Stop()
    {
        if (moveRoutine != null)
        {
            StopCoroutine(moveRoutine);
            moveRoutine = null;
        }
    }

    private IEnumerator FollowPathRoutine(List<Vector2Int> path, Vector2Int targetCell, GridManager grid, float moveSpeed, int clearance)
    {
        int index = 0;

        while (index < path.Count)
        {
            if (!IsPathClearIgnoringSelf(path, index, grid, clearance))
            {
                path = FindPathIgnoringSelf(grid, targetCell, clearance);
                index = 0;

                if (path == null || path.Count == 0)
                {
                    break;
                }

                continue;
            }

            Vector3 targetWorldPosition = grid.CellToWorldCenter(path[index]);

            if (((Vector2)targetWorldPosition - rb.position).sqrMagnitude <= ArrivalThresholdSqr)
            {
                index++;
                continue;
            }

            MoveTowards(targetWorldPosition, moveSpeed);
            yield return new WaitForFixedUpdate();
        }

        moveRoutine = null;
    }
}
