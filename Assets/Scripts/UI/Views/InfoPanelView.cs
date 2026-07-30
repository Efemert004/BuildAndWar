using UnityEngine;
using UnityEngine.UI;

public class InfoPanelView : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] private Image selectedIcon;
    [SerializeField] private Text selectedName;
    [SerializeField] private Transform producibleUnitsRow;
    [SerializeField] private GameObject producibleUnitIconPrefab;

    public void Show(Sprite icon, string displayName)
    {
        root.SetActive(true);
        selectedIcon.sprite = icon;
        selectedName.text = displayName;
    }

    public void Hide()
    {
        root.SetActive(false);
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
