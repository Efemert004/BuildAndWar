using UnityEngine;

public class GroundGenerator : MonoBehaviour
{
    [Header("Gerekli Referanslar")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private GameObject groundCellPrefab;

    [Header("Oluşturulan Hücrelerin Düzeni")]
    [SerializeField] private Transform groundParent;

    [Header("Aspect Ratio Kenar Doldurma")]
    [SerializeField] private int marginCells = 20;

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

        // Daha önce oluşturulmuş hücreler varsa temizle.
        ClearOldGround();

        // Kamera farklı aspect ratio'larda oyun alanının dışını görebildiği için,
        // zemin gerçek grid sınırlarının marginCells kadar dışına taşırılır.
        for (int x = -marginCells; x < gridManager.width + marginCells; x++)
        {
            for (int y = -marginCells; y < gridManager.height + marginCells; y++)
            {
                Vector2Int cellPosition = new Vector2Int(x, y);

                Vector3 worldPosition =
                    gridManager.CellToWorldCenter(cellPosition);

                Instantiate(
                    groundCellPrefab,
                    worldPosition,
                    Quaternion.identity,
                    groundParent
                );
            }
        }
    }

    private void ClearOldGround()
    {
        if (groundParent == null)
        {
            return;
        }

        for (int i = groundParent.childCount - 1; i >= 0; i--)
        {
            Destroy(groundParent.GetChild(i).gameObject);
        }
    }
}