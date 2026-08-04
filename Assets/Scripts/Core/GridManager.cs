using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Ayarları")]
    [SerializeField] public int width = 10;
    [SerializeField] public int height = 10;
    [SerializeField] public float cellSize = 1f;

    [Header("Grid Başlangıç Noktası")]
    [SerializeField] private Vector2 originPosition = Vector2.zero;

    public Vector2 OriginPosition => originPosition;

    public GridOccupancyMap Occupancy { get; } = new GridOccupancyMap();

    public bool IsInBounds(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < width && cell.y >= 0 && cell.y < height;
    }

    public bool IsAreaInBounds(Vector2Int origin, Vector2Int size)
    {
        return IsInBounds(origin) && IsInBounds(origin + size - Vector2Int.one);
    }

    public bool IsAreaFree(Vector2Int origin, Vector2Int size)
    {
        return IsAreaInBounds(origin, size) && Occupancy.IsAreaFree(origin, size);
    }

    public Vector2Int WorldToCell(Vector3 worldPosition)
    {
        int cellX = Mathf.FloorToInt(
            (worldPosition.x - originPosition.x) / cellSize
        );

        int cellY = Mathf.FloorToInt(
            (worldPosition.y - originPosition.y) / cellSize
        );

        return new Vector2Int(cellX, cellY);
    }

    public Vector3 CellToWorldCenter(Vector2Int cellPosition)
    {
        float worldX =
            originPosition.x +
            (cellPosition.x + 0.5f) * cellSize;

        float worldY =
            originPosition.y +
            (cellPosition.y + 0.5f) * cellSize;

        return new Vector3(worldX, worldY, 0f);
    }

    public Vector3 FootprintCenterWorld(Vector2Int origin, Vector2Int size)
    {
        float worldX = originPosition.x + origin.x * cellSize + (size.x * cellSize) / 2f;
        float worldY = originPosition.y + origin.y * cellSize + (size.y * cellSize) / 2f;

        return new Vector3(worldX, worldY, 0f);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;

        for (int x = 0; x <= width; x++)
        {
            Vector3 startPosition = new Vector3(
                originPosition.x + x * cellSize,
                originPosition.y,
                0f
            );

            Vector3 endPosition = new Vector3(
                originPosition.x + x * cellSize,
                originPosition.y + height * cellSize,
                0f
            );

            Gizmos.DrawLine(startPosition, endPosition);
        }

        for (int y = 0; y <= height; y++)
        {
            Vector3 startPosition = new Vector3(
                originPosition.x,
                originPosition.y + y * cellSize,
                0f
            );

            Vector3 endPosition = new Vector3(
                originPosition.x + width * cellSize,
                originPosition.y + y * cellSize,
                0f
            );

            Gizmos.DrawLine(startPosition, endPosition);
        }
    }
}
