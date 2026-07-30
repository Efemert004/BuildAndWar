using System;
using UnityEngine;
using UnityEngine.UI;

public class ProductionMenuItemView : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private Text label;
    [SerializeField] private Button button;

    public void Bind(BuildingData data, Action onClick)
    {
        icon.sprite = data.Icon;
        label.text = data.DisplayName;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick());
    }
}
