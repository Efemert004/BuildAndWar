using System.Collections;
using UnityEngine;

[RequireComponent(typeof(UnitMover))]
public class Soldier : Unit, IAttacker, ICommandable
{
    private UnitMover mover;
    private Coroutine attackRoutine;

    public int AttackDamage => data.AttackDamage;
    public float AttackRange => data.AttackRange;

    protected override void Awake()
    {
        base.Awake();
        mover = GetComponent<UnitMover>();
    }

    public void MoveTo(Vector2Int targetCell, GridManager grid)
    {
        StopAttacking();
        mover.MoveTo(targetCell, grid, data.MoveSpeed);
    }

    public void AttackTarget(ISelectableEntity target, GridManager grid)
    {
        if (target == null || ReferenceEquals(target, this))
        {
            return;
        }

        mover.Stop();
        StopAttacking();
        attackRoutine = StartCoroutine(AttackRoutine(target, grid));
    }

    public void StopAttacking()
    {
        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }
    }

    public void Attack(IDamageable target)
    {
        if (target == null || target.IsDead)
        {
            return;
        }

        target.TakeDamage(AttackDamage);
    }

    private IEnumerator AttackRoutine(ISelectableEntity target, GridManager grid)
    {
        Vector2Int? lastApproachTargetCell = null;
        bool approachPathFound = false;
        float nextPathRetryTime = 0f;

        while (target != null && !target.IsDead)
        {
            Vector3 targetPosition = target.WorldBounds.center;
            float distance = Vector3.Distance(transform.position, targetPosition);

            if (distance > AttackRange)
            {
                if (!mover.IsMoving)
                {
                    Vector2Int targetCell = grid.WorldToCell(targetPosition);

                    // Only re-run A* when the target moved to a new cell, or our last approach
                    // path just finished and we're still out of range (grid-resolution gap) -
                    // re-running it every frame while unreachable is what froze the game.
                    if (targetCell != lastApproachTargetCell || approachPathFound || Time.time >= nextPathRetryTime)
                    {
                        lastApproachTargetCell = targetCell;
                        approachPathFound = mover.MoveTowardRange(targetPosition, grid, data.MoveSpeed, AttackRange);
                        nextPathRetryTime = Time.time + 0.2f;
                    }

                    if (!approachPathFound)
                    {
                        // No walkable cell exists within attack range (e.g. range is smaller than
                        // the grid resolution allows, or the target is walled in) - nudge straight
                        // toward the target instead of standing still forever.
                        mover.MoveTowards(targetPosition, data.MoveSpeed);
                    }
                }

                yield return new WaitForFixedUpdate();
                continue;
            }

            mover.Stop();
            lastApproachTargetCell = null;
            approachPathFound = false;
            ProjectileManager.Instance.Spawn(transform.position, targetPosition);
            Attack(target);
            yield return new WaitForSeconds(data.AttackInterval);
        }

        attackRoutine = null;
    }
}
