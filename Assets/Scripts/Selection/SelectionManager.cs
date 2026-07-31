using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SelectionManager : Singleton<SelectionManager>
{
    private readonly List<ISelectableEntity> entities = new List<ISelectableEntity>();
    private Camera mainCamera;

    public ISelectableEntity Selected { get; private set; }

    public event Action<ISelectableEntity> OnSelectionChanged;

    protected override void Awake()
    {
        base.Awake();
        mainCamera = Camera.main;
    }

    public void Register(ISelectableEntity entity)
    {
        if (!entities.Contains(entity))
        {
            entities.Add(entity);
        }
    }

    public void Unregister(ISelectableEntity entity)
    {
        entities.Remove(entity);

        if (ReferenceEquals(Selected, entity))
        {
            SetSelection(null);
        }
    }

    private void Update()
    {
        if (BuildingPlacementController.Instance.IsPlacing)
        {
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Vector3 worldPoint = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            worldPoint.z = 0f;
            SetSelection(FindEntityAt(worldPoint));
        }

        if (Input.GetMouseButtonDown(1) && Selected is Soldier soldier)
        {
            Vector3 worldPoint = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            worldPoint.z = 0f;

            ISelectableEntity target = FindEntityAt(worldPoint);

            if (target != null && !ReferenceEquals(target, soldier))
            {
                soldier.AttackTarget(target);
            }
            else
            {
                GridManager grid = GameManager.Instance.Grid;
                soldier.MoveTo(grid.WorldToCell(worldPoint), grid);
            }
        }
    }

    private ISelectableEntity FindEntityAt(Vector3 worldPoint)
    {
        for (int i = 0; i < entities.Count; i++)
        {
            if (entities[i].WorldBounds.Contains(worldPoint))
            {
                return entities[i];
            }
        }

        return null;
    }

    private void SetSelection(ISelectableEntity entity)
    {
        if (ReferenceEquals(Selected, entity))
        {
            return;
        }

        Selected?.Deselect();
        Selected = entity;
        Selected?.Select();

        OnSelectionChanged?.Invoke(Selected);
    }
}
