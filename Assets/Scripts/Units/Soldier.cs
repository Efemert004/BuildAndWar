using System.Collections;
using UnityEngine;

[RequireComponent(typeof(UnitMover))]
public class Soldier : Unit, IAttacker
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

    public void AttackTarget(ISelectableEntity target)
    {
        if (target == null || ReferenceEquals(target, this))
        {
            return;
        }

        if (target.Faction == Faction)
        {
            return;
        }

        mover.Stop();
        StopAttacking();
        attackRoutine = StartCoroutine(AttackRoutine(target));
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

    private IEnumerator AttackRoutine(ISelectableEntity target)
    {
        while (target != null && !target.IsDead)
        {
            Vector3 targetPosition = target.WorldBounds.center;
            float distance = Vector3.Distance(transform.position, targetPosition);

            if (distance > AttackRange)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPosition, data.MoveSpeed * Time.deltaTime);
                yield return null;
                continue;
            }

            ProjectileManager.Instance.Spawn(transform.position, targetPosition);
            Attack(target);
            yield return new WaitForSeconds(data.AttackInterval);
        }

        attackRoutine = null;
    }
}
