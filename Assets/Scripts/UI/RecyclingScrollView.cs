using System.Collections.Generic;
using UnityEngine;

public class RecyclingScrollView : MonoBehaviour
{
    [SerializeField] private RectTransform content;
    [SerializeField] private GameObject itemPrefab;

    private readonly List<GameObject> activeItems = new List<GameObject>();

    public GameObject Populate(int index)
    {
        GameObject item = ObjectPoolManager.Instance.Get(itemPrefab, Vector3.zero, Quaternion.identity, content);
        item.transform.SetSiblingIndex(index);
        activeItems.Add(item);

        return item;
    }

    public void Clear()
    {
        for (int i = 0; i < activeItems.Count; i++)
        {
            ObjectPoolManager.Instance.Release(activeItems[i]);
        }

        activeItems.Clear();
    }
}
