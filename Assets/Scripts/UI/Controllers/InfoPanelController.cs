using UnityEngine;
using UnityEngine.UI;

public class InfoPanelController : MonoBehaviour
{
    [SerializeField] private InfoPanelView view;

    private void OnEnable()
    {
        SelectionManager.Instance.OnSelectionChanged += HandleSelectionChanged;
        HandleSelectionChanged(SelectionManager.Instance.Selected);
    }

    private void OnDisable()
    {
        if (SelectionManager.Instance != null)
        {
            SelectionManager.Instance.OnSelectionChanged -= HandleSelectionChanged;
        }
    }

    private void HandleSelectionChanged(ISelectableEntity selected)
    {
        view.ClearProducibleUnits();

        if (selected == null)
        {
            view.Hide();
            return;
        }

        view.Show(selected.Icon, selected.DisplayName);

        if (selected is IUnitProducer producer)
        {
            for (int i = 0; i < producer.ProducibleUnits.Count; i++)
            {
                UnitData unitData = producer.ProducibleUnits[i];
                GameObject iconGO = view.AddProducibleUnitIcon();

                Image image = iconGO.GetComponent<Image>();
                image.sprite = unitData.Icon;

                Button button = iconGO.GetComponent<Button>();
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => producer.Produce(unitData));
            }
        }
    }
}
