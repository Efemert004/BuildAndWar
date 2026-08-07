using UnityEngine;
using UnityEngine.EventSystems;

public class BuildingPlacementController : Singleton<BuildingPlacementController>
{
    private const float VisualScale = 1f;

    private BuildingData pendingData;
    private PlacementGhost ghost;
    private Camera mainCamera;

    public bool IsPlacing => pendingData != null;

    protected override void Awake()
    {
        base.Awake();
        mainCamera = Camera.main;
    }

    public void BeginPlacement(BuildingData data)
    {
        if (data == null)
        {
            return;
        }

        CancelPlacement();

        pendingData = data;

        GameObject ghostObject = new GameObject("PlacementGhost");
        ghostObject.AddComponent<SpriteRenderer>();
        ghost = ghostObject.AddComponent<PlacementGhost>();

        GridManager grid = GameManager.Instance.Grid;
        Vector2 worldSize = new Vector2(
            data.FootprintSize.x * grid.cellSize * VisualScale,
            data.FootprintSize.y * grid.cellSize * VisualScale
        );

        ghost.Setup(data.Icon, worldSize);
    }

    public void CancelPlacement()
    {
        pendingData = null;

        if (ghost != null)
        {
            Destroy(ghost.gameObject);
            ghost = null;
        }
    }

    private void Update()
    {
        if (!IsPlacing)
        {
            return;
        }

        GridManager grid = GameManager.Instance.Grid;
        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0f;

        Vector2Int originCell = grid.WorldToCell(mouseWorld);
        Vector3 footprintCenter = grid.FootprintCenterWorld(originCell, pendingData.FootprintSize);
        Vector2 footprintWorldSize = new Vector2(
            pendingData.FootprintSize.x * grid.cellSize,
            pendingData.FootprintSize.y * grid.cellSize
        );

        // grid.IsAreaFree only reflects each unit's last-claimed grid cell, which lags a moving
        // unit's real position by up to one physics step - check live colliders too, otherwise
        // a building can be dropped overlapping a unit that's mid-move, trapping it inside.
        bool isValid = grid.IsAreaFree(originCell, pendingData.FootprintSize)
            && !OverlapsUnit(footprintCenter, footprintWorldSize);

        ghost.transform.position = footprintCenter;
        ghost.SetValid(isValid);

        if (Input.GetMouseButtonDown(1))
        {
            CancelPlacement();
            return;
        }

        bool pointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        if (!pointerOverUI && Input.GetMouseButtonDown(0) && isValid)
        {
            EntityFactory.Instance.CreateBuilding(pendingData, originCell);
            CancelPlacement();
        }
    }

    private static bool OverlapsUnit(Vector3 center, Vector2 size)
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f);

        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponentInParent<Unit>() != null)
            {
                return true;
            }
        }

        return false;
    }
}
