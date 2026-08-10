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

        ISelectableEntity target = SelectionManager.Instance.FindEntityAt(worldPoint);
        GridManager grid = GameManager.Instance.Grid;

        if (target != null && !ReferenceEquals(target, SelectionManager.Instance.Selected))
        {
            commandable.AttackTarget(target, grid);
        }
        else
        {
            commandable.MoveTo(grid.WorldToCell(worldPoint), grid);
        }
    }
}
