using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class SoldierAttackTests
{
    private class FakeTarget : ISelectableEntity
    {
        private int currentHealth;

        public int MaxHealth { get; }
        public int CurrentHealth => currentHealth;
        public bool IsDead => currentHealth <= 0;
        public Sprite Icon => null;
        public string DisplayName => "FakeTarget";
        public Faction Faction => Faction.Player;
        public Vector3 Position;
        public Bounds WorldBounds => new Bounds(Position, Vector3.one * 0.1f);

        public event System.Action<int, int> OnHealthChanged;
        public event System.Action OnDeath;

        public FakeTarget(int maxHealth, Vector3 position)
        {
            MaxHealth = maxHealth;
            currentHealth = maxHealth;
            Position = position;
        }

        public void TakeDamage(int amount)
        {
            if (IsDead)
            {
                return;
            }

            currentHealth = Mathf.Max(0, currentHealth - amount);
            OnHealthChanged?.Invoke(currentHealth, MaxHealth);

            if (IsDead)
            {
                OnDeath?.Invoke();
            }
        }

        public void Select() { }
        public void Deselect() { }
    }

    private static void SetField(object target, string fieldName, object value)
    {
        System.Type type = target.GetType();
        FieldInfo field = null;

        while (type != null && field == null)
        {
            field = type.GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
            type = type.BaseType;
        }

        field.SetValue(target, value);
    }

    private Soldier CreateSoldier(int damage, float range, float moveSpeed, float attackInterval, Vector3 position)
    {
        var go = new GameObject("Soldier", typeof(SpriteRenderer), typeof(UnitMover), typeof(Soldier));
        go.transform.position = position;

        var soldier = go.GetComponent<Soldier>();

        var data = ScriptableObject.CreateInstance<UnitData>();
        SetField(data, "maxHealth", 10);
        SetField(data, "attackDamage", damage);
        SetField(data, "attackRange", range);
        SetField(data, "moveSpeed", moveSpeed);
        SetField(data, "attackInterval", attackInterval);

        SetField(soldier, "data", data);

        return soldier;
    }

    [UnityTest]
    public IEnumerator AttackTarget_InRange_DealsDamageImmediately()
    {
        Soldier soldier = CreateSoldier(damage: 4, range: 1f, moveSpeed: 2f, attackInterval: 1f, position: Vector3.zero);
        var target = new FakeTarget(10, Vector3.zero);

        soldier.AttackTarget(target);
        yield return null;

        Assert.AreEqual(6, target.CurrentHealth);

        Object.DestroyImmediate(soldier.gameObject);
    }

    [UnityTest]
    public IEnumerator AttackTarget_RepeatsOnInterval_UntilTargetDies()
    {
        Soldier soldier = CreateSoldier(damage: 5, range: 1f, moveSpeed: 2f, attackInterval: 0.05f, position: Vector3.zero);
        var target = new FakeTarget(10, Vector3.zero);

        soldier.AttackTarget(target);
        yield return null;

        Assert.AreEqual(5, target.CurrentHealth);

        yield return new WaitForSeconds(0.15f);

        Assert.IsTrue(target.IsDead);

        Object.DestroyImmediate(soldier.gameObject);
    }

    [UnityTest]
    public IEnumerator AttackTarget_OutOfRange_MovesSoldierTowardTarget()
    {
        Soldier soldier = CreateSoldier(damage: 3, range: 0.5f, moveSpeed: 5f, attackInterval: 1f, position: Vector3.zero);
        var target = new FakeTarget(10, new Vector3(5f, 0f, 0f));

        Vector3 startPosition = soldier.transform.position;

        soldier.AttackTarget(target);
        yield return null;
        yield return null;

        Assert.Greater(soldier.transform.position.x, startPosition.x);
        Assert.AreEqual(10, target.CurrentHealth);

        Object.DestroyImmediate(soldier.gameObject);
    }

    [UnityTest]
    public IEnumerator MoveTo_CancelsActiveAttack()
    {
        GameObject gridGO = new GameObject("TestGrid");
        var grid = gridGO.AddComponent<GridManager>();
        grid.width = 10;
        grid.height = 10;
        grid.cellSize = 1f;

        Soldier soldier = CreateSoldier(damage: 5, range: 1f, moveSpeed: 2f, attackInterval: 0.05f, position: Vector3.zero);
        var target = new FakeTarget(10, Vector3.zero);

        soldier.AttackTarget(target);
        yield return null;

        Assert.AreEqual(5, target.CurrentHealth);

        soldier.MoveTo(new Vector2Int(3, 0), grid);
        yield return new WaitForSeconds(0.15f);

        Assert.AreEqual(5, target.CurrentHealth);

        Object.DestroyImmediate(soldier.gameObject);
        Object.DestroyImmediate(gridGO);
    }
}
