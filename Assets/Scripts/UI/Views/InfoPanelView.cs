using UnityEngine;
using UnityEngine.UI;

public class InfoPanelView : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] private Image selectedIcon;
    [SerializeField] private Text selectedName;
    [SerializeField] private Text selectedHealth;
    [SerializeField] private Text selectedAttack;
    [SerializeField] private Transform producibleUnitsRow;
    [SerializeField] private GameObject producibleUnitIconPrefab;

    public void Show(Sprite icon, string displayName, int currentHealth, int maxHealth, int? attackDamage)
    {
        root.SetActive(true);
        selectedIcon.sprite = icon;
        selectedName.text = displayName;
        UpdateHealth(currentHealth, maxHealth);
        UpdateAttack(attackDamage);
    }

    public void Hide()
    {
        root.SetActive(false);
    }

    public void UpdateHealth(int currentHealth, int maxHealth)
    {
        selectedHealth.text = $"HP: {currentHealth}/{maxHealth}";
    }

    public void UpdateAttack(int? attackDamage)
    {
        selectedAttack.gameObject.SetActive(attackDamage.HasValue);
        if (attackDamage.HasValue)
        {
            selectedAttack.text = $"Attack: {attackDamage.Value}";
        }
    }

    public void ClearProducibleUnits()
    {
        for (int i = producibleUnitsRow.childCount - 1; i >= 0; i--)
        {
            ObjectPoolManager.Instance.Release(producibleUnitsRow.GetChild(i).gameObject);
        }
    }

    public GameObject AddProducibleUnitIcon()
    {
        return ObjectPoolManager.Instance.Get(producibleUnitIconPrefab, Vector3.zero, Quaternion.identity, producibleUnitsRow);
    }
}
