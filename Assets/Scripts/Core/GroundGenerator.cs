using UnityEngine;

public class GroundGenerator : MonoBehaviour
{
    [Header("Gerekli Referanslar")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private GameObject groundCellPrefab;

    [Header("Oluşturulan Hücrelerin Düzeni")]
    [SerializeField] private Transform groundParent;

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

        for (int x = 0; x < gridManager.width; x++)
        {
            for (int y = 0; y < gridManager.height; y++)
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