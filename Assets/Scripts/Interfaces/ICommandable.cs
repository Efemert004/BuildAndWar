using UnityEngine;

public interface ICommandable
{
    void MoveTo(Vector2Int targetCell, GridManager grid);
    void AttackTarget(ISelectableEntity target, GridManager grid);
}
