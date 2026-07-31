using UnityEngine;
using UnityEngine.EventSystems;

public class BuildingPlacementController : Singleton<BuildingPlacementController>
{
    private const float VisualScale = 0.5f;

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
        bool isValid = grid.IsAreaFree(originCell, pendingData.FootprintSize);

        ghost.transform.position = grid.FootprintCenterWorld(originCell, pendingData.FootprintSize);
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
}
