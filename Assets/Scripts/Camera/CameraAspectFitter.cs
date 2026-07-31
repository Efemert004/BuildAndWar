using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraAspectFitter : MonoBehaviour
{
    [SerializeField] private float paddingCells = 1f;

    private Camera cam;
    private int lastScreenWidth;
    private int lastScreenHeight;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void Start()
    {
        Fit();
    }

    private void Update()
    {
        if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
        {
            Fit();
        }
    }

    public void Fit()
    {
        Fit((float)Screen.width / Screen.height);
    }

    public void Fit(float screenAspect)
    {
        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;

        GridManager grid = GameManager.Instance.Grid;

        if (grid == null || screenAspect <= 0f)
        {
            return;
        }

        float gridWorldWidth = (grid.width + paddingCells * 2f) * grid.cellSize;
        float gridWorldHeight = (grid.height + paddingCells * 2f) * grid.cellSize;
        float gridAspect = gridWorldWidth / gridWorldHeight;

        cam.orthographicSize = screenAspect >= gridAspect
            ? gridWorldHeight / 2f
            : (gridWorldHeight / 2f) * (gridAspect / screenAspect);

        Vector3 gridCenter = grid.FootprintCenterWorld(Vector2Int.zero, new Vector2Int(grid.width, grid.height));
        transform.position = new Vector3(gridCenter.x, gridCenter.y, transform.position.z);
    }
}
