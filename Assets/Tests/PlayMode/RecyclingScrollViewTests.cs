using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class RecyclingScrollViewTests
{
    private static void SetPrivateField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
        field.SetValue(target, value);
    }

    private static RecyclingScrollView CreateScrollView(RectTransform viewport, RectTransform content, GameObject itemTemplate, out GameObject scrollViewGO)
    {
        scrollViewGO = new GameObject("ScrollView", typeof(RectTransform));
        var scrollRect = scrollViewGO.AddComponent<ScrollRect>();
        scrollRect.viewport = viewport;
        scrollRect.content = content;

        var scrollView = scrollViewGO.AddComponent<RecyclingScrollView>();
        SetPrivateField(scrollView, "content", content);
        SetPrivateField(scrollView, "itemPrefab", itemTemplate);
        SetPrivateField(scrollView, "cellHeight", 10f);
        SetPrivateField(scrollView, "bufferRows", 0);

        return scrollView;
    }

    [UnityTest]
    public IEnumerator Initialize_CreatesFewerSlotsThanItems_AndBindsVisibleIndices()
    {
        var viewportGO = new GameObject("Viewport", typeof(RectTransform));
        var viewport = viewportGO.GetComponent<RectTransform>();
        viewport.sizeDelta = new Vector2(100f, 40f);

        var contentGO = new GameObject("Content", typeof(RectTransform));
        var content = contentGO.GetComponent<RectTransform>();
        content.SetParent(viewport, false);

        var itemTemplate = new GameObject("Item", typeof(RectTransform));

        RecyclingScrollView scrollView = CreateScrollView(viewport, content, itemTemplate, out GameObject scrollViewGO);

        yield return null;

        var boundIndices = new List<int>();
        scrollView.Initialize(10, (item, index) => boundIndices.Add(index));

        Assert.AreEqual(4, content.childCount, "Only viewport-height/cellHeight slots should be created, not one per item.");
        CollectionAssert.AreEqual(new[] { 0, 1, 2, 3 }, boundIndices);

        scrollView.Clear();
        Object.DestroyImmediate(viewportGO);
        Object.DestroyImmediate(itemTemplate);
        Object.DestroyImmediate(scrollViewGO);
    }

    [UnityTest]
    public IEnumerator ScrollingPastTheEnd_WrapsBackToTheFirstItem()
    {
        var viewportGO = new GameObject("Viewport", typeof(RectTransform));
        var viewport = viewportGO.GetComponent<RectTransform>();
        viewport.sizeDelta = new Vector2(100f, 40f);

        var contentGO = new GameObject("Content", typeof(RectTransform));
        var content = contentGO.GetComponent<RectTransform>();
        content.SetParent(viewport, false);

        var itemTemplate = new GameObject("Item", typeof(RectTransform));

        RecyclingScrollView scrollView = CreateScrollView(viewport, content, itemTemplate, out GameObject scrollViewGO);
        var scrollRect = scrollViewGO.GetComponent<ScrollRect>();

        yield return null;

        var boundIndices = new List<int>();
        scrollView.Initialize(3, (item, index) => boundIndices.Add(index));

        // Scroll one full cycle (3 items * 10 cellHeight) plus 2 rows past the end.
        content.anchoredPosition = new Vector2(content.anchoredPosition.x, 50f);
        boundIndices.Clear();
        scrollRect.onValueChanged.Invoke(Vector2.zero);

        Assert.GreaterOrEqual(content.anchoredPosition.y, 0f);
        Assert.Less(content.anchoredPosition.y, 30f, "Position should wrap back into a single cycle instead of growing forever.");
        CollectionAssert.AreEqual(new[] { 2, 0, 1 }, boundIndices, "Indices should loop back to the start instead of stopping at the last item.");

        scrollView.Clear();
        Object.DestroyImmediate(viewportGO);
        Object.DestroyImmediate(itemTemplate);
        Object.DestroyImmediate(scrollViewGO);
    }

    [UnityTest]
    public IEnumerator Clear_ReleasesItemsBackToPool_AndDeactivatesThem()
    {
        var viewportGO = new GameObject("Viewport", typeof(RectTransform));
        var viewport = viewportGO.GetComponent<RectTransform>();
        viewport.sizeDelta = new Vector2(100f, 40f);

        var contentGO = new GameObject("Content", typeof(RectTransform));
        var content = contentGO.GetComponent<RectTransform>();
        content.SetParent(viewport, false);

        var itemTemplate = new GameObject("Item", typeof(RectTransform));

        RecyclingScrollView scrollView = CreateScrollView(viewport, content, itemTemplate, out GameObject scrollViewGO);

        yield return null;

        scrollView.Initialize(2, (item, index) => { });
        GameObject firstItem = content.GetChild(0).gameObject;

        scrollView.Clear();

        Assert.IsFalse(firstItem.activeSelf);

        GameObject reused = ObjectPoolManager.Instance.Get(itemTemplate, Vector3.zero, Quaternion.identity);

        Assert.IsTrue(reused == firstItem || reused.activeSelf);

        Object.DestroyImmediate(viewportGO);
        Object.DestroyImmediate(itemTemplate);
        Object.DestroyImmediate(scrollViewGO);
        Object.DestroyImmediate(reused);

        // ObjectPoolManager.Instance above lazily spawned its own GameObject (Singleton<T>.Instance
        // creates one on first access) - leaving it standing is what triggers the Editor's "not
        // cleaned up when closing the scene" warning for ObjectPoolManager.
        if (ObjectPoolManager.Exists)
        {
            Object.DestroyImmediate(ObjectPoolManager.Instance.gameObject);
        }
    }
}
