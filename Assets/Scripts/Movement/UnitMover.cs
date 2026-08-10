using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class UnitMover : MonoBehaviour
{
    private const float ArrivalThresholdSqr = 0.0004f;
    private const float RepathDelay = 0.2f;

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
        occupancyGrid.Occupancy.OccupyArea(origin, size, OccupantKind.Unit);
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
        Vector2 nextPosition = Vector2.MoveTowards(rb.position, targetPosition, speed * Time.fixedDeltaTime);
        rb.MovePosition(nextPosition);

        // Reserve the destination immediately. rb.position is not updated until the physics step;
        // claiming from it allowed a second unit in the same frame to choose the same next cell.
        OccupyFootprint(occupancyGrid.WorldToCell(nextPosition));
    }

    public void MoveTo(Vector2Int targetCell, GridManager grid, float moveSpeed)
    {
        occupancyGrid = grid;
        Vector2Int clearance = ClearanceCells(grid.cellSize);
        Stop();

        if (!grid.IsInBounds(targetCell))
        {
            return;
        }

        List<Vector2Int> path = FindPathIgnoringSelf(grid, targetCell, clearance);

        if (path == null || path.Count == 0)
        {
            moveRoutine = StartCoroutine(WaitForPathRoutine(targetCell, grid, moveSpeed, clearance));
            return;
        }

        moveRoutine = StartCoroutine(FollowPathRoutine(path, targetCell, grid, moveSpeed, clearance));
    }

    private IEnumerator WaitForPathRoutine(Vector2Int targetCell, GridManager grid, float moveSpeed, Vector2Int clearance)
    {
        while (true)
        {
            yield return new WaitForSeconds(RepathDelay);

            List<Vector2Int> path = FindPathIgnoringSelf(grid, targetCell, clearance);
            if (path == null || path.Count == 0)
            {
                continue;
            }

            yield return FollowPathRoutine(path, targetCell, grid, moveSpeed, clearance);
            yield break;
        }
    }

    // Targets a cell that is unwalkable (a unit/building occupies it), so unlike MoveTo the goal
    // itself can't be pathed to - find the nearest walkable cell within attack range instead.
    // Returns false if no such cell is reachable (e.g. range is smaller than the grid resolution
    // allows, or the target is fully walled in) - the caller should fall back to a direct approach.
    public bool MoveTowardRange(Vector3 targetWorldPosition, GridManager grid, float moveSpeed, float range)
    {
        occupancyGrid = grid;
        Vector2Int clearance = ClearanceCells(grid.cellSize);
        Vector2Int start = grid.WorldToCell(transform.position);

        ReleaseCell();
        bool hasApproachCell = TryFindApproachCell(grid, targetWorldPosition, range, clearance, out Vector2Int approachCell);
        List<Vector2Int> path = hasApproachCell ? AStarPathfinder.FindPath(grid, start, approachCell, clearance) : null;
        OccupyFootprint(start);

        if (path == null || path.Count == 0)
        {
            return false;
        }

        Stop();
        moveRoutine = StartCoroutine(FollowPathRoutine(path, approachCell, grid, moveSpeed, clearance));
        return true;
    }

    private bool TryFindApproachCell(GridManager grid, Vector3 targetWorldPosition, float range, Vector2Int clearance, out Vector2Int approachCell)
    {
        Vector2Int targetCell = grid.WorldToCell(targetWorldPosition);
        Vector2Int selfCell = grid.WorldToCell(transform.position);
        int searchRadius = Mathf.CeilToInt(range / grid.cellSize) + Mathf.Max(clearance.x, clearance.y) + 2;

        approachCell = targetCell;
        float bestDistanceSqr = float.MaxValue;
        bool found = false;

        for (int dx = -searchRadius; dx <= searchRadius; dx++)
        {
            for (int dy = -searchRadius; dy <= searchRadius; dy++)
            {
                Vector2Int candidate = targetCell + new Vector2Int(dx, dy);

                if (!grid.IsInBounds(candidate) || !AStarPathfinder.IsWalkable(grid, candidate, clearance))
                {
                    continue;
                }

                if (Vector3.Distance(grid.CellToWorldCenter(candidate), targetWorldPosition) > range)
                {
                    continue;
                }

                float distanceSqr = (candidate - selfCell).sqrMagnitude;

                if (distanceSqr < bestDistanceSqr)
                {
                    bestDistanceSqr = distanceSqr;
                    approachCell = candidate;
                    found = true;
                }
            }
        }

        return found;
    }

    private List<Vector2Int> FindPathIgnoringSelf(GridManager grid, Vector2Int targetCell, Vector2Int clearance)
    {
        Vector2Int start = grid.WorldToCell(transform.position);

        ReleaseCell();
        List<Vector2Int> path = AStarPathfinder.FindPath(grid, start, targetCell, clearance);
        OccupyFootprint(start);

        return path;
    }

    private bool IsPathClearIgnoringSelf(List<Vector2Int> path, int fromIndex, GridManager grid, Vector2Int clearance)
    {
        Vector2Int self = grid.WorldToCell(transform.position);

        ReleaseCell();
        bool clear = AStarPathfinder.IsPathClear(grid, path, fromIndex, clearance);
        OccupyFootprint(self);

        return clear;
    }

    private Vector2Int ClearanceCells(float cellSize)
    {
        if (bodyCollider == null)
        {
            return Vector2Int.zero;
        }

        Vector2Int footprint = FootprintSizeCells(cellSize);
        return new Vector2Int(footprint.x / 2, footprint.y / 2);
    }

    public void Stop()
    {
        if (moveRoutine != null)
        {
            StopCoroutine(moveRoutine);
            moveRoutine = null;
        }
    }

    private IEnumerator FollowPathRoutine(List<Vector2Int> path, Vector2Int targetCell, GridManager grid, float moveSpeed, Vector2Int clearance)
    {
        int index = 0;

        while (index < path.Count)
        {
            // path[0] is always the cell the unit is already standing on (FindPathIgnoringSelf
            // uses the unit's current position as the A* start). Clearance-checking it is
            // checking "is the space I already occupy free of other occupants" - a check that
            // can never pass once a building lands within clearance range of us, since it never
            // asks about the ground we're about to move onto. That false "blocked" reading used
            // to re-trigger every tick forever: full-grid A* recomputed on every FixedUpdate with
            // index reset back to 0 each time, and the unit never reached the code below that
            // would move it - it just stood there pegging the CPU next to the building.
            if (index > 0 && !IsPathClearIgnoringSelf(path, index, grid, clearance))
            {
                path = FindPathIgnoringSelf(grid, targetCell, clearance);
                index = 0;

                if (path == null || path.Count == 0)
                {
                    // Another unit may temporarily cut across the route. Wait until it moves and
                    // ask A* again instead of pushing directly through its collider.
                    yield return new WaitForSeconds(RepathDelay);
                    path = FindPathIgnoringSelf(grid, targetCell, clearance);
                    index = 0;
                    continue;
                }

                yield return new WaitForFixedUpdate();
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
