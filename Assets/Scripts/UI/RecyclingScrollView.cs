using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class RecyclingScrollView : MonoBehaviour
{
    [SerializeField] private RectTransform content;
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private float cellHeight = 80f;
    [SerializeField] private int bufferRows = 2;

    private ScrollRect scrollRect;
    private readonly List<RectTransform> cellSlots = new List<RectTransform>();
    private readonly Dictionary<RectTransform, int> boundRawIndex = new Dictionary<RectTransform, int>();
    private Action<GameObject, int> bindItem;
    private int itemCount;

    private void Awake()
    {
        scrollRect = GetComponent<ScrollRect>();
    }

    private void OnEnable()
    {
        scrollRect.onValueChanged.AddListener(HandleScrollChanged);
    }

    private void OnDisable()
    {
        scrollRect.onValueChanged.RemoveListener(HandleScrollChanged);
    }

    public void Initialize(int count, Action<GameObject, int> bindCallback)
    {
        Clear();

        itemCount = count;
        bindItem = bindCallback;

        if (itemCount <= 0)
        {
            return;
        }

        content.sizeDelta = new Vector2(content.sizeDelta.x, CycleHeight());

        int visibleSlots = Mathf.Clamp(Mathf.CeilToInt(scrollRect.viewport.rect.height / cellHeight) + bufferRows, 1, itemCount);

        for (int i = 0; i < visibleSlots; i++)
        {
            GameObject slot = ObjectPoolManager.Instance.Get(itemPrefab, Vector3.zero, Quaternion.identity, content);
            RectTransform slotRect = slot.GetComponent<RectTransform>();
            cellSlots.Add(slotRect);
            boundRawIndex[slotRect] = int.MinValue;
        }

        RefreshVisibleCells();
    }

    public void Clear()
    {
        for (int i = 0; i < cellSlots.Count; i++)
        {
            ObjectPoolManager.Instance.Release(cellSlots[i].gameObject);
        }

        cellSlots.Clear();
        boundRawIndex.Clear();
        itemCount = 0;
        bindItem = null;
    }

    private float CycleHeight()
    {
        return itemCount * cellHeight;
    }

    private void HandleScrollChanged(Vector2 _)
    {
        RefreshVisibleCells();
    }

    private void RefreshVisibleCells()
    {
        if (itemCount <= 0 || cellSlots.Count == 0)
        {
            return;
        }

        WrapContentPosition();

        int firstVisibleIndex = Mathf.FloorToInt(content.anchoredPosition.y / cellHeight);

        for (int i = 0; i < cellSlots.Count; i++)
        {
            int rawIndex = firstVisibleIndex + i;
            RectTransform slotRect = cellSlots[i];

            if (boundRawIndex[slotRect] == rawIndex)
            {
                continue;
            }

            int dataIndex = ((rawIndex % itemCount) + itemCount) % itemCount;

            slotRect.anchoredPosition = new Vector2(0f, -(rawIndex * cellHeight));
            bindItem(slotRect.gameObject, dataIndex);
            boundRawIndex[slotRect] = rawIndex;
        }
    }

    private void WrapContentPosition()
    {
        float cycle = CycleHeight();
        Vector2 pos = content.anchoredPosition;

        while (pos.y >= cycle)
        {
            pos.y -= cycle;
        }

        while (pos.y < 0f)
        {
            pos.y += cycle;
        }

        content.anchoredPosition = pos;
    }
}
