using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerCommandController : Singleton<PlayerCommandController>
{
    private Camera mainCamera;

    protected override void Awake()
    {
        base.Awake();
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (!Input.GetMouseButtonDown(1))
        {
            return;
        }

        if (BuildingPlacementController.Instance.IsPlacing)
        {
            return;
        }

        if (!(SelectionManager.Instance.Selected is ICommandable commandable))
        {
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        Vector3 worldPoint = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        worldPoint.z = 0f;

        ISelectableEntity selected = SelectionManager.Instance.Selected;
        ISelectableEntity target = SelectionManager.Instance.FindEntityAt(worldPoint);
        GridManager grid = GameManager.Instance.Grid;

        // Right-clicking near your own buildings/units is easy to do by accident (a Barracks
        // alone covers an 8x8 area), and without this check that click would order an attack on
        // your own faction instead of moving there - the attacker then never settles because it's
        // stuck oscillating at its own building's edge instead of just walking past it.
        bool isValidAttackTarget = target != null
            && !ReferenceEquals(target, selected)
            && target.Faction != selected.Faction;

        if (isValidAttackTarget)
        {
            commandable.AttackTarget(target, grid);
        }
        else
        {
            commandable.MoveTo(grid.WorldToCell(worldPoint), grid);
        }
    }
}
