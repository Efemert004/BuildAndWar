using UnityEngine;

public class ProductionMenuController : MonoBehaviour
{
    [SerializeField] private RecyclingScrollView scrollView;
    [SerializeField] private BuildingData[] buildings;

    private void Start()
    {
        scrollView.Initialize(buildings.Length, BindItem);
    }

    private void BindItem(GameObject itemGO, int index)
    {
        BuildingData data = buildings[index];
        ProductionMenuItemView view = itemGO.GetComponent<ProductionMenuItemView>();
        view.Bind(data, () => BuildingPlacementController.Instance.BeginPlacement(data));
    }
}
