using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class SelectionManagerTests
{
    private class FakeSelectable : ISelectableEntity
    {
        public bool Selected;
        public bool Deselected;
        public Bounds WorldBounds { get; set; }
        public Sprite Icon => null;
        public string DisplayName => "Fake";
        public int CurrentHealth => 10;
        public int MaxHealth => 10;
        public bool IsDead => false;
        public Faction Faction => Faction.Player;

        public event System.Action<int, int> OnHealthChanged { add { } remove { } }
        public event System.Action OnDeath { add { } remove { } }

        public void TakeDamage(int amount) { }
        public void Select() { Selected = true; }
        public void Deselect() { Deselected = true; }
    }

    private static void InvokeSetSelection(SelectionManager manager, ISelectableEntity entity)
    {
        MethodInfo method = typeof(SelectionManager).GetMethod("SetSelection", BindingFlags.NonPublic | BindingFlags.Instance);
        method.Invoke(manager, new object[] { entity });
    }

    [UnityTest]
    public IEnumerator SetSelection_SelectsNewEntity_AndFiresEvent()
    {
        var go = new GameObject("SelectionManager");
        var manager = go.AddComponent<SelectionManager>();
        yield return null;

        var entity = new FakeSelectable();
        ISelectableEntity received = null;
        manager.OnSelectionChanged += e => received = e;

        InvokeSetSelection(manager, entity);

        Assert.IsTrue(entity.Selected);
        Assert.AreSame(entity, manager.Selected);
        Assert.AreSame(entity, received);

        Object.DestroyImmediate(go);
    }

    [UnityTest]
    public IEnumerator SetSelection_SwitchingEntities_DeselectsPrevious()
    {
        var go = new GameObject("SelectionManager");
        var manager = go.AddComponent<SelectionManager>();
        yield return null;

        var first = new FakeSelectable();
        var second = new FakeSelectable();

        InvokeSetSelection(manager, first);
        InvokeSetSelection(manager, second);

        Assert.IsTrue(first.Deselected);
        Assert.IsTrue(second.Selected);
        Assert.AreSame(second, manager.Selected);

        Object.DestroyImmediate(go);
    }

    [UnityTest]
    public IEnumerator Unregister_SelectedEntity_ClearsSelection()
    {
        var go = new GameObject("SelectionManager");
        var manager = go.AddComponent<SelectionManager>();
        yield return null;

        var entity = new FakeSelectable();
        manager.Register(entity);
        InvokeSetSelection(manager, entity);

        Assert.AreSame(entity, manager.Selected);

        manager.Unregister(entity);

        Assert.IsNull(manager.Selected);

        Object.DestroyImmediate(go);
    }
}
