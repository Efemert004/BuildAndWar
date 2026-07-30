using UnityEngine;

public class ProductionMenuController : MonoBehaviour
{
    [SerializeField] private RecyclingScrollView scrollView;
    [SerializeField] private BuildingData[] buildings;

    private void Start()
    {
        Populate();
    }

    private void Populate()
    {
        scrollView.Clear();

        for (int i = 0; i < buildings.Length; i++)
        {
            BuildingData data = buildings[i];
            GameObject itemGO = scrollView.Populate(i);
            ProductionMenuItemView view = itemGO.GetComponent<ProductionMenuItemView>();
            view.Bind(data, () => BuildingPlacementController.Instance.BeginPlacement(data));
        }
    }
}
