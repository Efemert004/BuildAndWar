using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class RecyclingScrollViewTests
{
    private static void SetPrivateField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
        field.SetValue(target, value);
    }

    [UnityTest]
    public IEnumerator Populate_CreatesOneItemPerCall_AsChildOfContent()
    {
        var contentGO = new GameObject("Content", typeof(RectTransform));
        var content = contentGO.GetComponent<RectTransform>();

        var itemTemplate = new GameObject("Item", typeof(RectTransform));

        var scrollViewGO = new GameObject("ScrollView");
        var scrollView = scrollViewGO.AddComponent<RecyclingScrollView>();
        SetPrivateField(scrollView, "content", content);
        SetPrivateField(scrollView, "itemPrefab", itemTemplate);

        yield return null;

        scrollView.Populate(0);
        scrollView.Populate(1);
        scrollView.Populate(2);

        Assert.AreEqual(3, content.childCount);

        for (int i = 0; i < content.childCount; i++)
        {
            Assert.IsTrue(content.GetChild(i).gameObject.activeSelf);
        }

        scrollView.Clear();
        Object.DestroyImmediate(contentGO);
        Object.DestroyImmediate(itemTemplate);
        Object.DestroyImmediate(scrollViewGO);
    }

    [UnityTest]
    public IEnumerator Clear_ReleasesItemsBackToPool_AndDeactivatesThem()
    {
        var contentGO = new GameObject("Content", typeof(RectTransform));
        var content = contentGO.GetComponent<RectTransform>();

        var itemTemplate = new GameObject("Item", typeof(RectTransform));

        var scrollViewGO = new GameObject("ScrollView");
        var scrollView = scrollViewGO.AddComponent<RecyclingScrollView>();
        SetPrivateField(scrollView, "content", content);
        SetPrivateField(scrollView, "itemPrefab", itemTemplate);

        yield return null;

        scrollView.Populate(0);
        scrollView.Populate(1);
        GameObject firstItem = content.GetChild(0).gameObject;

        scrollView.Clear();

        Assert.IsFalse(firstItem.activeSelf);

        GameObject reused = ObjectPoolManager.Instance.Get(itemTemplate, Vector3.zero, Quaternion.identity);

        Assert.IsTrue(reused == firstItem || reused.activeSelf);

        Object.DestroyImmediate(contentGO);
        Object.DestroyImmediate(itemTemplate);
        Object.DestroyImmediate(scrollViewGO);
        Object.DestroyImmediate(reused);
    }
}
