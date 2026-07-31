using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitMover : MonoBehaviour
{
    private const float ArrivalThresholdSqr = 0.0004f;

    private Coroutine moveRoutine;

    public bool IsMoving => moveRoutine != null;

    public void MoveTo(Vector2Int targetCell, GridManager grid, float moveSpeed)
    {
        List<Vector2Int> path = AStarPathfinder.FindPath(grid, grid.WorldToCell(transform.position), targetCell);

        if (path == null || path.Count == 0)
        {
            return;
        }

        Stop();
        moveRoutine = StartCoroutine(FollowPathRoutine(path, grid, moveSpeed));
    }

    public void Stop()
    {
        if (moveRoutine != null)
        {
            StopCoroutine(moveRoutine);
            moveRoutine = null;
        }
    }

    private IEnumerator FollowPathRoutine(List<Vector2Int> path, GridManager grid, float moveSpeed)
    {
        for (int i = 0; i < path.Count; i++)
        {
            Vector3 targetWorldPosition = grid.CellToWorldCenter(path[i]);

            while ((targetWorldPosition - transform.position).sqrMagnitude > ArrivalThresholdSqr)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetWorldPosition, moveSpeed * Time.deltaTime);
                yield return null;
            }
        }

        moveRoutine = null;
    }
}
