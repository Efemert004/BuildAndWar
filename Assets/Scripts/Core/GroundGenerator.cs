using UnityEngine;
using UnityEngine.Tilemaps;

public class GroundGenerator : MonoBehaviour
{
    [Header("Gerekli Referanslar")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private GameObject groundCellPrefab;

    [Header("Oluşturulan Hücrelerin Düzeni")]
    [SerializeField] private Transform groundParent;

    [Header("Aspect Ratio Kenar Doldurma")]
    [SerializeField] private int marginCells = 20;

    private Tilemap tilemap;
    private Tile groundTile;

    private void Start()
    {
        GenerateGround();
    }

    private void GenerateGround()
    {
        // GridManager bağlanmamışsa kodu durdur.
        if (gridManager == null)
        {
            Debug.LogError("GroundGenerator: GridManager atanmadı.");
            return;
        }

        // Ground prefab bağlanmamışsa kodu durdur.
        if (groundCellPrefab == null)
        {
            Debug.LogError("GroundGenerator: Ground Cell Prefab atanmadı.");
            return;
        }

        Transform tilemapHost = groundParent != null ? groundParent : transform;
        EnsureTilemap(tilemapHost);

        // Kamera farklı aspect ratio'larda oyun alanının dışını görebildiği için,
        // zemin gerçek grid sınırlarının marginCells kadar dışına taşırılır.
        int minX = -marginCells;
        int maxX = gridManager.width + marginCells;
        int minY = -marginCells;
        int maxY = gridManager.height + marginCells;

        int columns = maxX - minX;
        int rows = maxY - minY;

        var positions = new Vector3Int[columns * rows];
        var tiles = new TileBase[positions.Length];

        int index = 0;
        for (int x = minX; x < maxX; x++)
        {
            for (int y = minY; y < maxY; y++)
            {
                positions[index] = new Vector3Int(x, y, 0);
                tiles[index] = groundTile;
                index++;
            }
        }

        // Tek bir Tilemap üzerinden toplu atama: binlerce ayrı GameObject
        // Instantiate etmek yerine tüm zemini bir avuç draw call'da render eder.
        tilemap.ClearAllTiles();
        tilemap.SetTiles(positions, tiles);
    }

    private void EnsureTilemap(Transform tilemapHost)
    {
        Grid grid = tilemapHost.GetComponent<Grid>();
        if (grid == null)
        {
            grid = tilemapHost.gameObject.AddComponent<Grid>();
        }

        grid.cellSize = new Vector3(gridManager.cellSize, gridManager.cellSize, 1f);

        tilemap = tilemapHost.GetComponent<Tilemap>();
        if (tilemap == null)
        {
            tilemap = tilemapHost.gameObject.AddComponent<Tilemap>();
        }

        TilemapRenderer tilemapRenderer = tilemapHost.GetComponent<TilemapRenderer>();
        if (tilemapRenderer == null)
        {
            tilemapRenderer = tilemapHost.gameObject.AddComponent<TilemapRenderer>();
        }

        SpriteRenderer templateRenderer = groundCellPrefab.GetComponent<SpriteRenderer>();
        tilemapRenderer.sortingLayerID = templateRenderer.sortingLayerID;
        tilemapRenderer.sortingOrder = templateRenderer.sortingOrder;

        // Tilemap'in hücre merkezleri GridManager.CellToWorldCenter ile birebir
        // örtüşsün diye host, grid'in gerçek dünya orijinine taşınır.
        Vector2 origin = gridManager.OriginPosition;
        tilemapHost.position = new Vector3(origin.x, origin.y, tilemapHost.position.z);

        if (groundTile == null)
        {
            groundTile = ScriptableObject.CreateInstance<Tile>();
            groundTile.sprite = templateRenderer.sprite;
        }
    }
}
