using UnityEngine;

public class GridInputTester : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;

    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mouseScreenPosition = Input.mousePosition;

            Vector3 mouseWorldPosition =
                mainCamera.ScreenToWorldPoint(mouseScreenPosition);

            mouseWorldPosition.z = 0f;

            Vector2Int clickedCell =
                gridManager.WorldToCell(mouseWorldPosition);

            Debug.Log(
                "Tıklanan hücre: " +
                clickedCell.x +
                ", " +
                clickedCell.y
            );
        }
    }
}
