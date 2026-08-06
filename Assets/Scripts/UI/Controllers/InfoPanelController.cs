using UnityEngine;
using UnityEngine.UI;

public class InfoPanelController : MonoBehaviour
{
    [SerializeField] private InfoPanelView view;

    private ISelectableEntity currentEntity;

    private void OnEnable()
    {
        SelectionManager.Instance.OnSelectionChanged += HandleSelectionChanged;
        HandleSelectionChanged(SelectionManager.Instance.Selected);
    }

    private void OnDisable()
    {
        if (SelectionManager.Exists)
        {
            SelectionManager.Instance.OnSelectionChanged -= HandleSelectionChanged;
        }

        UnsubscribeHealth();
    }

    private void HandleSelectionChanged(ISelectableEntity selected)
    {
        UnsubscribeHealth();
        currentEntity = selected;

        view.ClearProducibleUnits();

        if (selected == null)
        {
            view.Hide();
            return;
        }

        selected.OnHealthChanged += HandleHealthChanged;
        int? attackDamage = selected is IAttacker attacker ? attacker.AttackDamage : null;
        view.Show(selected.Icon, selected.DisplayName, selected.CurrentHealth, selected.MaxHealth, attackDamage);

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

    private void HandleHealthChanged(int current, int max)
    {
        view.UpdateHealth(current, max);
    }

    private void UnsubscribeHealth()
    {
        if (currentEntity != null)
        {
            currentEntity.OnHealthChanged -= HandleHealthChanged;
            currentEntity = null;
        }
    }
}
