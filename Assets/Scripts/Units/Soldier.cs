using UnityEngine;

[RequireComponent(typeof(UnitMover))]
public class Soldier : Unit, IAttacker
{
    private UnitMover mover;

    public int AttackDamage => data.AttackDamage;
    public float AttackRange => data.AttackRange;

    protected override void Awake()
    {
        base.Awake();
        mover = GetComponent<UnitMover>();
    }

    public void MoveTo(Vector2Int targetCell, GridManager grid)
    {
        mover.MoveTo(targetCell, grid, data.MoveSpeed);
    }

    public void Attack(IDamageable target)
    {
        if (target == null || target.IsDead)
        {
            return;
        }

        target.TakeDamage(AttackDamage);
    }
}
